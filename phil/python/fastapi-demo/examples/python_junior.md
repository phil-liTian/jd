# Python 初级知识清单 — 写给高级前端工程师

> 你已经掌握 TypeScript、模块系统、异步编程、工程化工具链。这份文档不从零教你编程，而是帮你**快速建立 Python 的心智模型**，找到熟悉感，规避陷阱。

---

## 1. 变量与基础类型

**Python 是动态类型，但强类型（不隐式转换）**

```python
# JS: "1" + 1 === "11"（隐式转换）
# Python: "1" + 1 → TypeError，必须显式转换

name = "Alice"        # str
age = 25              # int（无 JS 的 number/BigInt 分裂问题）
price = 9.99          # float
is_admin = True       # bool（注意大写 T/F，JS 是小写）
nothing = None        # null/undefined 统一为 None

# 多重赋值
x, y, z = 1, 2, 3
a = b = 0
```

**与 JS 的关键差异：**
- 没有 `var/let/const`，直接赋值
- `None` 对应 JS 的 `null`（Python 没有 `undefined`）
- `True/False` 首字母大写

---

## 2. 字符串

```python
# f-string（类比 JS 模板字符串）
name = "Alice"
msg = f"Hello, {name}!"          # 对应 JS: `Hello, ${name}!`
expr = f"2 + 2 = {2 + 2}"       # 表达式也可以嵌入

# 多行字符串（类比 JS 模板字符串换行）
sql = """
    SELECT *
    FROM users
    WHERE id = 1
"""

# 常用方法（和 JS 类似，但方法名不同）
s = "  Hello, World!  "
s.strip()             # trim()
s.upper()             # toUpperCase()
s.lower()             # toLowerCase()
s.split(", ")         # split()
s.replace("World", "Python")  # replace()
", ".join(["a", "b", "c"])    # ["a","b","c"].join(", ")
"world" in s          # includes()
```

---

## 3. 集合类型

### List — 对应 JS Array

```python
nums = [1, 2, 3, 4, 5]

nums[0]          # 索引
nums[-1]         # 最后一个（JS 无此语法，需 nums[nums.length-1]）
nums[1:3]        # 切片 → [2, 3]，类比 slice(1, 3)
nums[::2]        # 步长切片 → [1, 3, 5]

nums.append(6)   # push()
nums.pop()       # pop()
nums.insert(0, 0)  # unshift 等价
len(nums)        # .length（注意是函数不是属性）
```

### Dict — 对应 JS Object / Map

```python
user = {"name": "Alice", "age": 25}

user["name"]           # 读取（key 不存在会报错，类比 Map.get）
user.get("email", "")  # 安全读取，带默认值
user["email"] = "a@b.com"  # 赋值
del user["age"]        # delete user.age

# 遍历
for key in user:               # for...in
for key, val in user.items():  # Object.entries()
for val in user.values():      # Object.values()

# 合并（Python 3.9+）
merged = {**user, "extra": 1}  # 对应 JS spread: {...user, extra: 1}
merged = user | {"extra": 1}   # 更 Pythonic 的写法
```

### Tuple — 不可变 List

```python
point = (10, 20)      # 创建后不能修改，类比 JS 的 const 数组（但更彻底）
x, y = point          # 解构赋值，和 JS 完全一致
```

### Set — 对应 JS Set

```python
tags = {"python", "backend", "api"}
tags.add("fastapi")
tags.discard("backend")    # 删除（不存在不报错）
"python" in tags           # has()

# 集合运算（JS Set 没有原生支持）
a | b   # 并集
a & b   # 交集
a - b   # 差集
```

---

## 4. 类型提示（Type Hints）— 类比 TypeScript

> Python 类型提示**不强制运行时检查**，类比 TypeScript 编译后类型信息消失。工具链（mypy/pyright）静态检查。

```python
# 基础标注
def greet(name: str) -> str:
    return f"Hello, {name}"

# 可选值（类比 TS: string | null）
from typing import Optional
def find_user(id: int) -> Optional[str]:
    ...

# Python 3.10+ 可以用 | 语法（类比 TS Union）
def find_user(id: int) -> str | None:
    ...

# 复合类型
from typing import list, dict   # Python 3.9+ 可以直接用内置小写
def process(items: list[int]) -> dict[str, int]:
    ...
```

---

## 5. 函数

```python
# 默认参数（类比 JS 默认参数，但有陷阱）
def connect(host: str, port: int = 5432) -> None:
    ...

# ⚠️ 陷阱：可变类型默认参数（JS 没有这个问题）
def bad(items=[]):        # 所有调用共享同一个 list！
    items.append(1)

def good(items=None):     # 正确写法
    if items is None:
        items = []

# *args — 类比 JS ...rest
def sum_all(*args: int) -> int:
    return sum(args)

# **kwargs — 类比 JS { ...options }
def create_user(name: str, **kwargs):
    print(kwargs)   # {'age': 25, 'email': '...'}

create_user("Alice", age=25, email="a@b.com")

# 仅关键字参数（强制调用方用命名参数）
def send(*, to: str, subject: str):   # * 之后必须用关键字传参
    ...

send(to="a@b.com", subject="Hi")      # ✅
send("a@b.com", "Hi")                  # ❌ TypeError
```

---

## 6. 控制流

```python
# if/elif/else（类比 if/else if/else）
if score >= 90:
    grade = "A"
elif score >= 60:
    grade = "B"
else:
    grade = "C"

# 三元表达式（和 JS 反向）
result = "yes" if condition else "no"   # JS: condition ? "yes" : "no"

# for 循环（Python for 是 for...of）
for item in items:      # 类比 JS: for (const item of items)
    print(item)

for i, item in enumerate(items):   # 同时拿 index
    print(i, item)

# range 生成数字序列
for i in range(5):         # 0,1,2,3,4
for i in range(1, 6):      # 1,2,3,4,5
for i in range(0, 10, 2):  # 0,2,4,6,8

# while（完全一致）
while condition:
    ...

# Python 没有 switch，用 match（3.10+，类比 TS switch）
match status:
    case 200:
        print("OK")
    case 404:
        print("Not Found")
    case _:            # default
        print("Unknown")
```

---

## 7. 列表推导式 — 类比 Array.map/filter

```python
# map()
squares = [x ** 2 for x in range(10)]
# JS: [0,1,...9].map(x => x ** 2)

# filter()
evens = [x for x in range(10) if x % 2 == 0]
# JS: [0,...9].filter(x => x % 2 === 0)

# map + filter
result = [x ** 2 for x in range(10) if x % 2 == 0]
# JS: [0,...9].filter(x => x % 2 === 0).map(x => x ** 2)

# dict 推导式
word_lengths = {word: len(word) for word in ["hello", "world"]}
# JS: Object.fromEntries(["hello","world"].map(w => [w, w.length]))
```

---

## 8. 错误处理

```python
# try/except（类比 try/catch）
try:
    result = int("abc")
except ValueError as e:
    print(f"转换失败: {e}")
except (TypeError, KeyError) as e:    # 捕获多种异常
    print(e)
else:
    print("成功，只有没抛异常时执行")   # JS 没有这个
finally:
    print("总是执行")

# 主动抛出异常
raise ValueError("invalid input")     # throw new Error()

# 自定义异常
class UserNotFoundError(Exception):
    def __init__(self, user_id: int):
        super().__init__(f"User {user_id} not found")
        self.user_id = user_id
```

---

## 9. 模块与导入 — 类比 ES Modules

```python
# 导入整个模块
import os
import json

# 按名导入（类比 import { ... } from）
from pathlib import Path
from typing import Optional, List

# 导入并重命名（类比 import ... as）
import numpy as np
from datetime import datetime as dt

# 相对导入（类比 import from './...'）
from .models import User          # 同级目录
from ..core import config         # 上级目录

# __init__.py 相当于 index.ts
```

**包管理对照：**

| 前端 | Python |
|------|--------|
| `package.json` | `pyproject.toml` |
| `node_modules/` | `.venv/` |
| `npm install` | `uv sync` |
| `npm install react` | `uv add fastapi` |
| `npx` | `uv run` |
| `package-lock.json` | `uv.lock` |

---

## 10. 基础 OOP

```python
class User:
    # 类属性（类比 TS static 属性）
    count: int = 0

    def __init__(self, name: str, age: int):   # 类比 constructor
        self.name = name      # 实例属性
        self.age = age
        User.count += 1

    def greet(self) -> str:   # 实例方法，第一个参数必须是 self
        return f"Hi, I'm {self.name}"

    @staticmethod
    def validate_age(age: int) -> bool:    # 类比 TS static method
        return 0 < age < 150

    @classmethod
    def from_dict(cls, data: dict) -> "User":   # 工厂方法
        return cls(data["name"], data["age"])

    def __repr__(self) -> str:    # 类比 toString()
        return f"User(name={self.name}, age={self.age})"


# 继承
class AdminUser(User):
    def __init__(self, name: str, age: int, role: str):
        super().__init__(name, age)   # 类比 super()
        self.role = role
```

---

## 11. 文件操作

```python
# 读文件（with 语句自动关闭，类比 JS 的 using/资源管理）
with open("data.txt", "r", encoding="utf-8") as f:
    content = f.read()         # 读全部
    lines = f.readlines()      # 读所有行

# 写文件
with open("output.txt", "w", encoding="utf-8") as f:
    f.write("Hello, Python!")

# 推荐用 pathlib（类比 Node.js path 模块，更好用）
from pathlib import Path

p = Path("data/users.json")
p.exists()           # fs.existsSync()
p.read_text()        # fs.readFileSync() 返回字符串
p.write_text("...")
p.parent             # path.dirname()
p.name               # path.basename()
p.suffix             # path.extname()
p.mkdir(parents=True, exist_ok=True)   # fs.mkdirSync({recursive: true})

# JSON
import json
data = json.loads('{"key": "value"}')   # JSON.parse()
text = json.dumps(data, indent=2)       # JSON.stringify(data, null, 2)
```

---

## 12. 虚拟环境（必须理解）

类比 `node_modules` 的隔离逻辑，但 Python 需要**显式激活**：

```bash
# 用 uv（本项目使用，类比 pnpm）
uv sync                # 安装依赖（pnpm install）
uv add fastapi         # 添加依赖（pnpm add）
uv run pytest          # 在虚拟环境中运行命令（pnpm exec / npx）
uv run python main.py  # 运行 Python 脚本

# 虚拟环境激活（可选，uv run 会自动处理）
source .venv/bin/activate   # Mac/Linux
.venv\Scripts\activate      # Windows
```

---

## 速查对照表

| JavaScript/TypeScript | Python | 说明 |
|---|---|---|
| `null` / `undefined` | `None` | Python 只有一个空值 |
| `true` / `false` | `True` / `False` | 首字母大写 |
| `===` | `==` | Python `==` 就是值比较 |
| `!==` | `!=` | |
| `&&` / `||` / `!` | `and` / `or` / `not` | 用英文单词 |
| `console.log()` | `print()` | |
| `typeof x` | `type(x)` | |
| `Array.isArray()` | `isinstance(x, list)` | |
| `x?.y` | `x.y if x else None` | 无原生可选链（Pydantic 有） |
| `x ?? y` | `x if x is not None else y` | |
| `{...a, ...b}` | `{**a, **b}` | Dict 合并 |
| `[...a, ...b]` | `[*a, *b]` | List 合并 |
| `Promise.all()` | `asyncio.gather()` | 并发等待 |
