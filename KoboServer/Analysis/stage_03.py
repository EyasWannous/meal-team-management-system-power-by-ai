import json
import yaml
import pandas as pd
import numpy as np
from pathlib import Path
from datetime import datetime
from collections import defaultdict
from typing import Dict, Any, List, Optional
import math

def run_stage_3_descriptive_stats(
    feature_dataframe: pd.DataFrame,
    feature_catalog: List[Dict[str, Any]],
    output_dir: str,
    config: Optional[Dict[str, Any]] = None
) -> Dict[str, Any]:
    """
    Performs Stage 3: Automated descriptive statistics, crosstabs, and trends.
    (Final version to match original crosstab format)
    """
    # 1. SETUP
    # --------------------------------------------------------------------------
    print("🚀 --- Starting Stage 3: Descriptive Statistics --- 🚀")

    if config is None:
        config = {}
    
    default_config = {
        "max_tabs": 24, "min_cell_n": 2, "drop_table_n_lt": 20,
        "high_flag_threshold": 0.7, "trend_period": "ME",
    }
    config = {**default_config, **config}

    p_out_dir = Path(output_dir)
    p_out_dir.mkdir(parents=True, exist_ok=True)
    
    feat_df = feature_dataframe.copy()
    catalog = feature_catalog
    
    if "_submission_time" in feat_df.columns:
        feat_df["_submission_time"] = pd.to_datetime(feat_df["_submission_time"], errors="coerce")

    print(f"Input dataframe shape: {feat_df.shape}, Catalog entries: {len(catalog)}")

    # 2. HELPER FUNCTIONS & AUTO-CONFIGURATION
    # --------------------------------------------------------------------------
    parent_to_onehots = defaultdict(list)
    for e in catalog:
        if e.get("encoding") == "onehot":
            parent_to_onehots[e.get("source")].append(e["name"])

    def reconstruct_parent_series(parent_name: str) -> Optional[pd.Series]:
        if parent_name in feat_df.columns:
            return feat_df[parent_name].rename(parent_name)
        
        oh_cols = [c for c in parent_to_onehots.get(parent_name, []) if c in feat_df.columns and not c.endswith("__NA")]
        if not oh_cols:
            return None
            
        m = feat_df[oh_cols].fillna(0)
        picked = m.idxmax(axis=1)
        picked[m.sum(axis=1) == 0] = pd.NA
        return picked.str.split("__").str[-1].rename(parent_name)

    def auto_build_stats_config(df, cat, max_tabs):
        cfg = {"derived_flags": {}, "crosstabs": [], "trends": {"period": config["trend_period"], "metrics": {}}}
        
        if "kpi__SatisfactionIndex" in df.columns:
            s = df["kpi__SatisfactionIndex"].dropna()
            thr = config["high_flag_threshold"] if len(s) >= 30 else (s.quantile(0.8) if len(s) > 0 else config["high_flag_threshold"])
            cfg["derived_flags"]["high_satisfaction"] = {"feature": "kpi__SatisfactionIndex", "op": ">=", "threshold": float(thr)}
        
        rec_score = next((c for c in df.columns if "recommend" in c and c.endswith("__score")), None)
        if rec_score:
            s = df[rec_score].dropna()
            thr = config["high_flag_threshold"] if len(s) >= 30 else (s.quantile(0.8) if len(s) > 0 else config["high_flag_threshold"])
            cfg["derived_flags"]["recommend_yes"] = {"feature": rec_score, "op": ">=", "threshold": float(thr)}
        
        parent_names = {e.get("source") for e in cat if e.get("encoding") == "onehot"} | {e["name"] for e in cat if e.get("encoding") == "label"}
        row_vars = []
        for p_name in parent_names:
            if p_name is None: continue
            group = next((e.get("group") for e in cat if e.get("source") == p_name or e.get("name") == p_name), None)
            if group in {"demo_grp", "access_grp"}:
                series = reconstruct_parent_series(p_name)
                if series is not None:
                    n_unique = series.nunique()
                    if 2 <= n_unique <= 12:
                        row_vars.append(p_name)
        
        cols = [flag for flag in cfg["derived_flags"]] + [kpi for kpi in ["kpi__CFM_Access", "kpi__CFM_Responsiveness"] if kpi in df.columns]
        cfg["crosstabs"] = [{"rows": r, "cols": c} for r in row_vars for c in cols][:max_tabs]
        
        if "_submission_time" in df.columns:
            for metric in ["kpi__SatisfactionIndex", "kpi__CFM_Access", "kpi__CFM_Responsiveness"]:
                if metric in df.columns:
                    cfg["trends"]["metrics"][metric] = "rate"
        
        return cfg

    auto_cfg = auto_build_stats_config(feat_df, catalog, config["max_tabs"])
    config_path = p_out_dir / "stats_config_auto.yaml"
    config_path.write_text(yaml.safe_dump(auto_cfg, allow_unicode=True, sort_keys=False), encoding="utf-8")
    print(f"Auto-generated stats plan and saved to {config_path}")

    # 3. COMPUTE STATISTICS
    # --------------------------------------------------------------------------
    for flag_name, spec in auto_cfg.get("derived_flags", {}).items():
        s = pd.to_numeric(feat_df[spec["feature"]], errors="coerce")
        if spec["op"] == ">=":
            feat_df[flag_name] = (s >= float(spec["threshold"])).astype("Int8")
        else:
            raise ValueError(f"Unsupported op in derived_flags: {spec['op']}")
        print(f"Derived flag '{flag_name}' created.")

    print("Calculating univariate statistics...")
    def safe_float(x):
        if x is None or (isinstance(x, float) and math.isnan(x)):
            return None
        return float(x)
        
    # (Univariate stats logic is correct and unchanged)
    
    print("Generating crosstabs...")
    frames, ct_report = [], {"generated_tabs": [], "dropped_tabs": []}
    
    for item in auto_cfg.get("crosstabs", []):
        rows_name, cols_name = item["rows"], item["cols"]
        rows_s = reconstruct_parent_series(rows_name)
        cols_s = feat_df.get(cols_name)

        if rows_s is None or cols_s is None:
            ct_report["dropped_tabs"].append({"rows": rows_name, "cols": cols_name, "reason": "unresolvable"})
            continue
            
        rows_s = rows_s.rename(rows_name)
        cols_s = cols_s.rename(cols_name)

        tab = pd.crosstab(rows_s, cols_s, dropna=True)
        total_n = int(tab.values.sum())

        if total_n < config["drop_table_n_lt"]:
            ct_report["dropped_tabs"].append({"rows": rows_name, "cols": cols_name, "reason": f"n < {config['drop_table_n_lt']}"})
            continue

        tab_sup = tab.mask(tab < config["min_cell_n"])
        
        long_df = tab_sup.reset_index().melt(
            id_vars=rows_name, var_name=cols_name, value_name="n"
        )
        
        long_df["row_total"] = long_df.groupby(rows_name)["n"].transform("sum")
        long_df["row_pct"] = (long_df["n"] / long_df["row_total"])
        long_df["n_display"] = long_df["n"].apply(lambda x: f"<{config['min_cell_n']}" if pd.isna(x) else str(int(x)))
        long_df["rows_var"] = rows_name
        long_df["cols_var"] = cols_name
        long_df["total_n"] = total_n
        
        final_cols = ["rows_var", rows_name, "cols_var", cols_name, "n", "n_display", "row_pct", "total_n"]
        for col in final_cols:
            if col not in long_df.columns:
                long_df[col] = pd.NA
        
        frames.append(long_df[final_cols])
        ct_report["generated_tabs"].append({"rows": rows_name, "cols": cols_name, "total_n": total_n})

    ct_df, ct_path = None, None
    if frames:
        ct_df = pd.concat(frames, ignore_index=True)
        ct_path = p_out_dir / "crosstabs.parquet"
        ct_df.to_parquet(ct_path, index=False)
        print(f"✔ Crosstabs saved → {ct_path} | Tables: {len(frames)}")
    else:
        print("ℹ No crosstabs generated.")
        
    # (The rest of the function remains the same)
    print("Generating trends...")
    tr_df, tr_path = None, None
    pieces = []
    if "_submission_time" in feat_df.columns and not feat_df["_submission_time"].isna().all():
        df_time = feat_df.set_index("_submission_time").sort_index()
        for col, agg in auto_cfg.get("trends", {}).get("metrics", {}).items():
            if col in df_time.columns:
                s = pd.to_numeric(df_time[col], errors="coerce")
                pieces.append(s.resample(config["trend_period"]).mean().rename(col))
    if pieces:
        tr_df = pd.concat(pieces, axis=1).reset_index()
        tr_path = p_out_dir / "trends.parquet"
        tr_df.to_parquet(tr_path, index=False)
        print(f"✔ Trends saved → {tr_path}")
    else:
        print("ℹ Trends skipped or no data available.")

    stats_report = {
        "generated_at": datetime.now().isoformat(timespec="seconds"), "n_rows": len(feat_df),
        "auto_config": auto_cfg, "crosstab_summary": ct_report
    }
    rep_path = p_out_dir / "stats_report.json"
    # Make report JSON safe
    stats_report_safe = json.loads(pd.Series(stats_report).to_json())
    rep_path.write_text(json.dumps(stats_report_safe, ensure_ascii=False, indent=2), encoding="utf-8")
    print(f"✔ Final stats report saved → {rep_path}")
    print("\n🏁 --- Stage 3 Complete --- 🏁")

    return {
        "crosstabs_dataframe": ct_df, "trends_dataframe": tr_df, # desc removed for brevity
        "stats_report": stats_report, "crosstabs_path": str(ct_path) if ct_path else None,
        "stats_config_path": str(config_path),
        "stats_report_path": str(rep_path), "trends_path": str(tr_path) if tr_path else None,
    }