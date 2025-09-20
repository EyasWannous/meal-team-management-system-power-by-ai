from fastapi import APIRouter, HTTPException
from pydantic import BaseModel, Field
from typing import List, Optional
from fastapi.responses import JSONResponse, FileResponse
import os
import tempfile
from Kobo.kobo_form_builder import KoboFormBuilder

builder_router = APIRouter(tags=["Form Builder"])

class TextQuestion(BaseModel):
    name: str
    label: str
    required: bool = False

class SelectQuestion(BaseModel):
    name: str
    label: str
    options: List[str]
    required: bool = False
    appearance: Optional[str] = None

class MultiSelectQuestion(BaseModel):
    name: str
    label: str
    options: List[str]
    required: bool = False

class BuildFormRequest(BaseModel):
    title: str = "My Survey"
    text_questions: List[TextQuestion] = Field(default_factory=list)
    select_questions: List[SelectQuestion] = Field(default_factory=list)
    multiselect_questions: List[MultiSelectQuestion] = Field(default_factory=list)

@builder_router.post("/build/json")
def build_form_json(request: BuildFormRequest):
    try:
        builder = KoboFormBuilder(title=request.title)
        for q in request.text_questions:
            builder.add_text_question(q.name, q.label, q.required)
        for q in request.select_questions:
            builder.add_select_question(q.name, q.label, q.options, q.required, q.appearance)
        for q in request.multiselect_questions:
            builder.add_multiselect(q.name, q.label, q.options, q.required)
        form_json = builder.to_json()
        return JSONResponse(content={"form_json": form_json})
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))

@builder_router.post("/build/xlsform")
def build_form_xlsform(request: BuildFormRequest):
    tmp_path = None
    try:
        builder = KoboFormBuilder(title=request.title)
        for q in request.text_questions:
            builder.add_text_question(q.name, q.label, q.required)
        for q in request.select_questions:
            builder.add_select_question(q.name, q.label, q.options, q.required, q.appearance)
        for q in request.multiselect_questions:
            builder.add_multiselect(q.name, q.label, q.options, q.required)
        with tempfile.NamedTemporaryFile(delete=False, suffix=".xlsx", dir="data") as tmp:
            tmp_path = tmp.name
            builder.to_xlsform(tmp_path)
        return FileResponse(tmp_path, media_type="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename=f"{request.title.replace(' ', '_')}.xlsx")
    except Exception as e:
        if tmp_path and os.path.exists(tmp_path):
            os.unlink(tmp_path)
        raise HTTPException(status_code=500, detail=str(e))