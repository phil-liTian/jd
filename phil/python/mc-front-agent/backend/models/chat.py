'''
Author: phil
Date: 2026-08-06 13:42:22
'''
from pydantic import BaseModel


class ChatRequest(BaseModel):
    session_id: str
    message: str
