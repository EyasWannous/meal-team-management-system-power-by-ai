# Place all your imports at the top of the file
import json
import math
import pandas as pd
import numpy as np
from pathlib import Path
from datetime import datetime
from collections import defaultdict
from scipy import stats
import matplotlib.pyplot as plt
from typing import Dict, Any, List, Optional

def run_stage_4_association_analysis(
    feature_dataframe: pd.DataFrame,
    feature_catalog: List[Dict[str, Any]],
    output_dir: str,
    config: Optional[Dict[str, Any]] = None
) -> Dict[str, Any]:
    """
    Performs Stage 4: Association analysis for categorical variables.
    (Corrected to restore assoc_pairs_preview.csv)
    """
    # ... (all the code from the previous version of Stage 4 remains the same until the final "SAVE OUTPUTS" section)
    # 1. SETUP
    # 2. HELPER FUNCTIONS
    # 3. SELECT CANDIDATE VARIABLES
    # 4. GENERATE AND TEST PAIRS
    # ... (No changes in the above sections)
    
    # 1. SETUP: Default configuration and paths
    # --------------------------------------------------------------------------
    print("🚀 --- Starting Stage 4: Association Analysis --- 🚀")

    if config is None:
        config = {}

    default_config = {
        "max_levels": 12, "min_valid_n": 20, "pair_mode": "targets_vs_all",
        "fdr_q": 0.25, "p_thresh": 0.05, "max_pairs_test": 50_000, "min_level_freq": 5,
        "exclude_tautology_patterns": ["complaint", "recommend", "satisfaction", "inclusion", "safety", "outcome"],
        "include_groups": {"demo_grp", "access_grp", "participation_grp", "preference_grp", "quality_grp"},
        "high_flag_threshold": 0.80,
    }
    config = {**default_config, **config}

    p_out_dir = Path(output_dir)
    p_out_dir.mkdir(parents=True, exist_ok=True)
    
    df = feature_dataframe.copy()
    catalog = feature_catalog

    print(f"Input dataframe shape: {df.shape}, Catalog entries: {len(catalog)}")
    
    # 2. HELPER FUNCTIONS (STATISTICAL AND DATA PREP)
    # --------------------------------------------------------------------------
    parent_to_onehots = defaultdict(list)
    for e in catalog:
        if e.get("encoding") == "onehot": parent_to_onehots[e["source"]].append(e["name"])

    def reconstruct_parent_series(parent):
        if parent in df.columns: return df[parent].rename(parent)
        oh_cols = [c for c in parent_to_onehots.get(parent, []) if c in df.columns and not c.endswith("__NA")]
        if not oh_cols: return None
        m = df[oh_cols].fillna(0)
        picked = m.idxmax(axis=1)
        picked[m.sum(axis=1) == 0] = pd.NA
        return picked.str.split("__").str[-1].rename(parent)

    def compress_levels(series, min_count):
        vc = series.value_counts(dropna=True)
        rare = set(vc[vc < min_count].index)
        return series.apply(lambda v: "OTHER" if pd.notna(v) and v in rare else v)

    def chi2_or_fisher(table):
        r, c = table.shape
        if r < 2 or c < 2: return np.nan, 0, 1.0, "invalid_shape", False
        chi2, p, dof, exp = stats.chi2_contingency(table, correction=False)
        expected_ok = not ((exp < 5).sum() / exp.size > 0.20 or (exp == 0).any())
        if r == 2 and c == 2:
            if not expected_ok:
                _, p = stats.fisher_exact(table)
                return chi2, 1, p, "fisher", expected_ok
            else:
                _, p_yates, _, _ = stats.chi2_contingency(table, correction=True)
                return chi2, 1, p_yates, "chi2_yates", expected_ok
        return chi2, dof, p, "chi2", expected_ok

    def cramers_v_bias_corrected(chi2, n, r, c):
        if n == 0 or min(r,c) < 2: return np.nan
        phi2 = chi2 / n
        if n > 1:
            phi2_corr = max(0.0, phi2 - ((r - 1) * (c - 1)) / (n - 1))
            r_corr = r - (r - 1)**2 / (n - 1)
            c_corr = c - (c - 1)**2 / (n - 1)
            denom = min(r_corr - 1, c_corr - 1)
            if denom < 1e-9: return 0.0
            return math.sqrt(phi2_corr / denom)
        return 0.0

    def bh_fdr(pvals, q):
        p = np.array(pvals)
        n = len(p)
        if n == 0: return np.array([])
        order = np.argsort(p)
        ranked = np.empty_like(p)
        ranked[order] = p[order] * n / (np.arange(1, n + 1))
        return np.minimum.accumulate(ranked[np.argsort(order)])

    # 3. SELECT CANDIDATE VARIABLES FOR TESTING
    # --------------------------------------------------------------------------
    print("Selecting candidate variables for association testing...")
    candidates, meta_info = {}, {}
    
    parents_seen = {e["source"] for e in catalog if e.get("encoding") == "onehot"} | \
                   {e["name"] for e in catalog if e.get("encoding") == "label"}
    for p in sorted(parents_seen):
        grp = next((x.get("group") for x in catalog if x.get("source") == p or x.get("name") == p), "unknown")
        if grp not in config["include_groups"]: continue
        s = reconstruct_parent_series(p)
        if s is None: continue
        s = compress_levels(s, config["min_level_freq"]).astype("category")
        valid_n, levels = s.notna().sum(), s.nunique()
        if valid_n >= config["min_valid_n"] and 2 <= levels <= config["max_levels"]:
            candidates[p], meta_info[p] = s, {"kind": "parent", "group": grp, "levels": levels}

    def add_candidate(name, series, kind, group="kpi"):
        s_numeric = pd.to_numeric(series, errors='coerce')
        if s_numeric.notna().sum() >= config["min_valid_n"]:
            candidates[name], meta_info[name] = s_numeric.astype("Int8"), {"kind": kind, "group": group, "levels": 2}

    for col in df.columns:
        if col.startswith("kpi__"): add_candidate(col, df[col], "binary_kpi")
            
    def _add_high_flag(score_col, flag_name):
        if score_col in df.columns:
            s = pd.to_numeric(df[score_col], errors="coerce")
            if s.notna().sum() > 0:
                thr = config["high_flag_threshold"] if s.notna().sum() >= 30 else s.quantile(0.8)
                flag = (s >= thr).astype("Int8")
                add_candidate(flag_name, flag, "derived_flag")

    _add_high_flag("kpi__SatisfactionIndex", "high_satisfaction")
    _add_high_flag("kpi__InclusionIndex", "high_inclusion")
    _add_high_flag("kpi__OutcomeIndex", "high_outcome")
    
    print(f"Found {len(candidates)} candidate variables.")

    # 4. GENERATE AND TEST PAIRS
    # --------------------------------------------------------------------------
    def _is_tautology(a, b):
        la, lb = a.lower(), b.lower()
        return any(t in la and t in lb for t in config["exclude_tautology_patterns"])

    names = list(candidates.keys())
    targets = [n for n, m in meta_info.items() if m["kind"] in ("binary_kpi", "derived_flag")]
    
    pairs = []
    if config["pair_mode"] == "targets_vs_all" and targets:
        non_targets = [n for n in names if n not in targets]
        pairs = [(t, o) for t in targets for o in non_targets if not _is_tautology(t, o)]
    else:
        pairs = [(names[i], names[j]) for i in range(len(names)) for j in range(i + 1, len(names)) if not _is_tautology(names[i], names[j])]

    pairs = pairs[:config["max_pairs_test"]]
    print(f"Generated {len(pairs)} pairs for testing...")

    rows = []
    for x_name, y_name in pairs:
        x, y = candidates[x_name], candidates[y_name]
        mask = x.notna() & y.notna()
        n = mask.sum()
        if n < config["min_valid_n"]: continue
        
        table = pd.crosstab(x[mask], y[mask]).values
        r, c = table.shape
        if r < 2 or c < 2: continue
        
        chi2, dof, p, test, ok = chi2_or_fisher(table)
        if not ok and (r > 2 or c > 2): continue
        
        v = cramers_v_bias_corrected(chi2, n, r, c)
        rows.append({"var_x": x_name, "var_y": y_name, "n": n, "p": p, "p_adj": 0.0, "cramer_v": v, "test": test})

    if not rows:
        print("⚠️ No valid pairs were tested. Aborting stage.")
        return {}
        
    assoc_df = pd.DataFrame(rows)
    assoc_df["p_adj"] = bh_fdr(assoc_df["p"], q=config["fdr_q"])
    assoc_df = assoc_df.sort_values(["p_adj", "cramer_v"], ascending=[True, False]).reset_index(drop=True)
    sig_df = assoc_df[assoc_df["p_adj"] < config["p_thresh"]].copy()

    print(f"Found {len(sig_df)} significant pairs (p_adj < {config['p_thresh']}).")
    
    # 5. GENERATE AND SAVE OUTPUTS
    # --------------------------------------------------------------------------
    pairs_csv = p_out_dir / "assoc_pairs.csv"
    assoc_df.to_csv(pairs_csv, index=False, encoding="utf-8-sig")
    print(f"✔ All tested pairs saved → {pairs_csv}")
    
    # ***** FIX STARTS HERE *****
    # This section was missing from the previous refactoring. It is now restored.
    if not assoc_df.empty:
        top10 = assoc_df.nsmallest(10, "p_adj")
        preview_csv = p_out_dir / "assoc_pairs_preview.csv"
        top10.to_csv(preview_csv, index=False, encoding="utf-8-sig")
        print(f"✔ Top 10 pairs preview saved → {preview_csv}")
    # ***** FIX ENDS HERE *****

    all_vars = sorted(set(assoc_df["var_x"]) | set(assoc_df["var_y"]))
    mat = pd.DataFrame(np.nan, index=all_vars, columns=all_vars)
    for _, r in assoc_df.iterrows():
        mat.loc[r["var_x"], r["var_y"]] = mat.loc[r["var_y"], r["var_x"]] = r["cramer_v"]
    np.fill_diagonal(mat.values, 0.0)
    mat_path = p_out_dir / "assoc_matrix.parquet"
    mat.to_parquet(mat_path)
    print(f"✔ Association matrix saved → {mat_path}")
    
    heatmap_path = None
    if not sig_df.empty:
        involved = sorted(set(sig_df["var_x"]) | set(sig_df["var_y"]))
        top_vars = mat.loc[involved, involved].abs().sum().nlargest(min(20, len(involved))).index
        H = mat.loc[top_vars, top_vars]
        fig, ax = plt.subplots(figsize=(max(8, len(top_vars)*0.5), max(6, len(top_vars)*0.5)))
        im = ax.imshow(H.values, cmap='viridis', interpolation="nearest")
        ax.set_xticks(np.arange(len(top_vars))), ax.set_yticks(np.arange(len(top_vars)))
        ax.set_xticklabels(top_vars, rotation=90), ax.set_yticklabels(top_vars)
        ax.set_title("Cramér's V (Significant Pairs)"), fig.colorbar(im)
        heatmap_path = p_out_dir / "assoc_heatmap.png"
        fig.tight_layout(), fig.savefig(heatmap_path, dpi=150), plt.close(fig)
        print(f"✔ Heatmap saved → {heatmap_path}")
    else:
        print("ℹ No significant pairs, heatmap skipped.")
        
    params_serializable = config.copy()
    for key, value in params_serializable.items():
        if isinstance(value, set):
            params_serializable[key] = sorted(list(value))

    report = {
        "generated_at": datetime.now().isoformat(), "n_candidates": len(candidates),
        "pair_mode": config["pair_mode"], "tested_pairs": len(assoc_df),
        "significant_pairs": len(sig_df), "params": params_serializable
    }

    rep_path = p_out_dir / "assoc_report.json"
    rep_path.write_text(json.dumps(report, indent=2))
    print(f"✔ Final report saved → {rep_path}")
    print("\n🏁 --- Stage 4 Complete --- 🏁")

    return {
        "associations_dataframe": assoc_df, "association_matrix_dataframe": mat,
        "significant_pairs_dataframe": sig_df, "assoc_pairs_path": str(pairs_csv),
        "assoc_matrix_path": str(mat_path),
        "assoc_heatmap_path": str(heatmap_path) if heatmap_path else None,
        "assoc_report_path": str(rep_path)
    }