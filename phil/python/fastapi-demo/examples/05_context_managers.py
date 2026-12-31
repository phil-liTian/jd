"""
05_context_managers.py — 上下文管理器

覆盖场景：__enter__/__exit__ 实现、contextlib.contextmanager、
异常处理、嵌套 with、异步上下文管理器、实际场景（计时/DB事务/临时目录）
"""

import asyncio
import contextlib
import tempfile
import time
from pathlib import Path
from typing import Generator


# ── 1. 类实现 __enter__ / __exit__ ───────────────────────────
class Timer:
    """测量代码块执行时间"""

    def __init__(self, label: str = ""):
        self.label = label
        self.elapsed = 0.0

    def __enter__(self) -> "Timer":
        self._t0 = time.perf_counter()
        return self

    def __exit__(self, exc_type, exc_val, exc_tb) -> bool:
        self.elapsed = time.perf_counter() - self._t0
        label = f"[{self.label}] " if self.label else ""
        print(f"  {label}耗时: {self.elapsed:.4f}s")
        return False  # 不吞异常


class ManagedResource:
    """演示异常处理：__exit__ 返回 True 可吞掉异常"""

    def __enter__(self) -> "ManagedResource":
        print("  资源已获取")
        return self

    def __exit__(self, exc_type, exc_val, exc_tb) -> bool:
        print(f"  资源已释放 (exc={exc_type})")
        if exc_type is ValueError:
            print("  ValueError 已被上下文管理器处理，不再抛出")
            return True  # 吞掉 ValueError
        return False


# ── 2. contextlib.contextmanager（生成器写法）────────────────
@contextlib.contextmanager
def db_transaction(name: str) -> Generator[dict, None, None]:
    conn = {"name": name, "status": "open"}
    print(f"  BEGIN {name}")
    try:
        yield conn
        print(f"  COMMIT {name}")
    except Exception as e:
        print(f"  ROLLBACK {name}: {e}")
        raise


@contextlib.contextmanager
def temp_directory() -> Generator[Path, None, None]:
    with tempfile.TemporaryDirectory() as tmpdir:
        path = Path(tmpdir)
        print(f"  临时目录: {path}")
        yield path
    print("  临时目录已清理")


# ── 3. contextlib 工具 ─────────────────────────────────────────
def suppress_demo():
    # suppress：静默指定异常
    with contextlib.suppress(FileNotFoundError):
        Path("/nonexistent/file.txt").read_text()
    print("  FileNotFoundError 被静默，程序继续")


def redirect_demo():
    import io
    buf = io.StringIO()
    with contextlib.redirect_stdout(buf):
        print("这行输出被重定向")
    captured = buf.getvalue()
    print(f"  捕获到: {captured.strip()!r}")


# ── 4. 嵌套 with（Python 3.10+ 括号语法）────────────────────
@contextlib.contextmanager
def open_file(path: Path, mode: str = "w"):
    f = open(path, mode)
    try:
        yield f
    finally:
        f.close()
        print(f"  文件 {path.name} 已关闭")


def nested_with_demo():
    with temp_directory() as tmpdir:
        file_a = tmpdir / "a.txt"
        file_b = tmpdir / "b.txt"
        # Python 3.10+ 括号内多个 with
        with (
            open_file(file_a) as fa,
            open_file(file_b) as fb,
        ):
            fa.write("hello\n")
            fb.write("world\n")
        print(f"  文件内容: {file_a.read_text().strip()!r}")


# ── 5. 异步上下文管理器 ────────────────────────────────────────
class AsyncConnection:
    async def __aenter__(self) -> "AsyncConnection":
        await asyncio.sleep(0.01)
        print("  异步连接已建立")
        return self

    async def __aexit__(self, *_) -> None:
        await asyncio.sleep(0.01)
        print("  异步连接已关闭")

    async def execute(self, sql: str) -> list:
        await asyncio.sleep(0.02)
        return [{"sql": sql, "rows": 0}]


@contextlib.asynccontextmanager
async def async_timer(label: str):
    t0 = time.perf_counter()
    try:
        yield
    finally:
        print(f"  [{label}] 异步耗时: {time.perf_counter() - t0:.4f}s")


async def async_demo():
    async with AsyncConnection() as conn:
        async with async_timer("query"):
            rows = await conn.execute("SELECT 1")
            print(f"  结果: {rows}")


# ── 演示 ───────────────────────────────────────────────────────
if __name__ == "__main__":
    print("=== 1. Timer 计时器 ===")
    with Timer("排序") as t:
        time.sleep(0.05)
    print(f"  elapsed 属性: {t.elapsed:.4f}s")

    print("\n=== 2. 异常处理（吞掉 ValueError）===")
    with ManagedResource() as r:
        print(f"  使用资源: {r}")
        raise ValueError("故意抛出")
    print("  ValueError 被吞掉，代码继续执行")

    print("\n=== 3. db_transaction ===")
    with db_transaction("tx1") as conn:
        print(f"  操作连接: {conn}")

    print("\n  --- 事务回滚演示 ---")
    try:
        with db_transaction("tx2"):
            raise RuntimeError("业务错误")
    except RuntimeError:
        pass

    print("\n=== 4. contextlib 工具 ===")
    suppress_demo()
    redirect_demo()

    print("\n=== 5. 嵌套 with ===")
    nested_with_demo()

    print("\n=== 6. 异步上下文管理器 ===")
    asyncio.run(async_demo())
