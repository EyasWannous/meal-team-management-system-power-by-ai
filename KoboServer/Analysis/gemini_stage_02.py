import json
import re
import yaml
import pandas as pd
import numpy as np
from pathlib import Path
from datetime import datetime
from typing import Dict, Any, List, Optional

def run_stage_2_feature_engineering(
    cleaned_dataframe: pd.DataFrame,
    xlsform_path: str,
    stage_1_outputs: Dict[str, str],
    output_dir: str,
    config: Optional[Dict[str, Any]] = None
) -> Dict[str, Any]:
    """
    Performs Stage 2: Feature engineering and KPI generation.
    (Final version with all helpers and to match original script's output exactly)
    """
    # 1. SETUP
    # --------------------------------------------------------------------------
    print("🚀 --- Starting Stage 2: Feature Engineering --- 🚀")

    if config is None:
        config = {}
        
    default_config = {
        "include_na_bucket": True, "max_onehot_cardinality": 20,
        "drop_if_missing_pct_gt": 0.99, "drop_if_single_value_pct": 0.95,
        "ignore_score_groups": {"demo_grp"},
        "pos_words": {"ممتاز", "جيد جدًا", "راضٍ جدًا", "راضٍ", "آمن", "مناسب", "مرضي", "excellent", "very good", "satisfied", "safe", "appropriate", "good"},
        "neg_words": {"سيئ", "ضعيف", "غير راضٍ", "غير مرضٍ", "خطر", "غير مناسب", "سيء", "bad", "poor", "unsatisfied", "unsafe", "inappropriate", "risk"},
        "yes_words": {"نعم", "نعم.", "تم", "موافق", "Yes", "YES", "Y"},
        "no_words": {"لا", "لا.", "غير موافق", "No", "NO", "N"},
    }
    config = {**default_config, **config}

    p_xlsform = Path(xlsform_path)
    p_out_dir = Path(output_dir)
    p_out_dir.mkdir(parents=True, exist_ok=True)
    
    p_rules = Path(stage_1_outputs['rules_snapshot_path'])
    p_labels = Path(stage_1_outputs['label_lookup_path'])
    
    df = cleaned_dataframe.copy()
    rules = yaml.safe_load(p_rules.read_text(encoding="utf-8"))
    labels = json.loads(p_labels.read_text(encoding="utf-8"))
    
    xl = pd.ExcelFile(p_xlsform)
    survey = pd.read_excel(xl, "survey")
    choices = pd.read_excel(xl, "choices")
    
    print(f"Input dataframe shape: {df.shape}")

    # 2. PARSE XLSFORM TO BUILD QUESTION METADATA
    # --------------------------------------------------------------------------
    print("Parsing XLSForm to build question metadata...")
    def is_begin_grp(t): return isinstance(t, str) and t.replace(" ", "_").startswith("begin_group")
    def is_end_grp(t): return isinstance(t, str) and t.replace(" ", "_").startswith("end_group")

    q2group, q2type, q2list = {}, {}, {}
    stack = []
    for _, r in survey.iterrows():
        t = r.get("type")
        if is_begin_grp(t):
            stack.append(str(r.get("name")))
        elif is_end_grp(t):
            if stack: stack.pop()
        elif isinstance(t, str) and (t.startswith("select_one") or t.startswith("select_multiple")):
            qname = str(r["name"])
            q2group[qname] = stack[-1] if stack else "misc_grp"
            q2type[qname] = "select_multiple" if t.startswith("select_multiple") else "select_one"
            q2list[qname] = t.split()[1]
            
    list_to_codes = choices.groupby("list_name")["name"].apply(lambda s: [str(x) for x in s]).to_dict()
    list_to_labels = choices.groupby("list_name")["label::Arabic"].apply(lambda s: [str(x) for x in s]).to_dict()

    def contiguous_1_to_k(codes):
        try: ints = sorted({int(c) for c in codes})
        except Exception: return False, None
        if not ints: return False, None
        k = ints[-1]
        return ints == list(range(1, k + 1)), k

    def looks_yesno(list_name):
        labs = [str(x).strip() for x in list_to_labels.get(list_name, [])]
        if len(labs) == 2 and ((labs[0] in config['no_words'] and labs[1] in config['yes_words']) or (labs[0] in config['yes_words'] and labs[1] in config['no_words'])):
            return True
        return False

    def infer_fe_role(qname):
        t, lst = q2type.get(qname), q2list.get(qname)
        codes = list_to_codes.get(lst, [])
        if t == "select_multiple": return "multi", None
        if t == "select_one":
            contiguous, K = contiguous_1_to_k(codes)
            if contiguous and K in (4, 5, 7): return f"likert_1_{K}", K
            if looks_yesno(lst) or len(codes) == 2: return "binary", None
            return "nominal", None
        return "unknown", None

    def infer_polarity(list_name):
        labs = [str(x).strip() for x in list_to_labels.get(list_name, [])]
        if not labs: return {"high_is_bad": False, "source": "default"}
        first, last = labs[0], labs[-1]
        pos, neg = config['pos_words'], config['neg_words']
        if any(w in first for w in pos) and any(w in last for w in neg): return {"high_is_bad": False, "source": "labels(+/-)"}
        if any(w in first for w in neg) and any(w in last for w in pos): return {"high_is_bad": True, "source": "labels(-/+)"}
        if "risk" in list_name.lower(): return {"high_is_bad": True, "source": "list_name=risk"}
        return {"high_is_bad": False, "source": "default"}

    qmeta = {}
    for q in rules["questions"].keys():
        lst = q2list.get(q)
        role, K = infer_fe_role(q)
        pol = infer_polarity(lst) if role.startswith("likert_") else {"high_is_bad": False, "source": "n/a"}
        qmeta[q] = {"group": q2group.get(q, "misc_grp"), "type": q2type.get(q), "list_name": lst, 
                    "allowed_codes": rules["questions"][q]["allowed_codes"], "dtype": rules["questions"][q]["dtype"], 
                    "fe_role": role, "likert_K": K, "polarity": pol}

    # 3. CREATE FEATURES
    # --------------------------------------------------------------------------
    print("Generating features (one-hot, scores, etc.)...")
    
    def onehot_from_codes(s_int, codes, prefix):
        out = {}
        for c in codes: out[f"{prefix}__{c}"] = (s_int == int(c)).astype("Int8")
        if config['include_na_bucket']: out[f"{prefix}__NA"] = s_int.isna().astype("Int8")
        return out

    def multihot_from_tokens(s_str, codes, prefix):
        out = {}
        for c in codes:
            def f(cell):
                if pd.isna(cell) or cell == "": return pd.NA
                return 1 if str(c) in str(cell).split() else 0
            out[f"{prefix}__{c}"] = s_str.apply(f).astype("Int8")
        return out

    def likert_score(s_int, K, high_is_bad=False):
        score = (s_int.astype("Float32") - 1.0) / float(K - 1)
        return (1.0 - score) if high_is_bad else score

    id_cols = [c for c in ["_id", "_submission_time"] if c in df.columns]
    feat_frames, catalog = [], []
    report = {"dropped": [], "warnings": [], "polarity": {}, "kpis": {}, "suppressed_scores": []}
    
    for q, m in qmeta.items():
        if q not in df.columns: continue
        grp, role, codes, base = m["group"], m["fe_role"], m["allowed_codes"], q

        if role in ("binary", "nominal") or role.startswith("likert_"):
            ser = pd.to_numeric(df[q], errors="coerce").astype("Int16")
            if len(codes) <= config['max_onehot_cardinality']:
                onehots = onehot_from_codes(ser, codes, prefix=base)
                feat_frames.append(pd.DataFrame(onehots))
                for c in codes + (["NA"] if config['include_na_bucket'] else []):
                    catalog.append({"name": f"{base}__{c}", "source": q, "group": grp, "encoding": "onehot",
                                    "labels": labels.get(m["list_name"], {}), "value_range": [0, 1]})
            else:
                feat_frames.append(pd.DataFrame({base: ser}))
                catalog.append({"name": base, "source": q, "group": grp, "encoding": "label",
                                "labels": labels.get(m["list_name"], {}), 
                                "value_range": [min(map(int,codes)), max(map(int,codes))]})

            if role.startswith("likert_") and m["likert_K"]:
                if grp in config['ignore_score_groups']:
                    report["suppressed_scores"].append({"question": q, "group": grp, "reason": "demo_grp"})
                else:
                    pol = m["polarity"]
                    report["polarity"][q] = pol
                    score = likert_score(ser, m["likert_K"], high_is_bad=pol["high_is_bad"])
                    feat_frames.append(pd.DataFrame({f"{base}__score": score}))
                    catalog.append({"name": f"{base}__score", "source": q, "group": grp, "encoding": "score",
                                    "labels": labels.get(m["list_name"], {}), "value_range": [0.0, 1.0]})

        elif role == "multi":
            ser = df[q].astype("string")
            mh = multihot_from_tokens(ser, codes, prefix=base)
            feat_frames.append(pd.DataFrame(mh))
            for c in codes:
                catalog.append({"name": f"{base}__{c}", "source": q, "group": grp, "encoding": "multihot",
                                "labels": labels.get(m["list_name"], {}), "value_range": [0,1]})

    feat_df = pd.concat([df[id_cols]] + feat_frames, axis=1)

    # 4. GENERATE KPIs
    # --------------------------------------------------------------------------
    print("Generating high-level KPIs...")

    # ***** FIX STARTS HERE: RESTORED KPI HELPER FUNCTIONS *****
    def score_cols(groups=None, name_contains=None):
        groups = groups or []
        tokens = [t.lower() for t in (name_contains or [])]
        cols = []
        for q, m in qmeta.items():
            sc = f"{q}__score"
            if sc in feat_df.columns:
                in_group = (m["group"] in groups) if groups else False
                name_hit = any(tok in q.lower() for tok in tokens) if tokens else False
                if (groups and in_group) or (tokens and name_hit) or (not groups and not tokens):
                    cols.append(sc)
        return sorted(cols)

    def kpi_from_mean(cols):
        return feat_df[cols].mean(axis=1, skipna=True).astype("Float32") if cols else None

    def _find_q(keywords):
        return next((q for q in qmeta if any(k in q.lower() for k in keywords)), None)
    # ***** FIX ENDS HERE *****

    kpi_definitions = {
        "kpi__SatisfactionIndex": {"groups": ["satisfaction_grp"]}, "kpi__InclusionIndex": {"name_contains": ["inclusion"]},
        "kpi__SafetyIndex": {"name_contains": ["safety", "risk"]}, "kpi__OutcomeIndex": {"name_contains": ["improvement", "use_skills", "outcome"]},
    }
    for name, spec in kpi_definitions.items():
        cols = score_cols(groups=spec.get("groups"), name_contains=spec.get("name_contains"))
        if cols:
            feat_df[name] = kpi_from_mean(cols)
            catalog.append({"name": name, "source": "scores", "group": name.split('__')[1].lower()[:-5]+"_grp", 
                            "encoding": "kpi_mean", "labels": {}, "value_range": [0.0, 1.0]})
            report["kpis"][name] = {"parts": cols}
        else:
            report["warnings"].append(f"No score items found for {name}; KPI skipped.")
            
    q_access = _find_q(["info_complaints", "knows_channel", "cfm"])
    if q_access:
        feat_df["kpi__CFM_Access"] = (pd.to_numeric(df[q_access], errors="coerce") == 1).astype("Int8")
        catalog.append({"name": "kpi__CFM_Access", "source": q_access, "group": "access_grp", 
                        "encoding": "binary_kpi", "labels": {}, "value_range": [0, 1]})
        report["kpis"]["kpi__CFM_Access"] = {"source": q_access}

    q_sub, q_hand = _find_q(["submitted_complaint"]), _find_q(["complaint_handled", "handled"])
    if q_sub and q_hand:
        submitted = (pd.to_numeric(df[q_sub], errors="coerce") == 1)
        handled = (pd.to_numeric(df[q_hand], errors="coerce") == 1)
        feat_df["kpi__CFM_Responsiveness"] = handled.where(submitted, other=pd.NA).astype("Int8")
        catalog.append({"name": "kpi__CFM_Responsiveness", "source": f"{q_hand}|{q_sub}", "group": "access_grp", 
                        "encoding": "binary_conditional", "labels": {}, "value_range": [0,1]})
        report["kpis"]["kpi__CFM_Responsiveness"] = {"numerator": q_hand, "denominator": q_sub, "applicable_rows": int(submitted.sum())}

    # 5. DROP LOW-INFORMATION FEATURES & SAVE
    # --------------------------------------------------------------------------
    print("Dropping low-information features...")
    feature_cols = [c for c in feat_df.columns if c not in id_cols]
    stats = []
    for c in feature_cols:
        s = feat_df[c]
        nonna = s.dropna()
        missing_pct = s.isna().mean()
        uniq = s.nunique()
        single_val_pct = nonna.value_counts(normalize=True).iloc[0] if not nonna.empty else 1.0
        stats.append({"name": c, "missing_pct": missing_pct, "unique": uniq, "single_value_pct": single_val_pct})

    stats_df = pd.DataFrame(stats)
    to_drop = set(stats_df[stats_df["missing_pct"] > config['drop_if_missing_pct_gt']].name) | \
              set(stats_df[stats_df["single_value_pct"] > config['drop_if_single_value_pct']].name)
    
    report["dropped"] = sorted(list(to_drop))
    feat_df = feat_df.drop(columns=[c for c in to_drop if c in feat_df.columns], errors='ignore')
    
    final_catalog = [item for item in catalog if item['name'] not in to_drop]
    stats_map = stats_df.set_index('name').to_dict('index')
    for item in final_catalog:
        if item['name'] in stats_map:
            item.update(stats_map[item['name']])

    print(f"Dropped {len(to_drop)} features. Final shape: {feat_df.shape}")
    
    ts = datetime.now().strftime("%Y%m%d-%H%M%S")
    feat_path_parq = p_out_dir / f"feature_table_v{ts}.parquet"
    feat_path_csv = p_out_dir / f"feature_table_v{ts}.csv"
    catalog_path = p_out_dir / "feature_catalog.json"
    report_path = p_out_dir / "encoding_report.json"
    
    feat_df.to_parquet(feat_path_parq, index=False)
    feat_df.to_csv(feat_path_csv, index=False, encoding="utf-8-sig")
    Path(catalog_path).write_text(json.dumps(final_catalog, ensure_ascii=False, indent=2), encoding="utf-8")
    Path(report_path).write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding="utf-8")

    print("\n✔ Stage 2 Outputs:")
    print(f"  - Features (Parquet) → {feat_path_parq}")
    print(f"  - Features (CSV)     → {feat_path_csv}")
    print(f"  - Feature Catalog    → {catalog_path}")
    print(f"  - Encoding Report    → {report_path}")
    print("\n🏁 --- Stage 2 Complete --- 🏁")

    return {
        "feature_dataframe": feat_df, "feature_catalog": final_catalog,
        "encoding_report": report, "feature_parquet_path": str(feat_path_parq),
        "feature_csv_path": str(feat_path_csv), "feature_catalog_path": str(catalog_path),
        "encoding_report_path": str(report_path)
    }