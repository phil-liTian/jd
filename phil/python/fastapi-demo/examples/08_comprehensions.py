"""
08_comprehensions.py — 推导式与函数式工具

覆盖场景：列表/字典/集合/生成器推导式、嵌套推导式、
条件过滤、walrus 运算符、map/filter/zip/enumerate、functools
"""

import functools
import operator
from typing import Callable


# ── 1. 列表推导式 ──────────────────────────────────────────────
def list_comp_demo():
    squares = [x ** 2 for x in range(10)]
    evens = [x for x in range(20) if x % 2 == 0]
    upper_words = [w.upper() for w in ["hello", "world", "python"]]

    print(f"  squares: {squares}")
    print(f"  evens: {evens}")
    print(f"  upper: {upper_words}")


# ── 2. 字典推导式 ──────────────────────────────────────────────
def dict_comp_demo():
    words = ["apple", "banana", "cherry"]

    # 单词 → 长度
    word_len = {w: len(w) for w in words}

    # 反转字典
    original = {"a": 1, "b": 2, "c": 3}
    reversed_map = {v: k for k, v in original.items()}

    # 过滤：只保留长度 > 5 的
    long_words = {w: len(w) for w in words if len(w) > 5}

    print(f"  word_len: {word_len}")
    print(f"  reversed: {reversed_map}")
    print(f"  long_words: {long_words}")


# ── 3. 集合推导式 ──────────────────────────────────────────────
def set_comp_demo():
    data = [1, 2, 2, 3, 3, 3, 4]
    unique_squares = {x ** 2 for x in data}
    print(f"  unique_squares: {sorted(unique_squares)}")


# ── 4. 生成器表达式（惰性，省内存）───────────────────────────
def gen_expr_demo():
    # sum 直接消费生成器，全程无中间列表
    total = sum(x ** 2 for x in range(1_000_000) if x % 3 == 0)
    print(f"  0-999999 中3的倍数的平方和: {total}")

    # any / all 短路求值
    has_neg = any(x < 0 for x in [1, 2, -1, 3])
    all_pos = all(x > 0 for x in [1, 2, 3])
    print(f"  has_neg={has_neg}, all_pos={all_pos}")


# ── 5. 嵌套推导式 ──────────────────────────────────────────────
def nested_comp_demo():
    # 二维矩阵转置
    matrix = [[1, 2, 3], [4, 5, 6], [7, 8, 9]]
    transposed = [[row[i] for row in matrix] for i in range(3)]
    print(f"  原矩阵: {matrix}")
    print(f"  转置:   {transposed}")

    # 笛卡尔积
    suits = ["♠", "♥", "♦", "♣"]
    ranks = ["A", "K", "Q", "J"]
    face_cards = [f"{r}{s}" for s in suits for r in ranks]
    print(f"  花牌({len(face_cards)}张): {face_cards[:8]}...")


# ── 6. walrus 运算符（:=，Python 3.8+）───────────────────────
def walrus_demo():
    data = [1, 15, 3, 22, 8, 31, 5]

    # 避免重复计算：过滤并保留计算结果
    results = [y for x in data if (y := x ** 2) > 100]
    print(f"  平方 > 100 的值: {results}")

    # 在 while 循环中读取数据
    import io
    stream = io.StringIO("line1\nline2\nline3\n")
    lines = []
    while line := stream.readline():
        lines.append(line.strip())
    print(f"  readline walrus: {lines}")


# ── 7. map / filter / zip / enumerate ─────────────────────────
def builtin_funcs_demo():
    nums = [1, 2, 3, 4, 5]

    # map：惰性映射
    doubled = list(map(lambda x: x * 2, nums))

    # filter：惰性过滤
    evens = list(filter(lambda x: x % 2 == 0, nums))

    # zip：并行迭代（截断到最短）
    keys = ["a", "b", "c"]
    vals = [1, 2, 3, 4]  # 比 keys 多一个，被截断
    paired = dict(zip(keys, vals))

    # zip_longest（用 sentinel 填充）
    import itertools
    padded = list(itertools.zip_longest(keys, vals, fillvalue=0))

    # enumerate：带索引迭代
    indexed = [(i, v) for i, v in enumerate(["x", "y", "z"], start=1)]

    print(f"  doubled: {doubled}")
    print(f"  evens: {evens}")
    print(f"  zip → dict: {paired}")
    print(f"  zip_longest: {padded}")
    print(f"  enumerate(start=1): {indexed}")


# ── 8. functools 工具 ──────────────────────────────────────────
def functools_demo():
    # reduce：折叠序列
    product = functools.reduce(operator.mul, [1, 2, 3, 4, 5], 1)
    print(f"  reduce(mul, 1..5) = {product}")

    # partial：固定参数
    double = functools.partial(operator.mul, 2)
    print(f"  partial double: {list(map(double, [1, 2, 3, 4]))}")

    # sorted with key
    records = [{"name": "Charlie", "age": 30}, {"name": "Alice", "age": 25}, {"name": "Bob", "age": 28}]
    by_age = sorted(records, key=operator.itemgetter("age"))
    print(f"  按年龄排序: {[r['name'] for r in by_age]}")

    # operator.attrgetter 用于对象属性排序
    from dataclasses import dataclass

    @dataclass
    class Person:
        name: str
        age: int

    people = [Person("Charlie", 30), Person("Alice", 25), Person("Bob", 28)]
    by_name = sorted(people, key=operator.attrgetter("name"))
    print(f"  按名字排序: {[p.name for p in by_name]}")


# ── 演示 ───────────────────────────────────────────────────────
if __name__ == "__main__":
    print("=== 1. 列表推导式 ===")
    list_comp_demo()

    print("\n=== 2. 字典推导式 ===")
    dict_comp_demo()

    print("\n=== 3. 集合推导式 ===")
    set_comp_demo()

    print("\n=== 4. 生成器表达式 ===")
    gen_expr_demo()

    print("\n=== 5. 嵌套推导式 ===")
    nested_comp_demo()

    print("\n=== 6. walrus 运算符 ===")
    walrus_demo()

    print("\n=== 7. 内建函数 map/filter/zip/enumerate ===")
    builtin_funcs_demo()

    print("\n=== 8. functools ===")
    functools_demo()
