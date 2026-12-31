import os
from datetime import datetime, timedelta, timezone

import bcrypt
import jwt

# 未配置 JWT_SECRET 时的兜底默认值，仅用于本地开发，生产必须通过环境变量覆盖
_DEFAULT_SECRET = "dev-insecure-secret-please-override"


def hash_password(plain: str) -> str:
    """对明文密码做 bcrypt 哈希，返回可直接存库的字符串。"""
    return bcrypt.hashpw(plain.encode("utf-8"), bcrypt.gensalt()).decode("utf-8")


def verify_password(plain: str, hashed: str) -> bool:
    """校验明文密码与已存储的 bcrypt 哈希是否匹配，校验失败或哈希格式非法时返回 False。"""
    try:
        return bcrypt.checkpw(plain.encode("utf-8"), hashed.encode("utf-8"))
    except ValueError:
        return False


def _jwt_cfg() -> tuple[str, str, int]:
    """从环境变量读取 JWT 配置：密钥、算法、过期小时数。未配置时使用默认值。"""
    secret = os.getenv("JWT_SECRET") or _DEFAULT_SECRET
    algo = os.getenv("JWT_ALGORITHM") or "HS256"
    hours = int(os.getenv("JWT_EXPIRE_HOURS") or "24")
    return secret, algo, hours


def create_access_token(username: str, role: str) -> str:
    """生成 JWT access token，payload 包含用户名、角色、签发时间和过期时间。"""
    secret, algo, hours = _jwt_cfg()
    now = datetime.now(timezone.utc)
    payload = {
        "sub": username,
        "role": role,
        "iat": now,
        "exp": now + timedelta(hours=hours),
    }
    return jwt.encode(payload, secret, algorithm=algo)


def decode_token(token: str) -> dict:
    """解码并校验 JWT token，校验失败时抛出异常。"""
    secret, algo, _ = _jwt_cfg()
    return jwt.decode(token, secret, algorithms=[algo])
