from datetime import datetime

from sqlalchemy import select
from sqlalchemy.ext.asyncio import AsyncSession

from db.models import User
from core.security import verify_password


async def authenticate(session: AsyncSession, username: str, password: str) -> User | None:
    """用户名 + 密码校验。成功返回 User 并更新 last_login_at，失败（用户不存在/停用/密码不符）返回 None。"""
    result = await session.execute(select(User).where(User.username == username))
    user = result.scalar_one_or_none()
    if not user or not user.is_active:
        return None
    if not verify_password(password, user.password_hash):
        return None
    user.last_login_at = datetime.utcnow()
    await session.commit()
    return user
