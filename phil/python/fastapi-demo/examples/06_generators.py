"""
06_generators.py — 生成器与迭代器

覆盖场景：生成器函数、yield from、生成器表达式、
send/throw/close、无限序列、管道模式、itertools 常用工具
"""

import itertools
from typing import Generator, Iterator


# ── 1. 基本生成器函数 ──────────────────────────────────────────
def count_up(start: int, stop: int) -> Generator[int, None, None]:
    n = start
    while n < stop:
        yield n
        n += 1


def fibonacci() -> Generator[int, None, None]:
    """无限斐波那契数列"""
    a, b = 0, 1
    while True:
        yield a
        a, b = b, a + b


# ── 2. yield from（委托子生成器）─────────────────────────────
def flatten(nested) -> Generator:
    for item in nested:
        if isinstance(item, (list, tuple)):
            yield from flatten(item)
        else:
            yield item


def chain_sources(*sources) -> Generator:
    for src in sources:
        yield from src


# ── 3. 生成器表达式 ────────────────────────────────────────────
def generator_expression_demo():
    # 列表推导式：立即计算，全部放内存
    squares_list = [x ** 2 for x in range(10)]

    # 生成器表达式：惰性计算，按需取值
    squares_gen = (x ** 2 for x in range(10))

    print(f"  list 类型: {type(squares_list)}, gen 类型: {type(squares_gen)}")
    print(f"  前5个平方: {list(itertools.islice(squares_gen, 5))}")

    # 链式生成器（零拷贝管道）
    total = sum(x ** 2 for x in range(1000) if x % 2 == 0)
    print(f"  0-999 偶数平方和: {total}")


# ── 4. 双向通信：send / throw / close ─────────────────────────
def accumulator() -> Generator[float, float, str]:
    """
    通过 send() 接收值并累加，send(None) 结束。
    返回值通过 StopIteration.value 取得。
    """
    total = 0.0
    count = 0
    while True:
        value = yield total
        if value is None:
            break
        total += value
        count += 1
    return f"共收到 {count} 个值，总和 {total}"


def run_accumulator():
    gen = accumulator()
    next(gen)  # 启动，推进到第一个 yield
    gen.send(10.0)
    gen.send(20.0)
    gen.send(30.0)
    try:
        gen.send(None)  # 触发 return
    except StopIteration as e:
        print(f"  {e.value}")


# ── 5. 读取大文件（惰性逐行）─────────────────────────────────
def read_lines(path: str) -> Generator[str, None, None]:
    with open(path) as f:
        for line in f:
            yield line.rstrip("\n")


def grep(pattern: str, lines: Iterator[str]) -> Generator[str, None, None]:
    for line in lines:
        if pattern in line:
            yield line


# ── 6. 管道模式（生成器链） ────────────────────────────────────
def numbers(n: int) -> Generator[int, None, None]:
    yield from range(n)


def only_even(source: Iterator[int]) -> Generator[int, None, None]:
    for x in source:
        if x % 2 == 0:
            yield x


def squared(source: Iterator[int]) -> Generator[int, None, None]:
    for x in source:
        yield x ** 2


def pipeline_demo():
    result = list(squared(only_even(numbers(10))))
    print(f"  管道结果 (0-9 偶数的平方): {result}")


# ── 7. itertools 常用工具 ──────────────────────────────────────
def itertools_demo():
    # islice：截取生成器的前 N 个
    fib_10 = list(itertools.islice(fibonacci(), 10))
    print(f"  fibonacci 前10项: {fib_10}")

    # chain：拼接多个可迭代对象
    chained = list(itertools.chain([1, 2], [3, 4], [5]))
    print(f"  chain: {chained}")

    # groupby：分组（需先排序）
    data = [("A", 1), ("A", 2), ("B", 3), ("B", 4), ("C", 5)]
    groups = {k: [v for _, v in g] for k, g in itertools.groupby(data, key=lambda x: x[0])}
    print(f"  groupby: {groups}")

    # pairwise（Python 3.10+）：相邻对
    pairs = list(itertools.pairwise([1, 2, 3, 4, 5]))
    print(f"  pairwise: {pairs}")

    # accumulate：累积
    running_total = list(itertools.accumulate([1, 2, 3, 4, 5]))
    print(f"  accumulate: {running_total}")

    # takewhile / dropwhile
    nums = [2, 4, 6, 7, 8, 10]
    took = list(itertools.takewhile(lambda x: x % 2 == 0, nums))
    dropped = list(itertools.dropwhile(lambda x: x % 2 == 0, nums))
    print(f"  takewhile(偶数): {took}")
    print(f"  dropwhile(偶数): {dropped}")


# ── 演示 ───────────────────────────────────────────────────────
if __name__ == "__main__":
    print("=== 1. 基本生成器 ===")
    print(f"  count_up(3,8): {list(count_up(3, 8))}")

    print("\n=== 2. yield from 展平 ===")
    nested = [1, [2, [3, 4]], [5, 6], 7]
    print(f"  flatten: {list(flatten(nested))}")

    chained = list(chain_sources([1, 2], [3, 4], [5, 6]))
    print(f"  chain_sources: {chained}")

    print("\n=== 3. 生成器表达式 ===")
    generator_expression_demo()

    print("\n=== 4. send/throw/close ===")
    run_accumulator()

    print("\n=== 5. 管道模式 ===")
    pipeline_demo()

    print("\n=== 6. itertools ===")
    itertools_demo()
