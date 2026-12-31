"""
07_dataclasses.py — dataclasses 与 attrs 风格

覆盖场景：基本 dataclass、field() 控制、__post_init__、
frozen/slots、继承、ClassVar、asdict/astuple、与 Pydantic 对比
"""

import dataclasses
from dataclasses import asdict, astuple, dataclass, field
from datetime import datetime
from typing import ClassVar


# ── 1. 基本 dataclass ─────────────────────────────────────────
@dataclass
class Point:
    x: float
    y: float

    def distance_to_origin(self) -> float:
        return (self.x ** 2 + self.y ** 2) ** 0.5


# ── 2. 默认值与 field() ────────────────────────────────────────
@dataclass
class User:
    id: int
    name: str
    email: str
    tags: list[str] = field(default_factory=list)  # 可变默认值必须用 default_factory
    score: float = 0.0
    _internal: str = field(default="", repr=False)  # repr=False：不出现在 repr 里


# ── 3. __post_init__（初始化后处理）──────────────────────────
@dataclass
class Circle:
    radius: float
    area: float = field(init=False)  # 不参与构造，由 __post_init__ 计算

    def __post_init__(self):
        if self.radius <= 0:
            raise ValueError(f"radius 必须 > 0，收到 {self.radius}")
        self.area = 3.14159 * self.radius ** 2


# ── 4. frozen（不可变）与 hash ────────────────────────────────
@dataclass(frozen=True)
class Color:
    r: int
    g: int
    b: int

    def to_hex(self) -> str:
        return f"#{self.r:02x}{self.g:02x}{self.b:02x}"


# frozen=True 自动生成 __hash__，可用作字典键
RED = Color(255, 0, 0)
GREEN = Color(0, 255, 0)


# ── 5. slots=True（Python 3.10+，省内存、更快）─────────────
@dataclass(slots=True)
class Vector:
    x: float
    y: float
    z: float = 0.0

    def magnitude(self) -> float:
        return (self.x ** 2 + self.y ** 2 + self.z ** 2) ** 0.5

    def __add__(self, other: "Vector") -> "Vector":
        return Vector(self.x + other.x, self.y + other.y, self.z + other.z)


# ── 6. ClassVar（类变量，不参与实例化）───────────────────────
@dataclass
class Config:
    VERSION: ClassVar[str] = "1.0.0"  # 类变量，不出现在 __init__

    host: str = "localhost"
    port: int = 8080

    @property
    def url(self) -> str:
        return f"http://{self.host}:{self.port}"


# ── 7. 继承 ────────────────────────────────────────────────────
@dataclass
class Animal:
    name: str
    species: str = ""


@dataclass
class Dog(Animal):
    breed: str = "Unknown"
    is_trained: bool = False

    def __post_init__(self):
        self.species = "Canis familiaris"  # 覆盖父类字段


# ── 8. asdict / astuple ───────────────────────────────────────
@dataclass
class Address:
    street: str
    city: str
    country: str = "CN"


@dataclass
class PersonCard:
    name: str
    age: int
    address: Address  # 嵌套 dataclass，asdict 会递归转换


# ── 9. KW_ONLY（Python 3.10+）────────────────────────────────
@dataclass
class ApiRequest:
    endpoint: str
    _: dataclasses.KW_ONLY  # 之后的字段全部 keyword-only
    method: str = "GET"
    timeout: float = 30.0


# ── 演示 ───────────────────────────────────────────────────────
if __name__ == "__main__":
    print("=== 1. 基本 dataclass ===")
    p = Point(3.0, 4.0)
    print(f"  {p}  距离原点: {p.distance_to_origin()}")

    print("\n=== 2. field() ===")
    u = User(id=1, name="Alice", email="alice@example.com", tags=["admin"])
    print(f"  {u}")
    u2 = User(id=2, name="Bob", email="bob@example.com")
    u2.tags.append("viewer")  # 不会影响 u 的 tags
    print(f"  u.tags={u.tags}, u2.tags={u2.tags}")

    print("\n=== 3. __post_init__ ===")
    c = Circle(radius=5.0)
    print(f"  {c}")
    try:
        Circle(radius=-1)
    except ValueError as e:
        print(f"  校验失败: {e}")

    print("\n=== 4. frozen + hash ===")
    color_map = {RED: "红色", GREEN: "绿色"}
    print(f"  {RED.to_hex()} → {color_map[RED]}")
    try:
        RED.r = 128  # type: ignore[misc]
    except dataclasses.FrozenInstanceError:
        print("  frozen 实例不可修改")

    print("\n=== 5. slots Vector ===")
    v1 = Vector(1.0, 2.0, 3.0)
    v2 = Vector(4.0, 5.0, 6.0)
    print(f"  v1+v2={v1 + v2}, |v1|={v1.magnitude():.4f}")

    print("\n=== 6. ClassVar ===")
    cfg = Config(host="0.0.0.0", port=8000)
    print(f"  url={cfg.url}, version={Config.VERSION}")
    print(f"  fields: {[f.name for f in dataclasses.fields(cfg)]}")  # 不含 VERSION

    print("\n=== 7. 继承 ===")
    dog = Dog(name="Buddy", breed="Labrador", is_trained=True)
    print(f"  {dog}")

    print("\n=== 8. asdict / astuple ===")
    card = PersonCard("Alice", 30, Address("中关村大街1号", "北京"))
    print(f"  asdict: {asdict(card)}")
    print(f"  astuple: {astuple(card)}")

    print("\n=== 9. KW_ONLY ===")
    req = ApiRequest("/users", method="POST", timeout=10.0)
    print(f"  {req}")
