# Place all your imports at the top of the file
import json
import warnings
import pandas as pd
import numpy as np
from pathlib import Path
from datetime import datetime
from collections import defaultdict
from kmodes.kmodes import KModes
from sklearn.metrics import silhouette_score
import matplotlib.pyplot as plt
from typing import Dict, Any, List, Optional

def run_stage_6_segmentation(
    feature_dataframe: pd.DataFrame,
    feature_catalog: List[Dict[str, Any]],
    output_dir: str,
    config: Optional[Dict[str, Any]] = None
) -> Dict[str, Any]:
    """
    Performs Stage 6: Respondent segmentation using K-Modes clustering.
    (Corrected to restore diagnostic plots and tidy profiles)
    """
    # ... (all the code from the previous version of Stage 6 remains the same until the "GENERATE PROFILES AND OUTPUTS" section)
    # 1. SETUP
    # 2. FEATURE SELECTION
    # 3. DETERMINE OPTIMAL K AND RUN K-MODES
    # ... (No changes in the above sections)
    
    # 1. SETUP: Default configuration and paths
    # --------------------------------------------------------------------------
    print("🚀 --- Starting Stage 6: Respondent Segmentation --- 🚀")
    warnings.filterwarnings("ignore", category=FutureWarning)

    if config is None:
        config = {}

    default_config = {
        "groups_for_cluster": {"demo_grp", "access_grp", "preference_grp", "participation_grp", "quality_grp"},
        "min_prevalence": 0.07, "max_prevalence": 0.90, "max_total_features": 35,
        "k_range": (2, 6), "n_init": 5, "elbow_delta": 0.10,
        "min_cluster_size_fr": 0.10, "random_state": 42, "low_sil_fallback": 0.02,
        "min_kpi_n": 6, "kpi_prefixes": ("kpi__",), "flag_prefixes": ("high_", "recommend_yes")
    }
    config = {**default_config, **config}

    p_out_dir = Path(output_dir)
    p_out_dir.mkdir(parents=True, exist_ok=True)
    
    df = feature_dataframe.copy()
    id_cols = [c for c in ["_id", "_submission_time"] if c in df.columns]

    # 2. FEATURE SELECTION FOR CLUSTERING
    # --------------------------------------------------------------------------
    print("Selecting and preparing features for clustering...")
    parent_to_onehots = defaultdict(list)
    for e in feature_catalog:
        if e.get("encoding") == "onehot": parent_to_onehots[e["source"]].append(e["name"])

    parents_data = {}
    for parent, cols in parent_to_onehots.items():
        valid_cols = [c for c in cols if c in df.columns and not c.endswith("__NA")]
        if not valid_cols: continue
        m = df[valid_cols].fillna(0)
        picked = m.idxmax(axis=1)
        picked[m.sum(axis=1) == 0] = "Unknown"
        parents_data[parent] = picked.str.split("__").str[-1]
    parents_df = pd.DataFrame(parents_data)

    bin_cols = [
        e["name"] for e in feature_catalog
        if e.get("group") in config["groups_for_cluster"]
        and e.get("encoding") in ("onehot", "multihot")
        and e["name"] in df.columns and not e["name"].endswith("__NA")
    ]
    
    prevalence = df[bin_cols].mean()
    bin_keep = prevalence[(prevalence >= config["min_prevalence"]) & (prevalence <= config["max_prevalence"])].index.tolist()
    n_parents = parents_df.shape[1]
    bin_keep = bin_keep[:max(0, config["max_total_features"] - n_parents)]
    bin_df = df[bin_keep].fillna(0).astype("int8")

    X = pd.concat([parents_df, bin_df], axis=1).astype("object")
    print(f"Clustering with {X.shape[1]} features ({n_parents} parents, {len(bin_keep)} binaries).")

    if X.shape[0] < 40 or X.shape[1] < 6:
        print("⚠️ Not enough data or features for stable clustering. Aborting stage.")
        return {"status": "aborted", "reason": "Insufficient data or features"}

    # 3. DETERMINE OPTIMAL K AND RUN K-MODES
    # --------------------------------------------------------------------------
    print("Finding optimal number of clusters (k)...")
    n = X.shape[0]
    min_cluster_size = max(5, int(config["min_cluster_size_fr"] * n))
    k_max_allowed = min(config["k_range"][1], n // min_cluster_size) if min_cluster_size > 0 else config["k_range"][1]
    k_range_actual = range(config["k_range"][0], k_max_allowed + 1)
    
    X_bin_for_sil = pd.concat([pd.get_dummies(parents_df, dummy_na=False, dtype=int), bin_df], axis=1)

    k_results, best_models = [], {}
    for k in k_range_actual:
        km = KModes(n_clusters=k, init="Cao", n_init=config["n_init"], verbose=0, random_state=config["random_state"])
        labels = km.fit_predict(X.values)
        if pd.Series(labels).value_counts().min() >= min_cluster_size:
            sil = silhouette_score(X_bin_for_sil.values, labels, metric="hamming")
            k_results.append({"k": k, "cost": km.cost_, "silhouette": sil})
            best_models[k] = (km, labels)

    if not k_results:
        print("⚠️ No valid clustering solution found that meets min_cluster_size. Aborting.")
        return {"status": "aborted", "reason": "Could not find a stable clustering solution"}

    k_df = pd.DataFrame(k_results).sort_values("k").reset_index(drop=True)
    k_df["rel_drop"] = -(k_df["cost"].diff() / k_df["cost"].shift(1))
    elbow_k_series = k_df.loc[k_df["rel_drop"] < config["elbow_delta"], "k"]
    elbow_k = elbow_k_series.min() if not elbow_k_series.empty else k_df["k"].min()
    cand_k_df = k_df.loc[k_df["k"] >= elbow_k]
    chosen_k = int(cand_k_df.loc[cand_k_df["silhouette"].idxmax()]["k"]) if not cand_k_df.empty else int(k_df.loc[k_df['silhouette'].idxmax()]['k'])
    if k_df["silhouette"].max() < config["low_sil_fallback"] and 2 in best_models:
        chosen_k = 2

    print(f"Optimal k chosen: {chosen_k}")
    model, labels = best_models[chosen_k]
    cluster_labels = pd.Series(labels, index=df.index, name="_cluster")

    # 4. GENERATE PROFILES AND OUTPUTS
    # --------------------------------------------------------------------------
    print("Generating cluster profiles and visualizations...")
    
    # ***** FIX STARTS HERE *****
    # This section restores the saving of diagnostic plots and the tidy profiles CSV.
    if not k_df.empty:
        fig, ax = plt.subplots(figsize=(6,4))
        ax.plot(k_df["k"], k_df["cost"], marker="o")
        ax.set_xlabel("k"); ax.set_ylabel("KModes cost"); ax.set_title("Elbow (cost vs k)")
        fig.tight_layout(); 
        elbow_path = p_out_dir / "seg_elbow.png"
        plt.savefig(elbow_path, dpi=160); plt.close(fig)
        print(f"✔ Elbow plot saved → {elbow_path}")

        fig, ax = plt.subplots(figsize=(6,4))
        ax.bar(k_df["k"], k_df["silhouette"])
        ax.set_xlabel("k"); ax.set_ylabel("Silhouette (Hamming)"); ax.set_title("Silhouette by k")
        fig.tight_layout(); 
        sil_path = p_out_dir / "seg_silhouette.png"
        plt.savefig(sil_path, dpi=160); plt.close(fig)
        print(f"✔ Silhouette plot saved → {sil_path}")
    
    assign_df = pd.concat([df[id_cols], cluster_labels], axis=1)
    assign_path = p_out_dir / "clusters_assignments.parquet"
    assign_df.to_parquet(assign_path, index=False)
    print(f"✔ Cluster assignments saved → {assign_path}")
    
    def make_json_safe(data):
        if isinstance(data, (np.int64, np.int32, np.int_)): return int(data)
        if isinstance(data, (np.float64, np.float32, np.float_)): return float(data)
        if isinstance(data, (set, frozenset)): return sorted(list(data))
        if isinstance(data, dict): return {k: make_json_safe(v) for k, v in data.items()}
        if isinstance(data, list): return [make_json_safe(v) for v in data]
        return data

    profiles, tidy_rows = {}, []
    kpi_cols = [c for c in df.columns if c.startswith(config["kpi_prefixes"]) or c.startswith(config["flag_prefixes"])]
    
    for cl in sorted(cluster_labels.unique()):
        mask = (cluster_labels == cl)
        prof = {"size": mask.sum(), "share": mask.mean()}
        
        parent_modes = []
        for p in parents_df.columns:
            vc_cl = parents_df.loc[mask, p].value_counts(normalize=True)
            if not vc_cl.empty:
                mode, cl_pct = vc_cl.index[0], vc_cl.iloc[0]
                base_pct = parents_df[p].value_counts(normalize=True).get(mode, 0)
                mode_data = {"parent": p, "mode": mode, "cluster_pct": cl_pct, "overall_pct": base_pct, "lift": cl_pct / base_pct if base_pct > 0 else np.inf}
                parent_modes.append(mode_data)
                tidy_rows.append({"cluster": cl, "type": "parent_mode", **mode_data})

        prof["parent_modes"] = sorted(parent_modes, key=lambda x: -x.get("lift", 0))[:5]
        
        bin_means_cl = bin_df.loc[mask].mean()
        bin_means_overall = bin_df.mean()
        bin_lift = bin_means_cl / bin_means_overall
        top_items_data = []
        for item, lift_val in bin_lift.nlargest(10).items():
            item_data = {"item": item, "cluster_rate": bin_means_cl[item], "overall_rate": bin_means_overall[item], "lift": lift_val}
            top_items_data.append(item_data)
            tidy_rows.append({"cluster": cl, "type": "top_item", **item_data})

        prof["top_items"] = top_items_data

        kpi_summary = {}
        for c in kpi_cols:
            s = df.loc[mask, c]
            if s.notna().sum() >= config["min_kpi_n"]:
                kpi_summary[c] = s.mean()
        prof["kpis"] = kpi_summary
        
        prof["title"] = f"{prof['parent_modes'][0]['parent']} = {prof['parent_modes'][0]['mode']}" if prof["parent_modes"] else f"Cluster {cl}"
        profiles[int(cl)] = prof
    
    profiles_safe = make_json_safe(profiles)
    prof_path = p_out_dir / "clusters_profiles.json"
    prof_path.write_text(json.dumps(profiles_safe, indent=2))
    print(f"✔ Cluster profiles saved → {prof_path}")

    if tidy_rows:
        tidy_path = p_out_dir / "clusters_profiles_tidy.csv"
        pd.DataFrame(tidy_rows).to_csv(tidy_path, index=False, encoding="utf-8-sig")
        print(f"✔ Tidy profiles saved → {tidy_path}")
    
    kpi_mat = pd.DataFrame({cl: prof["kpis"] for cl, prof in profiles_safe.items()}).T.dropna(axis=1, how='all')
    if not kpi_mat.empty:
        fig, ax = plt.subplots(figsize=(max(6, kpi_mat.shape[1] * 0.6), 3.5))
        im = ax.imshow(kpi_mat.values, cmap='viridis', aspect="auto")
        ax.set_xticks(range(kpi_mat.shape[1])); ax.set_xticklabels(kpi_mat.columns, rotation=90)
        ax.set_yticks(range(kpi_mat.shape[0])); ax.set_yticklabels(kpi_mat.index)
        ax.set_title("Cluster KPI Means/Rates"); fig.colorbar(im)
        heatmap_path = p_out_dir / "cluster_kpi_heatmap.png"
        fig.tight_layout(); plt.savefig(heatmap_path, dpi=150); plt.close(fig)
        print(f"✔ KPI heatmap saved → {heatmap_path}")

    report = {
        "generated_at": datetime.now().isoformat(), "params": config,
        "dims": {"parents": parents_df.shape[1], "binary": len(bin_keep), "total": X.shape[1]},
        "k_grid": k_df.replace({np.nan: None}).to_dict("records"), "chosen_k": chosen_k,
        "cluster_sizes": {k: v for k, v in cluster_labels.value_counts().items()}
    }
    report_safe = make_json_safe(report)
    rep_path = p_out_dir / "clusters_report.json"
    rep_path.write_text(json.dumps(report_safe, indent=2))
    print(f"✔ Final report saved → {rep_path}")
    print("\n🏁 --- Stage 6 Complete --- 🏁")

    return {
        "assignments_dataframe": assign_df, "profiles": profiles_safe, "kpi_matrix": kpi_mat,
        "assignments_path": str(assign_path), "profiles_path": str(prof_path),
        "report_path": str(rep_path),
    }