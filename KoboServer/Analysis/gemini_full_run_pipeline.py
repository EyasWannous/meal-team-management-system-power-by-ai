from pathlib import Path
import json

from gemini_stage_01 import run_stage_1_data_cleaning
from gemini_stage_02 import run_stage_2_feature_engineering
from gemini_stage_03 import run_stage_3_descriptive_stats
from gemini_stage_04 import run_stage_4_association_analysis
from gemini_stage_05 import run_stage_5_pattern_mining
from gemini_stage_06 import run_stage_6_segmentation
from gemini_stage_07 import run_stage_7_insight_synthesis

def run_full_pipeline(raw_csv_path, xlsform_path, main_output_dir):
    """
    Executes the entire 7-stage analysis pipeline from raw data to final insight.
    """
    print("🚀🚀🚀 STARTING FULL PIPELINE 🚀🚀🚀")
    
    # Convert paths to Path objects
    raw_csv_path = Path(raw_csv_path)
    xlsform_path = Path(xlsform_path)
    main_output_dir = Path(main_output_dir)
    
    # Ensure input files exist
    if not raw_csv_path.exists():
        raise FileNotFoundError(f"Input CSV file not found: {raw_csv_path}")
    if not xlsform_path.exists():
        raise FileNotFoundError(f"Input XLS form file not found: {xlsform_path}")
    
    # Create output directory if it doesn't exist
    main_output_dir.mkdir(parents=True, exist_ok=True)
    
    # Convert Path objects to strings for functions expecting strings
    raw_csv_path_str = str(raw_csv_path)
    xlsform_path_str = str(xlsform_path)
    main_output_dir_str = str(main_output_dir)
    
    # --- STAGE 1: Data Cleaning ---
    stage1_dir = main_output_dir / "stage1_clean"
    stage1_dir.mkdir(parents=True, exist_ok=True)
    stage_1_results = run_stage_1_data_cleaning(
        raw_csv_path=raw_csv_path_str,
        xlsform_path=xlsform_path_str,
        output_dir=str(stage1_dir)
    )

    # --- STAGE 2: Feature Engineering ---
    stage2_dir = main_output_dir / "stage2_features"
    stage2_dir.mkdir(parents=True, exist_ok=True)
    stage_2_results = run_stage_2_feature_engineering(
        cleaned_dataframe=stage_1_results["cleaned_dataframe"],
        xlsform_path=xlsform_path_str,
        stage_1_outputs=stage_1_results,
        output_dir=str(stage2_dir)
    )

    # --- STAGE 3: Descriptive Statistics ---
    stage3_dir = main_output_dir / "stage3_stats"
    stage3_dir.mkdir(parents=True, exist_ok=True)
    stage_3_results = run_stage_3_descriptive_stats(
        feature_dataframe=stage_2_results["feature_dataframe"],
        feature_catalog=stage_2_results["feature_catalog"],
        output_dir=str(stage3_dir)
    )
    
    # --- STAGE 4: Association Analysis ---
    stage4_dir = main_output_dir / "stage4_assoc"
    stage4_dir.mkdir(parents=True, exist_ok=True)
    stage_4_results = run_stage_4_association_analysis(
        feature_dataframe=stage_2_results["feature_dataframe"],
        feature_catalog=stage_2_results["feature_catalog"],
        output_dir=str(stage4_dir)
    )
    
    # --- STAGE 5: Pattern Mining ---
    stage5_dir = main_output_dir / "stage5_patterns"
    stage5_dir.mkdir(parents=True, exist_ok=True)
    stage_5_results = run_stage_5_pattern_mining(
        feature_dataframe=stage_2_results["feature_dataframe"],
        feature_catalog=stage_2_results["feature_catalog"],
        output_dir=str(stage5_dir)
    )
    
    # --- STAGE 6: Segmentation ---
    stage6_dir = main_output_dir / "stage6_segments"
    stage6_dir.mkdir(parents=True, exist_ok=True)
    stage_6_results = run_stage_6_segmentation(
        feature_dataframe=stage_2_results["feature_dataframe"],
        feature_catalog=stage_2_results["feature_catalog"],
        output_dir=str(stage6_dir)
    )

    # --- STAGE 7: Insight Synthesis ---
    stage7_dir = main_output_dir / "stage7_insights"
    stage7_dir.mkdir(parents=True, exist_ok=True)
    all_pipeline_outputs = {
        **stage_2_results,
        **stage_3_results,
        **stage_4_results,
        **stage_5_results,
        **stage_6_results
    }
    
    final_results = run_stage_7_insight_synthesis(
        pipeline_outputs=all_pipeline_outputs,
        xlsform_path=xlsform_path_str,
        output_dir=str(stage7_dir)
    )

    print("\n🎉🎉🎉 PIPELINE EXECUTION COMPLETE! 🎉🎉🎉")
    return final_results

if __name__ == "__main__":
    # Define paths relative to the script's location
    SCRIPT_DIR = Path(__file__).parent
    # RAW_CSV = SCRIPT_DIR / "data" / "export_bc0da96b-2066-4b20-99ea-6c8cacba96c2.csv"
    # XLSFORM = SCRIPT_DIR / "data" / "export_5d76693b-4a66-4f7d-8480-539b8ef265fd.xls"  # Updated extension
    RAW_CSV = SCRIPT_DIR / "data" / "export_ffb4daac-fdb4-4f97-a1ae-855e4c9755c0.csv"
    XLSFORM = SCRIPT_DIR / "data" / "MEAL_Survey_Grouped.xlsx"  # Updated extension
    OUTPUT_DIR = SCRIPT_DIR / "output" / "full_api_run"

    # Print paths for debugging
    print(f"Script directory: {SCRIPT_DIR}")
    print(f"Raw CSV path: {RAW_CSV}")
    print(f"XLS form path: {XLSFORM}")
    print(f"Output directory: {OUTPUT_DIR}")
    print(f"Raw CSV exists: {RAW_CSV.exists()}")
    print(f"XLS form exists: {XLSFORM.exists()}")

    final_insight_payload = run_full_pipeline(
        raw_csv_path=RAW_CSV,
        xlsform_path=XLSFORM,
        main_output_dir=OUTPUT_DIR
    )
    
    print("\nFinal Insight Payload:")
    print(json.dumps(final_insight_payload["insight_payload"], indent=2, ensure_ascii=False))