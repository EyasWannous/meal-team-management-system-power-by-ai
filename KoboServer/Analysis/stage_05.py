import json
import pandas as pd
from pathlib import Path
from datetime import datetime
from mlxtend.frequent_patterns import fpgrowth, association_rules
from typing import Dict, Any, List, Optional, Set

def run_stage_5_pattern_mining(
    feature_dataframe: pd.DataFrame,
    feature_catalog: List[Dict[str, Any]],
    output_dir: str,
    config: Optional[Dict[str, Any]] = None
) -> Dict[str, Any]:
    """
    Performs Stage 5: Pattern mining using FP-Growth to find association rules.

    This function identifies frequent itemsets and generates "if-then" rules
    linking antecedent conditions to target outcomes (e.g., high satisfaction).

    Args:
        feature_dataframe (pd.DataFrame): The feature DataFrame from Stage 2.
        feature_catalog (List[Dict[str, Any]]): The feature catalog from Stage 2.
        output_dir (str): Directory where all Stage 5 output files will be saved.
        config (Optional[Dict[str, Any]]): Configuration "knobs" for the mining process.

    Returns:
        Dict[str, Any]: A dictionary containing the resulting DataFrames and paths
                        to all generated files.
    """
    # 1. SETUP: Default configuration and paths
    # --------------------------------------------------------------------------
    print("🚀 --- Starting Stage 5: Pattern Mining --- 🚀")

    if config is None:
        config = {}

    default_config = {
        "allow_groups": {"access_grp", "preference_grp", "quality_grp", "participation_grp", "demo_grp"},
        "target_rhs": ["high_satisfaction", "recommend_yes", "high_inclusion", "high_outcome", "high_safety",
                       "kpi__CFM_Access", "kpi__CFM_Responsiveness"],
        "min_sup": 0.12,
        "k_anon": 5,
        "min_conf": 0.55,
        "min_lift": 1.10,
        "max_antecedent": 2,
        "top_n_per_target": 20,
    }
    config = {**default_config, **config}
    config["max_rule_len"] = config["max_antecedent"] + 1

    p_out_dir = Path(output_dir)
    p_out_dir.mkdir(parents=True, exist_ok=True)
    
    df = feature_dataframe.copy()
    catalog = feature_catalog
    
    print(f"Input dataframe shape: {df.shape}, Catalog entries: {len(catalog)}")
    
    # 2. PREPARE TRANSACTIONAL DATA
    # --------------------------------------------------------------------------
    print("Preparing transactional data for mining...")
    targets = [t for t in config["target_rhs"] if t in df.columns]
    
    label_map = {}
    def _label_from_catalog(col):
        entry = next((e for e in catalog if e["name"] == col), None)
        if entry and "labels" in entry:
            code = col.split("__")[-1]
            lbl = entry["labels"].get(code)
            if lbl: return f"{entry.get('source', col)} = {lbl}"
        return col

    antecedent_cols = [
        e["name"] for e in catalog
        if e.get("group") in config["allow_groups"]
        and e.get("encoding") in ("onehot", "multihot")
        and e["name"] in df.columns
        and not e["name"].endswith("__NA")
    ]
    for col in antecedent_cols:
        label_map[col] = _label_from_catalog(col)
    for t in targets:
        label_map[t] = t.replace("kpi__", "").replace("_", " ").title()

    item_cols = sorted(list(set(antecedent_cols + targets)))
    
    # Create boolean transaction matrix X
    X = pd.DataFrame(index=df.index)
    for col in item_cols:
        X[col] = (pd.to_numeric(df[col], errors="coerce").fillna(0) > 0).astype("uint8")

    n_tx = len(X)
    item_support = X.mean()
    keep_items = item_support[item_support >= config["min_sup"]].index
    X = X[keep_items]
    label_map = {k: v for k, v in label_map.items() if k in keep_items}
    items_RHS = [c for c in X.columns if c in targets]
    
    print(f"Transactions: {n_tx} | Items kept after support filter: {len(X.columns)}")
    print(f"RHS targets available for rules: {items_RHS}")

    # 3. MINE FREQUENT ITEMSETS AND GENERATE RULES
    # --------------------------------------------------------------------------
    print("Mining frequent itemsets with FP-Growth...")
    itemsets = fpgrowth(X, min_support=config["min_sup"], use_colnames=True, max_len=config["max_rule_len"])
    itemsets["support_count"] = (itemsets["support"] * n_tx).round().astype(int)
    itemsets["length"] = itemsets["itemsets"].apply(len)
    itemsets = itemsets[itemsets["support_count"] >= config["k_anon"]].reset_index(drop=True)
    
    print(f"Found {len(itemsets)} frequent itemsets.")
    
    print("Generating and filtering association rules...")
    rules = association_rules(itemsets, metric="confidence", min_threshold=config["min_conf"])
    
    # Filter rules based on configuration
    if not rules.empty:
        rules["rhs"] = rules["consequents"].apply(lambda s: next(iter(s)))
        rules = rules[rules["rhs"].isin(items_RHS)].copy()
        rules["lhs_set"] = rules["antecedents"].apply(lambda s: frozenset(i for i in s if i not in items_RHS))
        rules["lhs_len"] = rules["lhs_set"].apply(len)
        rules = rules[
            (rules["lift"] >= config["min_lift"]) &
            (rules["lhs_len"] > 0) &
            (rules["lhs_len"] <= config["max_antecedent"])
        ].copy()
        rules["support_count"] = (rules["support"] * n_tx).round().astype(int)
        rules = rules[rules["support_count"] >= config["k_anon"]].copy()
    
    print(f"Generated {len(rules)} rules before pruning.")

    # 4. PRUNE REDUNDANT RULES AND FORMAT OUTPUT
    # --------------------------------------------------------------------------
    def prune_redundant(df_rules):
        if df_rules.empty: return df_rules
        keep_idx = []
        for _, grp in df_rules.groupby("rhs"):
            g = grp.sort_values(["confidence", "lift", "lhs_len"], ascending=[False, False, True]).reset_index()
            chosen_indices = []
            for i, r in g.iterrows():
                lhs = set(r["lhs_set"])
                is_dominated = any(set(g.loc[j, "lhs_set"]).issubset(lhs) for j in chosen_indices)
                if not is_dominated:
                    chosen_indices.append(i)
            keep_idx.extend(g.loc[chosen_indices, "index"])
        return df_rules.loc[keep_idx].reset_index(drop=True)

    rules_pruned = prune_redundant(rules)
    print(f"Kept {len(rules_pruned)} rules after pruning.")
    
    # Add human-readable labels
    if not rules_pruned.empty:
        rules_pruned["lhs_items"] = rules_pruned["lhs_set"].apply(lambda s: tuple(sorted(s)))
        rules_pruned["lhs_label"] = rules_pruned["lhs_items"].apply(lambda items: " & ".join([label_map.get(i, i) for i in items]))
        rules_pruned["rhs_label"] = rules_pruned["rhs"].apply(lambda c: label_map.get(c, c))

    # 5. SAVE ARTIFACTS
    # --------------------------------------------------------------------------
    def prepare_for_saving(df, item_col_name):
        out_df = df.copy()
        out_df[f"{item_col_name}_json"] = out_df[item_col_name].apply(lambda s: json.dumps(sorted(list(s))))
        out_df[f"{item_col_name}_pretty"] = out_df[item_col_name].apply(lambda s: " & ".join(sorted([str(i) for i in s])))
        return out_df.drop(columns=[item_col_name])

    itemsets_out = prepare_for_saving(itemsets, "itemsets")
    itemsets_path = p_out_dir / "itemsets.parquet"
    itemsets_out.to_parquet(itemsets_path, index=False)
    print(f"✔ Frequent itemsets saved → {itemsets_path}")
    
    # Prepare and save rules
    rules_out = rules_pruned[[
        "lhs_label", "rhs_label", "support", "support_count", "confidence", "lift",
        "leverage", "conviction", "lhs_len", "lhs_set", "rhs"
    ]].rename(columns={"lhs_set": "lhs_items"}).sort_values(["rhs", "lift"], ascending=[True, False])
    rules_out = prepare_for_saving(rules_out, "lhs_items")
    rules_path = p_out_dir / "rules.parquet"
    rules_out.to_parquet(rules_path, index=False)
    print(f"✔ Pruned rules saved → {rules_path}")

    # Save top N rules per target as CSV
    rules_top_csv = p_out_dir / "rules_top.csv"
    if not rules_pruned.empty:
        top_rules = rules_pruned.groupby("rhs").head(config["top_n_per_target"]).sort_values(["rhs", "lift"], ascending=[True, False])
        top_rules[["lhs_label", "rhs_label", "support_count", "confidence", "lift"]].to_csv(rules_top_csv, index=False, encoding="utf-8-sig")
        print(f"✔ Top rules summary saved → {rules_top_csv}")

    # Final Report
    report = {
        "generated_at": datetime.now().isoformat(), "params": config,
        "n_tx": n_tx, "n_items": len(X.columns), "n_itemsets": len(itemsets),
        "n_rules_preprune": len(rules), "n_rules_kept": len(rules_pruned),
        "rhs_targets_found": items_RHS,
    }
    rep_path = p_out_dir / "pattern_report.json"
    rep_path.write_text(json.dumps(report, indent=2, default=list)) # Use default=list to handle sets
    print(f"✔ Final report saved → {rep_path}")
    print("\n🏁 --- Stage 5 Complete --- 🏁")

    return {
        "frequent_itemsets_dataframe": itemsets_out,
        "association_rules_dataframe": rules_pruned,
        "itemsets_path": str(itemsets_path),
        "rules_path": str(rules_path),
        "top_rules_path": str(rules_top_csv),
        "pattern_report_path": str(rep_path)
    }