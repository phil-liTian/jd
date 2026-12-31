"""
01_type_hints.py — Python 类型注解基础

覆盖场景：基本类型、容器类型、Optional/Union、TypeAlias、
泛型函数、TypedDict、Protocol（鸭子类型）、Literal、Final
"""

from typing import Final, Literal, Protocol, TypeAlias, TypedDict

# ── 1. 基本标注 ────────────────────────────────────────────────
name: str = "Alice"
age: int = 30
score: float = 9.5
active: bool = True


# ── 2. 容器类型（Python 3.9+ 原生小写） ───────────────────────
names: list[str] = ["Alice", "Bob"]
scores: dict[str, float] = {"Alice": 9.5, "Bob": 8.0}
coords: tuple[float, float] = (1.0, 2.0)
unique_ids: set[int] = {1, 2, 3}


# ── 3. Optional / Union ────────────────────────────────────────
# Python 3.10+ 可用 X | Y 替代 Union[X, Y]
def greet(username: str | None = None) -> str:
    if username is None:
        return "Hello, stranger!"
    return f"Hello, {username}!"


def parse_id(raw: str | int) -> int:
    return int(raw)


# ── 4. 函数签名 ────────────────────────────────────────────────
def add(a: int, b: int) -> int:
    return a + b


def no_return() -> None:
    print("side effect only")


# 可变参数
def concat(*parts: str, sep: str = " ") -> str:
    return sep.join(parts)


# ── 5. TypeAlias ───────────────────────────────────────────────
UserId: TypeAlias = int
UserMap: TypeAlias = dict[UserId, str]

users: UserMap = {1: "Alice", 2: "Bob"}


# ── 6. 泛型函数 ────────────────────────────────────────────────
from typing import TypeVar

T = TypeVar("T")


def first(items: list[T]) -> T | None:
    return items[0] if items else None


result: str | None = first(["a", "b", "c"])  # 推断为 str | None


# ── 7. TypedDict（结构化字典） ─────────────────────────────────
class UserInfo(TypedDict):
    id: int
    name: str
    email: str


def display_user(user: UserInfo) -> str:
    return f"[{user['id']}] {user['name']} <{user['email']}>"


alice: UserInfo = {"id": 1, "name": "Alice", "email": "alice@example.com"}


# ── 8. Protocol（鸭子类型接口） ────────────────────────────────
class Describable(Protocol):
    def describe(self) -> str: ...


class Product:
    def __init__(self, name: str, price: float):
        self.name = name
        self.price = price

    def describe(self) -> str:
        return f"{self.name}: ¥{self.price:.2f}"


def print_description(item: Describable) -> None:
    print(item.describe())


# ── 9. Literal & Final ─────────────────────────────────────────
Status = Literal["pending", "active", "banned"]

MAX_RETRIES: Final = 3


def set_status(user_id: int, status: Status) -> None:
    print(f"user {user_id} → {status}")


# ── 演示 ───────────────────────────────────────────────────────
if __name__ == "__main__":
    print(greet())
    print(greet("Alice"))
    print(concat("Hello", "World", sep=", "))
    print(display_user(alice))
    print_description(Product("Python Book", 59.9))
    set_status(1, "active")
    print(f"first(['a','b']): {first(['a', 'b'])}")
    print(f"first([]): {first([])}")
    name = input('请输入您的姓名')
    print(f"name: {name}")

