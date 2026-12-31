"""
03_pydantic_models.py — Pydantic v2 数据校验

覆盖场景：基本模型、嵌套模型、字段约束、自定义验证器、
model_validator、序列化、ORM 模式、泛型模型
"""

from datetime import datetime
from enum import Enum
from typing import Annotated, Any, Generic, TypeVar

from pydantic import (
    BaseModel,
    EmailStr,
    Field,
    field_validator,
    model_validator,
)


# ── 1. 基本模型与字段约束 ──────────────────────────────────────
class UserCreate(BaseModel):
    email: EmailStr
    username: Annotated[str, Field(min_length=2, max_length=50)]
    password: Annotated[str, Field(min_length=8)]
    age: Annotated[int, Field(ge=0, le=150)] = 0


# ── 2. 嵌套模型 ────────────────────────────────────────────────
class Address(BaseModel):
    street: str
    city: str
    country: str = "CN"


class UserProfile(BaseModel):
    id: int
    name: str
    address: Address
    tags: list[str] = []
    metadata: dict[str, Any] = {}


# ── 3. field_validator（字段级校验）───────────────────────────
class Product(BaseModel):
    name: str
    price: float
    sku: str

    @field_validator("price")
    @classmethod
    def price_positive(cls, v: float) -> float:
        if v <= 0:
            raise ValueError("价格必须大于 0")
        return round(v, 2)

    @field_validator("sku")
    @classmethod
    def sku_format(cls, v: str) -> str:
        v = v.upper().strip()
        if len(v) < 3:
            raise ValueError("SKU 至少 3 位")
        return v


# ── 4. model_validator（跨字段联合校验）──────────────────────
class DateRange(BaseModel):
    start: datetime
    end: datetime

    @model_validator(mode="after")
    def check_order(self) -> "DateRange":
        if self.end <= self.start:
            raise ValueError("end 必须晚于 start")
        return self


# ── 5. 枚举字段 ────────────────────────────────────────────────
class Role(str, Enum):
    admin = "admin"
    editor = "editor"
    viewer = "viewer"


class TeamMember(BaseModel):
    user_id: int
    role: Role = Role.viewer


# ── 6. 序列化控制 ──────────────────────────────────────────────
class ArticleResponse(BaseModel):
    id: int
    title: str
    content: str
    created_at: datetime
    internal_notes: str = Field(exclude=True)  # 不输出到 JSON

    model_config = {"populate_by_name": True}


# ── 7. ORM 模式（from_attributes）────────────────────────────
class UserORM:
    """模拟 SQLAlchemy ORM 对象"""
    def __init__(self, id: int, email: str, username: str):
        self.id = id
        self.email = email
        self.username = username


class UserResponse(BaseModel):
    model_config = {"from_attributes": True}

    id: int
    email: str
    username: str


# ── 8. 泛型响应模型 ────────────────────────────────────────────
T = TypeVar("T")


class ApiResponse(BaseModel, Generic[T]):
    code: int = 0
    message: str = "success"
    data: T | None = None

    @classmethod
    def ok(cls, data: T) -> "ApiResponse[T]":
        return cls(data=data)

    @classmethod
    def fail(cls, code: int, msg: str) -> "ApiResponse[None]":
        return cls(code=code, message=msg)


# ── 演示 ───────────────────────────────────────────────────────
if __name__ == "__main__":
    print("=== 1. 基本创建与校验 ===")
    u = UserCreate(email="alice@example.com", username="alice", password="secret123")
    print(u.model_dump())

    print("\n=== 2. 嵌套模型 ===")
    profile = UserProfile(
        id=1,
        name="Alice",
        address={"street": "中关村大街1号", "city": "北京"},
        tags=["admin", "vip"],
    )
    print(profile.model_dump())

    print("\n=== 3. 字段验证 ===")
    p = Product(name="Python Book", price=59.999, sku=" pb-001 ")
    print(p.model_dump())
    try:
        Product(name="Bad", price=-10, sku="x")
    except Exception as e:
        print(f"校验失败: {e}")

    print("\n=== 4. 跨字段验证 ===")
    dr = DateRange(start="2024-01-01T00:00:00", end="2024-12-31T00:00:00")
    print(dr.model_dump())
    try:
        DateRange(start="2024-12-31T00:00:00", end="2024-01-01T00:00:00")
    except Exception as e:
        print(f"校验失败: {e}")

    print("\n=== 5. ORM 模式 ===")
    orm_obj = UserORM(id=1, email="alice@example.com", username="alice")
    resp = UserResponse.model_validate(orm_obj)
    print(resp.model_dump())

    print("\n=== 6. 泛型响应 ===")
    ok_resp: ApiResponse[UserResponse] = ApiResponse.ok(resp)
    print(ok_resp.model_dump())
    err_resp = ApiResponse.fail(404, "用户不存在")
    print(err_resp.model_dump())

    print("\n=== 7. JSON 序列化 ===")
    article = ArticleResponse(
        id=1,
        title="Hello",
        content="World",
        created_at=datetime.now(),
        internal_notes="不对外展示",
    )
    print(article.model_dump_json(indent=2))
