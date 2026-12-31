"""
02_async_await.py — asyncio 并发编程

覆盖场景：协程基础、并发执行（gather/TaskGroup）、超时控制、
异步生成器、异步上下文管理器、asyncio.Queue 生产者消费者
"""

import asyncio
import time


# ── 1. 基本协程 ────────────────────────────────────────────────
async def fetch_data(url: str, delay: float = 1.0) -> dict:
    await asyncio.sleep(delay)  # 模拟 I/O
    return {"url": url, "status": 200}


# ── 2. 顺序 vs 并发 ────────────────────────────────────────────
async def sequential():
    t0 = time.perf_counter()
    r1 = await fetch_data("https://api.example.com/users", 0.3)
    r2 = await fetch_data("https://api.example.com/posts", 0.3)
    elapsed = time.perf_counter() - t0
    print(f"顺序耗时: {elapsed:.2f}s  结果: {[r1['url'], r2['url']]}")


async def concurrent():
    t0 = time.perf_counter()
    r1, r2 = await asyncio.gather(
        fetch_data("https://api.example.com/users", 0.3),
        fetch_data("https://api.example.com/posts", 0.3),
    )
    elapsed = time.perf_counter() - t0
    print(f"并发耗时: {elapsed:.2f}s  结果: {[r1['url'], r2['url']]}")


# ── 3. TaskGroup（Python 3.11+，结构化并发）─────────────────────
async def task_group_demo():
    async with asyncio.TaskGroup() as tg:
        t1 = tg.create_task(fetch_data("url-A", 0.2))
        t2 = tg.create_task(fetch_data("url-B", 0.1))
    # TaskGroup 退出时所有任务已完成
    print(f"TaskGroup 结果: {t1.result()['url']}, {t2.result()['url']}")


# ── 4. 超时控制 ────────────────────────────────────────────────
async def with_timeout():
    try:
        result = await asyncio.wait_for(fetch_data("slow-url", 2.0), timeout=0.5)
        print(f"超时演示: 拿到 {result}")
    except TimeoutError:
        print("超时演示: 请求超时，已取消")


# ── 5. 异步生成器 ──────────────────────────────────────────────
async def paginate(total: int, page_size: int = 3):
    for offset in range(0, total, page_size):
        await asyncio.sleep(0.05)  # 模拟翻页请求
        yield list(range(offset, min(offset + page_size, total)))


async def consume_pages():
    pages = []
    async for page in paginate(10, 3):
        pages.append(page)
    print(f"分页结果: {pages}")


# ── 6. 异步上下文管理器 ────────────────────────────────────────
class AsyncDB:
    async def __aenter__(self):
        await asyncio.sleep(0.01)  # 模拟连接
        print("  DB 连接已建立")
        return self

    async def __aexit__(self, exc_type, exc, tb):
        await asyncio.sleep(0.01)  # 模拟关闭
        print("  DB 连接已关闭")

    async def query(self, sql: str) -> list:
        await asyncio.sleep(0.02)
        return [{"id": 1, "sql": sql}]


async def db_demo():
    async with AsyncDB() as db:
        rows = await db.query("SELECT * FROM users")
        print(f"  查询结果: {rows}")


# ── 7. 生产者-消费者（asyncio.Queue）─────────────────────────────
async def producer(queue: asyncio.Queue, n: int):
    for i in range(n):
        await asyncio.sleep(0.05)
        await queue.put(f"task-{i}")
    await queue.put(None)  # 毒丸信号


async def consumer(queue: asyncio.Queue):
    results = []
    while True:
        item = await queue.get()
        if item is None:
            break
        results.append(item)
        queue.task_done()
    print(f"消费结果: {results}")


async def producer_consumer_demo():
    q: asyncio.Queue[str | None] = asyncio.Queue(maxsize=3)
    await asyncio.gather(producer(q, 5), consumer(q))


# ── 演示 ───────────────────────────────────────────────────────
async def main():
    print("=== 1. 顺序 vs 并发 ===")
    await sequential()
    await concurrent()

    print("\n=== 2. TaskGroup ===")
    await task_group_demo()

    print("\n=== 3. 超时控制 ===")
    await with_timeout()

    print("\n=== 4. 异步生成器分页 ===")
    await consume_pages()

    print("\n=== 5. 异步上下文管理器 ===")
    await db_demo()

    print("\n=== 6. 生产者-消费者 ===")
    await producer_consumer_demo()


if __name__ == "__main__":
    asyncio.run(main())
