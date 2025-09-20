from fastapi import APIRouter, Depends, HTTPException, status
from fastapi.security import OAuth2PasswordRequestForm
from pydantic import BaseModel
from sqlalchemy.orm import Session
import uuid
from passlib.context import CryptContext
from models import Config, AdminUser, ApiKey
from helpers.db import get_db
from helpers.auth import create_access_token, verify_jwt_token
from typing import Optional
from dotenv import load_dotenv
import os

config_router = APIRouter(tags=["Config"])

pwd_context = CryptContext(schemes=["bcrypt"], deprecated="auto")

# Load environment variables for master key
load_dotenv()
MASTER_KEY = os.getenv("MASTER_KEY")

class SetConfigRequest(BaseModel):
    api_url: str
    token: str
    api_version: int = 2

class GenerateApiKeyRequest(BaseModel):
    master_key: Optional[str] = None  # Required for initial setup if no admin users exist

@config_router.post("/auth/login")
def login(form_data: OAuth2PasswordRequestForm = Depends(), db: Session = Depends(get_db)):
    admin = db.query(AdminUser).filter(AdminUser.username == form_data.username).first()
    if not admin or not pwd_context.verify(form_data.password, admin.hashed_password):  # type: ignore
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="Incorrect username or password",
            headers={"WWW-Authenticate": "Bearer"},
        )
    access_token = create_access_token(data={"sub": admin.username})
    return {"access_token": access_token, "token_type": "bearer"}

@config_router.post("/set", dependencies=[Depends(verify_jwt_token)])
def set_config(request: SetConfigRequest, db: Session = Depends(get_db)):
    try:
        config = db.query(Config).filter(Config.id == 1).first()
        if not config:
            config = Config(id=1, api_url=request.api_url, token=request.token, api_version=request.api_version)
            db.add(config)
        else:
            config.api_url = request.api_url  # type: ignore
            config.token = request.token  # type: ignore
            config.api_version = request.api_version  # type: ignore
        db.commit()
        db.refresh(config)
        return {"message": "Config updated successfully"}
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@config_router.get("/")
def get_config(db: Session = Depends(get_db)):
    config = db.query(Config).filter(Config.id == 1).first()
    if not config:
        raise HTTPException(status_code=400, detail="Config not set")
    return {"api_url": config.api_url, "api_version": config.api_version}

@config_router.post("/generate-api-key")
def generate_api_key(request: GenerateApiKeyRequest, db: Session = Depends(get_db), username: Optional[str] = Depends(verify_jwt_token)):
    # Check if admin users exist
    admin_exists = db.query(AdminUser).first() is not None

    # If admin users exist, require JWT authentication
    if admin_exists and username is None:
        raise HTTPException(
            status_code=status.HTTP_401_UNAUTHORIZED,
            detail="JWT token required",
            headers={"WWW-Authenticate": "Bearer"},
        )

    # If no admin users exist, require master_key for initial setup
    if not admin_exists:
        if not MASTER_KEY:
            raise HTTPException(status_code=status.HTTP_500_INTERNAL_SERVER_ERROR, detail="Master key not configured")
        if request.master_key != MASTER_KEY:
            raise HTTPException(status_code=status.HTTP_401_UNAUTHORIZED, detail="Invalid master key")

    # Generate and store new API key
    new_key = str(uuid.uuid4())
    db.add(ApiKey(key=new_key))
    db.commit()
    return {"api_key": new_key}