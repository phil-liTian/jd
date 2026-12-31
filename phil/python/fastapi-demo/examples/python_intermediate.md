# Python 中级知识清单 — 写给高级前端工程师

> 这份文档假设你已经掌握了初级内容，重点覆盖**让 Python 代码变得"地道"的特性**，以及和前端工程化对等的能力：装饰器、异步、测试、类型系统、并发模型。

---

## 1. 装饰器 — 类比高阶函数 / AOP 中间件

> 前端视角：装饰器就是 `@Middleware`、`@Injectable`，或者 `withAuth(Component)` HOC 模式。

```python
import functools
import time

# 最简单的装饰器
def timer(func):
    @functools.wraps(func)  # 保留原函数的 __name__ 等元信息（必须加）
    def wrapper(*args, **kwargs):
        start = time.time()
        result = func(*args, **kwargs)
        print(f"{func.__name__} 耗时: {time.time() - start:.3f}s")
        return result
    return wrapper

@timer
def slow_query():
    time.sleep(1)

# 等价于：slow_query = timer(slow_query)


# 带参数的装饰器（类比 @Component({selector: '...'})）
def retry(max_attempts: int = 3, delay: float = 1.0):
    def decorator(func):
        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            for attempt in range(max_attempts):
                try:
                    return func(*args, **kwargs)
                except Exception as e:
                    if attempt == max_attempts - 1:
                        raise
                    time.sleep(delay)
        return wrapper
    return decorator

@retry(max_attempts=5, delay=0.5)
def fetch_data(url: str):
    ...


# 类装饰器（类比 Angular DI 装饰器）
def singleton(cls):
    instances = {}
    @functools.wraps(cls)
    def get_instance(*args, **kwargs):
        if cls not in instances:
            instances[cls] = cls(*args, **kwargs)
        return instances[cls]
    return get_instance

@singleton
class DatabasePool:
    ...
```

**FastAPI 中的装饰器无处不在：**
```python
@app.get("/users/{id}")           # 路由装饰器
@app.middleware("http")           # 中间件装饰器
@lru_cache(maxsize=128)           # 缓存装饰器
@property                         # 属性访问器
```

---

## 2. 生成器 — 类比迭代器协议

> 前端视角：`function*` 生成器，或者 RxJS 的惰性流。

```python
# yield 暂停函数执行，返回一个值
def count_up(start: int, end: int):
    while start <= end:
        yield start    # 暂停，返回 start 值
        start += 1

for n in count_up(1, 5):
    print(n)   # 1, 2, 3, 4, 5

# 生成器表达式（类比 List 推导式，但惰性求值）
squares = (x ** 2 for x in range(1000000))   # 不立即计算！
# JS 等价: function* squares() { for(let x=0; x<1M; x++) yield x**2; }

# 实用场景：分批读大文件，避免内存爆炸
def read_chunks(file_path: str, chunk_size: int = 1000):
    with open(file_path) as f:
        while chunk := f.read(chunk_size):   # walrus operator :=
            yield chunk

# yield from — 委托给子生成器
def flatten(nested):
    for item in nested:
        if isinstance(item, list):
            yield from flatten(item)   # 类比 yield* 在 JS generator 中
        else:
            yield item
```

---

## 3. 上下文管理器 — `with` 语句

> 前端视角：React 的 `useEffect` cleanup，或者 Rust 的 RAII。

```python
# with 语句保证资源释放（类比 try/finally）
with open("file.txt") as f:
    data = f.read()
# 离开 with 块，f 自动关闭

# 自定义上下文管理器（方式一：类）
class Timer:
    def __enter__(self):
        self.start = time.time()
        return self

    def __exit__(self, exc_type, exc_val, exc_tb):
        self.elapsed = time.time() - self.start
        return False  # False = 不吞掉异常

with Timer() as t:
    slow_operation()
print(f"耗时: {t.elapsed:.3f}s")


# 自定义上下文管理器（方式二：contextlib，推荐）
from contextlib import contextmanager

@contextmanager
def db_transaction(session):
    try:
        yield session        # with 块在这里执行
        await session.commit()
    except Exception:
        await session.rollback()
        raise

async with db_transaction(session) as s:
    s.add(user)
```

---

## 4. 异步编程 — async/await 深度对比

> 和 JS 一样用 `async/await`，但**底层差异巨大**，必须搞清楚。

### 核心差异

| | JavaScript | Python asyncio |
|--|--|--|
| 事件循环 | 内置，自动运行 | 需要手动启动或用框架 |
| 多线程 | Worker Thread（隔离） | `threading`（共享内存，有 GIL） |
| CPU 密集 | Worker Thread | `multiprocessing`（绕过 GIL） |
| 异步 I/O | 天生异步 | asyncio（同一线程，协程） |

```python
import asyncio
import httpx

# 基础 async/await（和 JS 语法完全一致）
async def fetch_user(user_id: int) -> dict:
    async with httpx.AsyncClient() as client:
        response = await client.get(f"/users/{user_id}")
        return response.json()

# 并发执行（类比 Promise.all）
async def fetch_all():
    results = await asyncio.gather(
        fetch_user(1),
        fetch_user(2),
        fetch_user(3),
    )
    return results

# 带超时（类比 Promise.race with timeout）
async def fetch_with_timeout():
    async with asyncio.timeout(5.0):   # Python 3.11+
        return await fetch_user(1)

# 运行入口（类比 JS 模块顶层 await）
async def main():
    users = await fetch_all()
    print(users)

asyncio.run(main())   # FastAPI/uvicorn 自动处理这一层
```

### ⚠️ 常见陷阱

```python
# ❌ 在 async 函数里调用同步阻塞操作会卡死事件循环
async def bad():
    import requests
    data = requests.get(url)    # 阻塞整个事件循环！

# ✅ 用 asyncio 的线程池执行同步阻塞代码
async def good():
    loop = asyncio.get_event_loop()
    data = await loop.run_in_executor(None, blocking_function)

# ✅ 或者换用异步库
async def also_good():
    async with httpx.AsyncClient() as client:   # httpx，非 requests
        data = await client.get(url)
```

---

## 5. Pydantic v2 — 类比 Zod + TypeScript 接口

> 这是 FastAPI 的核心依赖，也是 Python 生态中用得最广的数据验证库。

```python
from pydantic import BaseModel, Field, field_validator, model_validator
from typing import Optional
from datetime import datetime

class UserCreate(BaseModel):
    name: str = Field(min_length=2, max_length=50)
    email: str = Field(pattern=r"^[^@]+@[^@]+\.[^@]+$")
    age: Optional[int] = Field(default=None, ge=0, le=150)

    # 字段级验证器（类比 Zod .refine()）
    @field_validator("name")
    @classmethod
    def name_must_not_contain_space(cls, v: str) -> str:
        if " " in v:
            raise ValueError("name 不能包含空格")
        return v.strip()

    # 模型级验证器（跨字段验证）
    @model_validator(mode="after")
    def check_age_with_role(self) -> "UserCreate":
        ...
        return self

# 使用：会自动验证，验证失败抛 ValidationError
user = UserCreate(name="Alice", email="alice@example.com", age=25)

# 序列化（类比 JSON.stringify）
user.model_dump()            # → dict
user.model_dump_json()       # → JSON 字符串

# 从外部数据构造（类比 Zod.parse()）
UserCreate.model_validate({"name": "Bob", "email": "bob@x.com"})


# 配置（类比 Zod .strip()/.passthrough()）
class StrictUser(BaseModel):
    model_config = {"extra": "forbid"}   # 禁止额外字段
    name: str
```

---

## 6. Dataclass — 轻量数据容器

> 没有验证逻辑的纯数据结构，类比 TS 的接口或简单的 class。

```python
from dataclasses import dataclass, field

@dataclass
class Point:
    x: float
    y: float
    label: str = ""    # 默认值

@dataclass
class Config:
    hosts: list[str] = field(default_factory=list)  # 可变默认值必须用 field()
    timeout: int = 30

    def __post_init__(self):     # 类比 constructor 末尾的自定义逻辑
        self.timeout = max(1, self.timeout)


# frozen=True → 不可变（类比 TS Readonly<T>）
@dataclass(frozen=True)
class ImmutablePoint:
    x: float
    y: float
```

**选择 Pydantic vs Dataclass：**
- 需要数据验证/序列化/API 接口 → **Pydantic**
- 内部数据结构，无需验证 → **dataclass**

---

## 7. 类型系统进阶 — 类比 TypeScript 高级类型

```python
from typing import TypeVar, Generic, Protocol, Literal, TypedDict, overload

# TypeVar（类比 TS 泛型 T）
T = TypeVar("T")

def first(items: list[T]) -> T | None:
    return items[0] if items else None

# Generic（类比 TS 泛型类）
class Stack(Generic[T]):
    def __init__(self) -> None:
        self._items: list[T] = []

    def push(self, item: T) -> None:
        self._items.append(item)

    def pop(self) -> T:
        return self._items.pop()

stack: Stack[int] = Stack()


# Protocol（类比 TS interface / duck typing）
class Drawable(Protocol):
    def draw(self) -> None: ...

def render(obj: Drawable) -> None:   # 不需要显式继承 Drawable
    obj.draw()


# Literal（类比 TS 字面量类型）
def set_direction(direction: Literal["left", "right", "up", "down"]) -> None:
    ...

# TypedDict（类比 TS interface，用于描述 dict 结构）
class UserDict(TypedDict):
    name: str
    age: int
    email: str | None

# overload（类比 TS 函数重载）
@overload
def process(value: int) -> str: ...
@overload
def process(value: str) -> int: ...
def process(value):
    if isinstance(value, int):
        return str(value)
    return int(value)
```

---

## 8. 并发模型 — 前端没有的概念

> JS 是单线程 + 事件循环，Python 有三套并发机制，必须选对。

```python
# 场景判断
# I/O 密集（网络请求、文件读写）→ asyncio（协程）
# CPU 密集（图像处理、机器学习）→ multiprocessing（多进程）
# 历史遗留同步库但需要并发 → threading（多线程，但有 GIL）


# asyncio - I/O 并发（最常用）
import asyncio

async def fetch(url: str):
    ...

async def main():
    tasks = [asyncio.create_task(fetch(url)) for url in urls]
    results = await asyncio.gather(*tasks)


# threading - 适合 I/O 密集的同步代码
import threading

def worker(n: int):
    ...

threads = [threading.Thread(target=worker, args=(i,)) for i in range(5)]
for t in threads:
    t.start()
for t in threads:
    t.join()


# multiprocessing - CPU 密集型（绕过 GIL）
from multiprocessing import Pool

def cpu_heavy(x: int) -> int:
    return x ** 2

with Pool(processes=4) as pool:
    results = pool.map(cpu_heavy, range(100))


# concurrent.futures - 统一接口（推荐）
from concurrent.futures import ThreadPoolExecutor, ProcessPoolExecutor

# I/O 密集
with ThreadPoolExecutor(max_workers=10) as executor:
    futures = [executor.submit(blocking_io, url) for url in urls]
    results = [f.result() for f in futures]

# CPU 密集
with ProcessPoolExecutor() as executor:
    results = list(executor.map(cpu_heavy, data))
```

---

## 9. 测试 — 类比 Jest/Vitest

```python
# pytest 基础（不需要 describe/it，函数即测试）
def test_add():
    assert 1 + 1 == 2             # 类比 expect(1+1).toBe(2)

def test_raises():
    with pytest.raises(ValueError, match="invalid"):
        raise ValueError("invalid input")

# Fixture（类比 beforeEach/beforeAll 的依赖注入）
import pytest

@pytest.fixture
def user():
    return {"name": "Alice", "age": 25}

@pytest.fixture(scope="session")  # scope: function/class/module/session
def db_connection():
    conn = create_connection()
    yield conn       # yield 前 = beforeAll，yield 后 = afterAll
    conn.close()

def test_user_name(user):         # 参数名自动匹配 fixture
    assert user["name"] == "Alice"


# 参数化测试（类比 test.each）
@pytest.mark.parametrize("input,expected", [
    ("hello", 5),
    ("world", 5),
    ("python", 6),
])
def test_length(input: str, expected: int):
    assert len(input) == expected


# Mock（类比 jest.mock/vi.mock）
from unittest.mock import patch, MagicMock

def test_with_mock():
    with patch("app.services.httpx.get") as mock_get:
        mock_get.return_value = MagicMock(json=lambda: {"id": 1})
        result = fetch_user(1)
        assert result["id"] == 1
        mock_get.assert_called_once()


# 异步测试
@pytest.mark.asyncio
async def test_async_function():
    result = await async_operation()
    assert result is not None
```

**运行命令：**
```bash
uv run pytest                    # 运行所有测试
uv run pytest tests/test_auth.py # 运行单个文件
uv run pytest -k "test_login"    # 按名称过滤
uv run pytest -v                 # verbose（类比 --reporter=verbose）
uv run pytest --cov=app          # 覆盖率报告
```

---

## 10. 函数式编程工具

```python
from functools import reduce, partial, lru_cache
from itertools import chain, groupby, islice

# lru_cache — 类比 React useMemo，但永久缓存
@lru_cache(maxsize=128)
def fibonacci(n: int) -> int:
    if n < 2:
        return n
    return fibonacci(n - 1) + fibonacci(n - 2)


# partial — 类比 bind()/柯里化
def multiply(x: int, y: int) -> int:
    return x * y

double = partial(multiply, 2)   # 固定第一个参数
double(5)   # → 10


# reduce（类比 Array.reduce）
from functools import reduce
total = reduce(lambda acc, x: acc + x, [1, 2, 3, 4, 5], 0)

# chain — 连接多个可迭代对象（类比 [...a, ...b] 但惰性）
from itertools import chain
all_items = chain(list1, list2, list3)

# groupby — 类比 lodash groupBy（要先排序！）
from itertools import groupby
from operator import itemgetter

data = [{"cat": "A", "val": 1}, {"cat": "B", "val": 2}, {"cat": "A", "val": 3}]
data.sort(key=itemgetter("cat"))   # 必须先排序
groups = {k: list(v) for k, v in groupby(data, key=itemgetter("cat"))}
```

---

## 11. 描述符与属性

> 前端视角：Vue3 的 `computed`，或者 ES6 `getter/setter`。

```python
class Temperature:
    def __init__(self, celsius: float = 0):
        self._celsius = celsius

    @property
    def celsius(self) -> float:           # getter
        return self._celsius

    @celsius.setter
    def celsius(self, value: float):      # setter，附带验证
        if value < -273.15:
            raise ValueError("温度不能低于绝对零度")
        self._celsius = value

    @property
    def fahrenheit(self) -> float:        # 只读 computed 属性
        return self._celsius * 9 / 5 + 32

t = Temperature(25)
t.celsius = 30       # 触发 setter
print(t.fahrenheit)  # 触发 getter
```

---

## 12. 包结构与模块设计

```python
# __init__.py 控制模块的公开接口（类比 index.ts 的 re-export）
# app/services/__init__.py
from .auth_service import AuthService
from .rag_service import RAGService
from .crawler_service import CrawlerService

__all__ = ["AuthService", "RAGService", "CrawlerService"]  # 明确公开接口


# 延迟导入（避免循环导入，类比 dynamic import()）
def get_heavy_module():
    import torch   # 只在需要时导入
    return torch


# 类型检查时才导入（避免运行时循环）
from __future__ import annotations
from typing import TYPE_CHECKING

if TYPE_CHECKING:
    from app.models import User   # 只在 mypy 检查时导入，运行时不执行
```

---

## 13. 常用标准库速查

```python
# pathlib — 文件路径（类比 Node path + fs）
from pathlib import Path
Path.cwd()                          # process.cwd()
Path("~").expanduser()              # os.path.expanduser
list(Path(".").glob("**/*.py"))     # glob

# datetime — 时间处理
from datetime import datetime, timedelta, timezone
now = datetime.now(timezone.utc)   # Date.now()（UTC）
delta = timedelta(days=7)
next_week = now + delta
now.isoformat()                     # toISOString()
datetime.fromisoformat("2024-01-01T00:00:00Z")

# collections
from collections import defaultdict, Counter, deque
counts = Counter(["a", "b", "a", "c", "a"])  # {"a": 3, "b": 1, "c": 1}
word_map = defaultdict(list)                  # 访问不存在的 key 自动创建默认值
queue = deque([1, 2, 3], maxlen=100)          # 双端队列，O(1) 两端操作

# dataclasses 已在第 6 节介绍

# re — 正则（类比 JS RegExp）
import re
pattern = re.compile(r"\d{4}-\d{2}-\d{2}")
match = pattern.search("date: 2024-01-15")
match.group()   # "2024-01-15"

re.findall(r"\d+", "a1b2c3")    # ["1", "2", "3"]
re.sub(r"\s+", " ", "a  b   c") # "a b c"

# os / sys — 环境变量、进程
import os
os.environ.get("DATABASE_URL", "default")   # process.env.DATABASE_URL ?? "default"
os.getpid()
```

---

## 总结：中级能力检验标准

能回答以下问题，说明你已具备中级水平：

1. `@functools.wraps` 为什么必须加？不加会怎样？
2. `async def` 函数里调用 `requests.get()` 会发生什么？怎么修复？
3. `@lru_cache` 和 `@property` 能一起用吗？为什么？
4. Pydantic `field_validator` 的 `@classmethod` 不能省略吗？
5. `yield` 和 `yield from` 的区别是什么？
6. `threading` 为什么不能加速 CPU 密集型任务？（GIL）
7. `defaultdict(list)` 和 `dict.setdefault(key, [])` 的区别？
8. 如何避免循环导入？
