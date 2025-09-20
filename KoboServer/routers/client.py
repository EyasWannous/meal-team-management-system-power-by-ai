from fastapi import APIRouter, HTTPException, Body, Depends, Query
from pydantic import BaseModel
from typing import Any, Optional
import pandas as pd
from fastapi.responses import JSONResponse, FileResponse
import os
import tempfile
from sqlalchemy.orm import Session
from Kobo.kobo_toolbox_client import KoboToolboxClient
from models import Config
from helpers.db import get_db

client_router = APIRouter(tags=["Form Client"])

class GetSubmissionsRequest(BaseModel):
    form_uid: str
    use_labels: bool = True

class ExportRequest(BaseModel):
    form_uid: str
    use_labels: bool = True
    format: str = "csv"  # csv or excel

class PaginatedResponse(BaseModel):
    total_count: int
    start: Optional[int]
    limit: Optional[int]
    next: Optional[str]
    previous: Optional[str]
    results: Any

def get_kobo_config(db: Session = Depends(get_db)):
    config = db.query(Config).filter(Config.id == 1).first()
    if not config:
        raise HTTPException(status_code=400, detail="Kobo config not set. Call /config/set first.")
    return config

def get_client(config: Config = Depends(get_kobo_config)):
    return KoboToolboxClient(url=str(config.api_url), token=str(config.token), api_version=int(str(config.api_version)))

@client_router.get("/list")
def list_forms(client: KoboToolboxClient = Depends(get_client)):
    try:
        forms= client.get_all_forms()
        return [{'uid': form.uid, 'name': form.name, 'metadata': form.metadata} for form in forms]
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@client_router.get("/details")
def get_form_details(form_uid: str = Query(...), client: KoboToolboxClient = Depends(get_client)):
    try:
        details = client.get_form_details(form_uid)
        return details
    except ValueError as ve:
        raise HTTPException(status_code=400, detail=str(ve))
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@client_router.post("/submissions")
def get_submissions(request: GetSubmissionsRequest = Body(...), client: KoboToolboxClient = Depends(get_client)):
    try:
        df = client.get_submissions(request.form_uid, request.use_labels) 
        return df.to_dict(orient="records")
    except ValueError as ve:
        raise HTTPException(status_code=400, detail=str(ve))
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@client_router.post("/submissions/with-repeats")
def get_submissions_with_repeats(request: GetSubmissionsRequest = Body(...), client: KoboToolboxClient = Depends(get_client)):
    try:
        main_df, repeat_dict = client.get_submissions_with_repeats(request.form_uid, request.use_labels)
        response = {
            "main": main_df.to_dict(orient="records"),
            "repeats": {k: v.to_dict(orient="records") for k, v in repeat_dict.items()}
        }
        return response
    except ValueError as ve:
        raise HTTPException(status_code=400, detail=str(ve))
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@client_router.post("/submissions/joined")
def get_joined_submissions(request: GetSubmissionsRequest = Body(...), client: KoboToolboxClient = Depends(get_client)):
    try:
        df = client.get_joined_submissions(request.form_uid, request.use_labels)
        return df.to_dict(orient="records")
    except ValueError as ve:
        raise HTTPException(status_code=400, detail=str(ve))
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@client_router.post("/export")
def export_submissions(export_request: ExportRequest = Body(...), client: KoboToolboxClient = Depends(get_client)):
    tmp_path = None
    try:
        if export_request.format == "csv":
            csv_str = client.get_form_data_as_csv(export_request.form_uid, export_request.use_labels)
            return JSONResponse(content={"csv": csv_str})
        elif export_request.format == "excel":
            with tempfile.NamedTemporaryFile(delete=False, suffix=".xlsx", dir="data") as tmp:
                tmp_path = tmp.name
                client.export_form_data_to_excel(export_request.form_uid, tmp_path, export_request.use_labels)
            return FileResponse(tmp_path, media_type="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename="submissions.xlsx")
        else:
            raise HTTPException(status_code=400, detail="Invalid format. Use 'csv' or 'excel'.")
    except ValueError as ve:
        if tmp_path and os.path.exists(tmp_path):
            os.unlink(tmp_path)
        raise HTTPException(status_code=400, detail=str(ve))
    except Exception as e:
        if tmp_path and os.path.exists(tmp_path):
            os.unlink(tmp_path)
        raise HTTPException(status_code=500, detail=str(e))