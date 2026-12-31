from fastapi import APIRouter, Depends, HTTPException, Query
from sqlalchemy import select, func, delete
from sqlalchemy.orm import selectinload
from sqlalchemy.ext.asyncio import AsyncSession
from db.engine import get_session
from db.models import Session, ChatMessage
from models.session import SessionListResponse, SessionListItem, SessionDetail, SessionCreateResponse
from core.mallcoo_deps import get_mallcoo_user_id

router = APIRouter(prefix="/api/sessions", tags=["sessions"])


@router.post("", response_model=SessionCreateResponse)
async def create_session(
    session: AsyncSession = Depends(get_session),
    user_id: str = Depends(get_mallcoo_user_id),
):
    new_session = Session(user_id=user_id)
    session.add(new_session)
    await session.commit()
    await session.refresh(new_session)
    return SessionCreateResponse.model_validate(new_session)


@router.delete("/{session_id}", status_code=204)
async def delete_session(
    session_id: str,
    session: AsyncSession = Depends(get_session),
    user_id: str = Depends(get_mallcoo_user_id),
):
    result = await session.execute(
        select(Session).where(Session.id == session_id, Session.user_id == user_id)
    )
    if not result.scalar_one_or_none():
        raise HTTPException(status_code=404, detail="Session not found")
    await session.execute(delete(Session).where(Session.id == session_id))
    await session.commit()
    return None


@router.get("")
async def sessions(
    id: str | None = Query(None),
    page: int = Query(1, ge=1),
    page_size: int = Query(20, ge=1, le=100),
    session: AsyncSession = Depends(get_session),
    user_id: str = Depends(get_mallcoo_user_id),
):
    if id is not None:
        result = await session.execute(
         select(Session)
            .where(Session.id == id, Session.user_id == user_id)
            .options(selectinload(Session.messages))
        )
        item = result.scalar_one_or_none()
        if not item:
            raise HTTPException(status_code=404, detail="Session not found")
        return SessionDetail.model_validate(item)

    count = (
        await session.execute(
            select(func.count()).select_from(Session).where(Session.user_id == user_id)
        )
    ).scalar_one()
    result = await session.execute(
        select(Session)
        .where(Session.user_id == user_id)
        .order_by(Session.created_at.desc())
        .offset((page - 1) * page_size)
        .limit(page_size)
    )
    items = result.scalars().all()
    return SessionListResponse(
        items=[SessionListItem.model_validate(i) for i in items],
        total=count,
        page=page,
        page_size=page_size,
    )