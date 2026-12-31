"""
04_decorators.py — 装饰器

覆盖场景：函数装饰器、带参数装饰器、类装饰器、
wraps 保留元数据、叠加装饰器、实际常用场景（计时/重试/缓存/权限）
"""

import functools
import time
from typing import Callable, TypeVar

F = TypeVar("F", bound=Callable)


# ── 1. 最简装饰器 ──────────────────────────────────────────────
def uppercase(func: Callable[..., str]) -> Callable[..., str]:
    @functools.wraps(func)
    def wrapper(*args, **kwargs) -> str:
        result = func(*args, **kwargs)
        return result.upper()
    return wrapper


@uppercase
def greet(name: str) -> str:
    """返回问候语"""
    return f"hello, {name}"


# ── 2. 计时装饰器 ──────────────────────────────────────────────
def timer(func: F) -> F:
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        t0 = time.perf_counter()
        result = func(*args, **kwargs)
        elapsed = time.perf_counter() - t0
        print(f"  [{func.__name__}] 耗时 {elapsed:.4f}s")
        return result
    return wrapper  # type: ignore[return-value]


@timer
def slow_sum(n: int) -> int:
    time.sleep(0.05)
    return sum(range(n))


# ── 3. 带参数的装饰器（装饰器工厂）───────────────────────────
def retry(times: int = 3, delay: float = 0.1):
    def decorator(func: F) -> F:
        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            last_exc: Exception | None = None
            for attempt in range(1, times + 1):
                try:
                    return func(*args, **kwargs)
                except Exception as e:
                    last_exc = e
                    print(f"  [{func.__name__}] 第 {attempt} 次失败: {e}")
                    if attempt < times:
                        time.sleep(delay)
            raise last_exc  # type: ignore[misc]
        return wrapper  # type: ignore[return-value]
    return decorator


_call_count = 0


@retry(times=3, delay=0)
def flaky_api() -> str:
    global _call_count
    _call_count += 1
    if _call_count < 3:
        raise ConnectionError("模拟网络抖动")
    return "成功"


# ── 4. 带参数装饰器：权限检查 ─────────────────────────────────
def require_role(*roles: str):
    def decorator(func: F) -> F:
        @functools.wraps(func)
        def wrapper(*args, current_role: str = "viewer", **kwargs):
            if current_role not in roles:
                raise PermissionError(f"需要角色 {roles}，当前: {current_role}")
            return func(*args, **kwargs)
        return wrapper  # type: ignore[return-value]
    return decorator


@require_role("admin", "editor")
def delete_post(post_id: int) -> str:
    return f"post {post_id} 已删除"


# ── 5. 简单 LRU 缓存（用 functools.lru_cache 演示原理）────────
@functools.lru_cache(maxsize=128)
def fibonacci(n: int) -> int:
    if n < 2:
        return n
    return fibonacci(n - 1) + fibonacci(n - 2)


# 手动实现 memoize 供对比
def memoize(func: F) -> F:
    cache: dict = {}

    @functools.wraps(func)
    def wrapper(*args):
        if args not in cache:
            cache[args] = func(*args)
        return cache[args]
    return wrapper  # type: ignore[return-value]


@memoize
def fib_manual(n: int) -> int:
    if n < 2:
        return n
    return fib_manual(n - 1) + fib_manual(n - 2)


# ── 6. 类装饰器 ────────────────────────────────────────────────
def singleton(cls):
    """让一个类只能有一个实例"""
    instances: dict = {}

    @functools.wraps(cls)
    def get_instance(*args, **kwargs):
        if cls not in instances:
            instances[cls] = cls(*args, **kwargs)
        return instances[cls]
    return get_instance


@singleton
class Config:
    def __init__(self, env: str = "dev"):
        self.env = env


# ── 7. 叠加装饰器（执行顺序从下到上）─────────────────────────
@timer
@retry(times=2, delay=0)
def combined_example() -> str:
    return "ok"


# ── 演示 ───────────────────────────────────────────────────────
if __name__ == "__main__":
    print("=== 1. uppercase ===")
    print(greet("alice"))
    print(f"  __name__: {greet.__name__}, __doc__: {greet.__doc__}")

    print("\n=== 2. timer ===")
    print(slow_sum(10000))

    print("\n=== 3. retry ===")
    print(flaky_api())

    print("\n=== 4. require_role ===")
    print(delete_post(42, current_role="admin"))
    try:
        delete_post(42, current_role="viewer")
    except PermissionError as e:
        print(f"权限拒绝: {e}")

    print("\n=== 5. lru_cache vs memoize ===")
    t0 = time.perf_counter()
    print(f"fib(35) = {fibonacci(35)}")
    print(f"  耗时: {time.perf_counter() - t0:.6f}s")
    print(f"fib_manual(35) = {fib_manual(35)}")
    print(f"  缓存信息: {fibonacci.cache_info()}")

    print("\n=== 6. singleton ===")
    c1 = Config("prod")
    c2 = Config("dev")
    print(f"同一实例: {c1 is c2}, env: {c1.env}")

    print("\n=== 7. 叠加装饰器 ===")
    combined_example()
