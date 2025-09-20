from asyncio.log import logger
from fastapi import FastAPI, Depends, HTTPException, Request
from fastapi.responses import JSONResponse
from fastapi.security import APIKeyHeader
from sqlalchemy.orm import Session
from contextlib import asynccontextmanager
import uvicorn
from helpers.db import get_db, seed_initial_data, engine
from routers.builder import builder_router
from routers.uploader import uploader_router
from routers.client import client_router
from routers.config import config_router
from routers.feadback import feadback_router
from routers.analysis import analysis_router
from models import ApiKey, Base
from FeedbackAnalysis.prediction import load_models
from FeedbackAnalysis.snorkel_model import load_urgency_model

@asynccontextmanager
async def lifespan(app: FastAPI):
    # Startup: Initialize database tables and seed initial data
    Base.metadata.create_all(bind=engine)
    seed_initial_data()
    load_models()
    load_urgency_model()
    yield
    # Shutdown: Optional cleanup (e.g., log shutdown)
    with open("log.txt", mode="a") as log:
        log.write("Application shutdown\n")

app = FastAPI(
    title="KoboToolbox Wrapper API",
    description="API wrapper for KoboToolbox interactions with admin login.",
    version="1.0.0",
    lifespan=lifespan
)

# Authentication Dependencies
api_key_header = APIKeyHeader(name="X-API-KEY", auto_error=False)

def check_api_key(api_key: str | None = Depends(api_key_header), db: Session = Depends(get_db)):
    if not api_key:
        raise HTTPException(status_code=401, detail="API Key missing")
    key_record = db.query(ApiKey).filter(ApiKey.key == api_key).first()
    if not key_record:
        raise HTTPException(status_code=401, detail="Invalid API Key")
    return api_key

# Include routers
app.include_router(feadback_router, prefix="/feedback", dependencies=[Depends(check_api_key)])
app.include_router(analysis_router, prefix="/analysis", dependencies=[Depends(check_api_key)])
app.include_router(builder_router, prefix="/forms", dependencies=[Depends(check_api_key)])
app.include_router(uploader_router, prefix="/forms", dependencies=[Depends(check_api_key)])
app.include_router(client_router, prefix="/forms", dependencies=[Depends(check_api_key)])
app.include_router(config_router, prefix="/config")  # Config router handles its own auth

@app.middleware("http")
async def log_requests(request: Request, call_next):
    try:
        logger.info(f"Incoming request: {request.method} {request.url}")
        response = await call_next(request)
        logger.info(f"Response status: {response.status_code}")
        return response
    except Exception as e:
        print(f"Unhandled error: {e}")
        with open("log.txt", mode="a") as log:
            log.write(f"{e}")
        return JSONResponse(
            status_code=500,
            content={"detail": "Internal Server Error"}
        )

@app.middleware("https")
async def log_s_requests(request: Request, call_next):
    try:
        logger.info(f"Incoming request: {request.method} {request.url}")
        response = await call_next(request)
        logger.info(f"Response status: {response.status_code}")
        return response
    except Exception as e:
        print(f"Unhandled error: {e}")
        with open("log.txt", mode="a") as log:
            log.write(f"{e}")
        return JSONResponse(
            status_code=500,
            content={"detail": "Internal Server Error"}
        )


# if __name__ == "__main__":
#     uvicorn.run(app, host="127.0.0.1", port=8000, reload=True)
