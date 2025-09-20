import json
import math
import ast
import warnings
import pandas as pd
import numpy as np
from pathlib import Path
from datetime import datetime
from typing import Dict, Any, List, Optional

# jsonschema is an optional import for validation, handle if not present
try:
    import jsonschema
    JS_OK = True
except ImportError:
    JS_OK = False

def run_stage_7_insight_synthesis(
    pipeline_outputs: Dict[str, Any],
    xlsform_path: str,
    output_dir: str,
    config: Optional[Dict[str, Any]] = None
) -> Dict[str, Any]:
    """
    Performs Stage 7: Synthesis of all analytical outputs into a final insight payload.
    (Final Corrected Version 4)
    """
    # 1. SETUP
    # --------------------------------------------------------------------------
    print("🚀 --- Starting Stage 7: Insight Synthesis --- 🚀")
    warnings.filterwarnings("ignore")

    if config is None:
        config = {}

    default_config = {
        "lang": "ar", "privacy_n": 5, "min_global_n": 15, "top_kpi": 5,
        "top_assoc": 5, "top_rules": 5, "top_trends": 3, "min_cell_highlight": 5
    }
    config = {**default_config, **config}

    p_out_dir = Path(output_dir)
    p_out_dir.mkdir(parents=True, exist_ok=True)
    p_xlsform = Path(xlsform_path)

    # 2. LOAD DATA FROM PIPELINE OUTPUTS (ROBUSTLY)
    # --------------------------------------------------------------------------
    print("Loading data from previous pipeline stages...")
    
    def get_df(key: str) -> pd.DataFrame:
        df = pipeline_outputs.get(key)
        return df if isinstance(df, pd.DataFrame) else pd.DataFrame()

    feat = get_df("feature_dataframe")
    ct = get_df("crosstabs_dataframe")
    assoc_pairs = get_df("associations_dataframe")
    rules_df = get_df("association_rules_dataframe")
    catalog = pipeline_outputs.get("feature_catalog", [])
    seg_profiles = pipeline_outputs.get("profiles", {})
    
    if feat.empty:
        print("⚠️ Feature dataframe is empty. Cannot proceed.")
        return {"status": "aborted", "reason": "Feature dataframe not provided."}
    
    n_total = len(feat)
    feature_file_path = pipeline_outputs.get("feature_parquet_path", "unknown.parquet")
    survey_id = Path(feature_file_path).stem.replace("feature_table_v", "").replace("_", " ")

    # 3. BUILD GLOSSARY
    # --------------------------------------------------------------------------
    def load_question_labels_from_xlsform(xls_path: Path) -> dict:
        if not xls_path.exists(): return {}
        try:
            survey = pd.read_excel(xls_path, sheet_name="survey")
            label_col = next((c for c in survey.columns if "label" in c.lower()), None)
            if not label_col: return {}
            return pd.Series(survey[label_col].values, index=survey['name']).dropna().to_dict()
        except Exception: return {}
            
    question_labels = load_question_labels_from_xlsform(p_xlsform)
    choice_label_by_item = {}
    if catalog:
        for e in catalog:
            if e.get("encoding") in ("onehot", "multihot"):
                src, code = e.get("source"), e["name"].split("__")[-1]
                lbl = e.get("labels", {}).get(code)
                if src and lbl: choice_label_by_item[e["name"]] = f"{question_labels.get(src, src)} = {lbl}"

    # 4. SYNTHESIZE INSIGHTS FROM EACH STAGE
    # --------------------------------------------------------------------------
    candidates = {"kpi_overview": [], "highlights": [], "associations": [], "patterns": [], "segments": []}
    notes = []

    kpi_cols = [c for c in feat.columns if c.startswith("kpi__")]
    for c in kpi_cols:
        s = pd.to_numeric(feat[c], errors="coerce")
        if s.notna().sum() >= config["privacy_n"]:
            candidates["kpi_overview"].append({"name": c.replace("kpi__", ""), "value": float(s.mean()), "n": int(s.notna().sum())})
    
    if not ct.empty:
        # ***** FIX STARTS HERE *****
        # The logic to calculate group totals and gaps is corrected.
        ct['group_total'] = ct.groupby('rows_var')['n'].transform('sum')
        
        ct_base = ct.groupby("cols_var")["n"].sum() / ct.groupby("cols_var")["group_total"].sum()
        ct["_rate"] = (ct["n"] / ct["group_total"]).fillna(0)
        ct["_gap"] = ct["_rate"] - ct["cols_var"].map(ct_base)
        
        gaps = ct[ct["n"] >= config["min_cell_highlight"]].sort_values("_gap", key=abs, ascending=False).groupby(["rows_var", "cols_var"]).head(1)
        
        for _, r in gaps.iterrows():
            row_var_name = r['rows_var']
            row_level_val = r[row_var_name]

            candidates["highlights"].append({
                "type": "kpi_gap", "metric": r["cols_var"], "group": f"{row_var_name} = {row_level_val}",
                "value": float(r["_rate"]), "gap": float(r["_gap"]), 
                "n": int(r["n"]), "score": abs(r["_gap"])
            })
        # ***** FIX ENDS HERE *****

    if not assoc_pairs.empty:
        for _, r in assoc_pairs[assoc_pairs["p_adj"] < 0.05].iterrows():
            candidates["associations"].append({"variables": [r["var_x"], r["var_y"]], "effect_size": float(r["cramer_v"]), "n": int(r["n"]), "score": float(r["cramer_v"])})

    if not rules_df.empty:
        for _, r in rules_df.iterrows():
            candidates["patterns"].append({"rule": f"{r['lhs_label']} → {r['rhs_label']}", "confidence": float(r["confidence"]), "lift": float(r["lift"]), "support": float(r["support"]), "score": float(r["lift"]) - 1})

    overall_kpis = {k["name"]: k["value"] for k in candidates["kpi_overview"]}
    for cl_str, prof in seg_profiles.items():
        cl = int(cl_str)
        kpi_deltas = [abs(v - overall_kpis.get(k, v)) for k, v in prof.get("kpis", {}).items()]
        candidates["segments"].append({"cluster": cl, "size": prof["size"], "share": prof["share"], "title": prof.get("title", f"Cluster {cl}"), "profile": {"parent_modes": prof.get("parent_modes", []), "top_items": prof.get("top_items", [])}, "kpis": prof.get("kpis", {}), "score": max(kpi_deltas) if kpi_deltas else 0})

    # 5. RANK AND SELECT TOP INSIGHTS
    # --------------------------------------------------------------------------
    for key, top_n in [("highlights", config["top_kpi"]), ("associations", config["top_assoc"]), ("patterns", config["top_rules"])]:
        candidates[key] = sorted(candidates[key], key=lambda x: x.get("score", 0), reverse=True)[:top_n]
    candidates["segments"] = sorted(candidates["segments"], key=lambda x: x.get("score", 0), reverse=True)

    # 6. ASSEMBLE FINAL JSON PAYLOAD
    # --------------------------------------------------------------------------
    print("Assembling final insight payload...")
    payload = {
        "meta": {"survey_id": survey_id, "n": n_total, "created_at": datetime.now().isoformat(), "lang": config["lang"]},
        "glossary": {"questions": question_labels, "items": choice_label_by_item},
        "kpi_overview": candidates["kpi_overview"], "highlights": candidates["highlights"],
        "associations": candidates["associations"], "patterns": candidates["patterns"],
        "segments": candidates["segments"],
        "caveats": [f"Privacy guard: cells with n < {config['privacy_n']} are suppressed or excluded."],
        "writer": {"tone": "neutral_policy", "language_primary": config["lang"]}
    }
    
    insight_path = p_out_dir / f"insight_{survey_id.replace(' ', '_')}.json"
    debug_path = p_out_dir / f"insight_debug_{survey_id.replace(' ', '_')}.json"
    insight_path.write_text(json.dumps(payload, ensure_ascii=False, indent=2), encoding="utf-8")
    debug_path.write_text(json.dumps({"payload": payload, "notes": notes}, ensure_ascii=False, indent=2), encoding="utf-8")

    print(f"✔ Final insight payload saved → {insight_path}")
    print(f"✔ Debug file saved → {debug_path}")
    print("\n🏁 --- Stage 7 Complete --- 🏁")
    
    return {
        "insight_payload": payload,
        "insight_path": str(insight_path),
        "debug_path": str(debug_path),
    }