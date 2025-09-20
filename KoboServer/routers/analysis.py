from pathlib import Path
import shutil
import tempfile
from fastapi import APIRouter, Body, File, HTTPException, UploadFile
from fastapi.responses import FileResponse, JSONResponse
from pydantic import BaseModel, Field
from typing import Any, Dict, List, Optional, Union

from Analysis.full_run_pipeline import run_full_pipeline
from LLM.report_generation import generate_report  # <-- refactor your script into this file


analysis_router = APIRouter(tags=["Survey Analysis"])

@analysis_router.post("/run-pipeline/")
async def run_pipeline(
    raw_csv: UploadFile = File(...),
    xlsform: UploadFile = File(...),
    output_dir: str = "output/full_api_run"
) -> JSONResponse:
    """
    Run the 7-stage MEAL survey analysis pipeline.

    Args:
        raw_csv: Uploaded CSV file containing raw survey data (e.g., MEAL_Survey_Grouped_answers_XML.csv).
        xlsform: Uploaded XLSForm file (e.g., MEAL_Survey_Grouped.xls).
        output_dir: Directory to store pipeline outputs (default: output/full_api_run).

    Returns:
        JSON response with the pipeline results or error details.
    """
    
    print('---------------------------------------------------------------------')
    print('---------------------------------------------------------------------')
    print('---------------------------------------------------------------------')
    print('---------------------------------------------------------------------')
    
    try:
        # Create a temporary directory to store uploaded files
        with tempfile.TemporaryDirectory() as tmp_dir:
            # Save uploaded files to temporary paths
            raw_csv_path = Path(tmp_dir) / raw_csv.filename
            xlsform_path = Path(tmp_dir) / xlsform.filename

            with open(raw_csv_path, "wb") as f:
                shutil.copyfileobj(raw_csv.file, f)
            raw_csv.file.close()   # release lock

            with open(xlsform_path, "wb") as f:
                shutil.copyfileobj(xlsform.file, f)
            xlsform.file.close()   # release lock

            # Run the pipeline
            final_results = run_full_pipeline(
                raw_csv_path=str(raw_csv_path),
                xlsform_path=str(xlsform_path),
                main_output_dir=output_dir
            )

            # # Prepare response
            # response = {
            #     "status": "success",
            #     "message": "Pipeline executed successfully",
            #     "insight_payload": final_results.get("insight_payload", {}),
            #     # "output_files": {
            #     #     "stage1_clean": str(Path(output_dir) / "stage1_clean"),
            #     #     "stage2_features": str(Path(output_dir) / "stage2_features"),
            #     #     "stage3_stats": str(Path(output_dir) / "stage3_stats"),
            #     #     "stage4_assoc": str(Path(output_dir) / "stage4_assoc"),
            #     #     "stage5_patterns": str(Path(output_dir) / "stage5_patterns"),
            #     #     "stage6_segments": str(Path(output_dir) / "stage6_segments"),
            #     #     "stage7_insights": str(Path(output_dir) / "stage7_insights")
            #     # }
            # }
            
            # Run Gemini report generation
            report_text = generate_report(final_results["insight_payload"])

            response = {
                "status": "success",
                "message": "Pipeline executed and report generated successfully",
                "insight_payload": final_results.get("insight_payload", {}),
                "arabic_report_markdown": report_text
            }
                        
            # Ensure directory exists
            Path(output_dir).mkdir(parents=True, exist_ok=True)

            # Build the file path
            report_file_path = Path(output_dir) / "meal_report_TITAN_TIER.md"

            # Save the file
            with open(report_file_path, "w", encoding="utf-8") as f:
                f.write(report_text)

            return JSONResponse(content=response)

    except KeyError as e:
        # Handle specific errors like the previous KeyError
        raise HTTPException(
            status_code=400,
            detail=f"Data error: {str(e)}. Check if column names in CSV match the rules in XLSForm or rules.yaml."
        )
    except FileNotFoundError as e:
        raise HTTPException(
            status_code=400,
            detail=f"File error: {str(e)}. Ensure the uploaded files are valid and accessible."
        )
    except Exception as e:
        # Catch any other unexpected errors
        raise HTTPException(
            status_code=500,
            detail=f"Pipeline execution failed: {str(e)}"
        )
        
@analysis_router.post("/generate-report/")
async def generate_report_from_json(
    json_payload: Dict[str, Any] = Body(..., description="Insight payload JSON")
) -> JSONResponse:
    """
    Generate Titan Tier Arabic MEAL report directly from pre-computed insight JSON.
    """
    try:
        report_text = generate_report(json_payload)
        return JSONResponse(content={
            "status": "success",
            "report": report_text
        })
    except Exception as e:
        raise HTTPException(status_code=500, detail=f"Report generation failed: {str(e)}")
    
@analysis_router.get("/download-report/")
async def download_report(
    output_dir: str = "output/full_api_run"
):
    """
    Download the latest generated MEAL Arabic report as a Markdown file.
    """
    report_file_path = Path(output_dir) / "meal_report_TITAN_TIER.md"

    if not report_file_path.exists():
        raise HTTPException(
            status_code=404,
            detail=f"Report file not found in {output_dir}"
        )

    return FileResponse(
        path=report_file_path,
        media_type="text/markdown",
        filename=report_file_path.name
    )
    
@analysis_router.post("/generate-report-direct/")
async def generate_report_direct(
    json_payload: Dict[str, Any] = Body(..., description="Insight payload JSON")
):
    """
    Generate Titan Tier Arabic MEAL report from JSON and return it as a downloadable file.
    Does NOT save to disk permanently.
    """
    try:
        report_text = generate_report(json_payload)

        # Save into a temp file (auto-deleted later)
        with tempfile.NamedTemporaryFile("w", delete=False, suffix=".md", encoding="utf-8") as tmp:
            tmp.write(report_text)
            tmp_path = tmp.name

        return FileResponse(
            path=tmp_path,
            media_type="text/markdown",
            filename="meal_report_TITAN_TIER.md"
        )

    except Exception as e:
        raise HTTPException(status_code=500, detail=f"Direct report generation failed: {str(e)}")
    
@analysis_router.post("/run-pipeline-file/")
async def run_pipeline_file(
    raw_csv: UploadFile = File(...),
    xlsform: UploadFile = File(...),
):
    """
    Run the MEAL survey pipeline and return the Arabic report as a Markdown file.
    Does NOT save the report permanently.
    """
    try:
        with tempfile.TemporaryDirectory() as tmp_dir:
            # Save uploaded files temporarily
            raw_csv_path = Path(tmp_dir) / raw_csv.filename
            xlsform_path = Path(tmp_dir) / xlsform.filename
            with open(raw_csv_path, "wb") as f:
                shutil.copyfileobj(raw_csv.file, f)
            raw_csv.file.close()   # release lock

            with open(xlsform_path, "wb") as f:
                shutil.copyfileobj(xlsform.file, f)
            xlsform.file.close()   # release lock

            # Run pipeline
            final_results = run_full_pipeline(
                raw_csv_path=str(raw_csv_path),
                xlsform_path=str(xlsform_path),
                main_output_dir=tmp_dir  # temporary dir only
            )

            # Generate report
            report_text = generate_report(final_results["insight_payload"])

            # Write report to a temporary file for return
            with tempfile.NamedTemporaryFile("w", delete=False, suffix=".md", encoding="utf-8") as tmp_report:
                tmp_report.write(report_text)
                tmp_path = tmp_report.name

            # Return file response
            return FileResponse(
                path=tmp_path,
                media_type="text/markdown",
                filename="meal_report_TITAN_TIER.md"
            )

    except Exception as e:
        raise HTTPException(status_code=500, detail=f"Pipeline-to-file execution failed: {str(e)}")

