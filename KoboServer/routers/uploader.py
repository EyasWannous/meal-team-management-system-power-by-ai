from fastapi import APIRouter, Depends, HTTPException
from pydantic import BaseModel
from sqlalchemy.orm import Session
from Kobo.kobo_form_uploader import KoboFormUploader
from models import Config
from helpers.db import get_db

uploader_router = APIRouter(tags=["Form Uploader"])

class UploadFormRequest(BaseModel):
    form_json: str
    name: str

class DeployFormRequest(BaseModel):
    asset_uid: str

def get_kobo_config(db: Session = Depends(get_db)):
    config = db.query(Config).filter(Config.id == 1).first()
    if not config:
        raise HTTPException(status_code=400, detail="Kobo config not set. Call /config/set first.")
    return config

def get_uploader(config: Config = Depends(get_kobo_config)):
    return KoboFormUploader(api_url=str(config.api_url), token=str(config.token))

@uploader_router.post("/upload")
def upload_form(request: UploadFormRequest, uploader: KoboFormUploader = Depends(get_uploader)):
    try:
        response = uploader.create_form(request.form_json, request.name)
        return response
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@uploader_router.post("/deploy")
def deploy_form(request: DeployFormRequest, uploader: KoboFormUploader = Depends(get_uploader)):
    try:
        response = uploader.deploy_form(request.asset_uid)
        return response
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))