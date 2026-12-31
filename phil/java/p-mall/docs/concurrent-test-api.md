# 并发请求池测试接口

基础地址：`http://localhost:8089`（前端经 Vite 代理 `http://localhost:5173/test/*`）

## 接口

### `GET /test/concurrent`

模拟一个耗时请求，用于测试前端并发请求池（Promise.all / p-limit / 自实现 pool 等）。服务端 `Thread.sleep(delay)` 后返回，**不消耗 CPU，只占用线程**。

### 请求参数（Query）

| 字段 | 类型 | 必填 | 默认 | 说明 |
|---|---|---|---|---|
| `id` | String | 是 | - | 请求标识，原样返回，前端用来对应请求 |
| `delay` | int | 否 | `1000` | 服务端 sleep 毫秒数，模拟处理耗时 |

### 响应

```json
{
  "code": 200,
  "message": "操作成功",
  "data": {
    "id": "req-1",
    "thread": "http-nio-8089-exec-3",
    "startMs": 1715000000000,
    "endMs": 1715000001000,
    "elapsedMs": 1000,
    "delay": 1000
  }
}
```

| 字段 | 说明 |
|---|---|
| `id` | 请求时传的 id，原样返回 |
| `thread` | 服务端处理线程名，可验证请求是否落在不同线程 |
| `startMs` | 处理开始时间戳 |
| `endMs` | 处理结束时间戳 |
| `elapsedMs` | 实际耗时（≈ delay） |
| `delay` | 请求时传的 delay |

---

## 测试目标

验证前端并发池是否生效。

### 判定方法

发起 N 个请求、并发数 C、单次 delay D：

| 场景 | 总耗时 |
|---|---|
| **纯串行**（C=1） | `N × D` |
| **完全并发**（C≥N） | `≈ D` |
| **受限并发**（C<N） | `≈ ⌈N/C⌉ × D` |

- 加速比 = `串行预估 / 实际总耗时`，理论最大 = C
- 如果总耗时 ≈ N × D，说明并发没生效（被串行了）
- 如果总耗时 ≈ ⌈N/C⌉ × D，说明并发生效

---

## 前端实现示例

### 1. 原生 Promise.all（无并发限制）

```js
const tasks = Array.from({ length: 10 }, (_, i) =>
  fetch(`/test/concurrent?id=req-${i}&delay=1000`).then((r) => r.json())
)
const t0 = performance.now()
await Promise.all(tasks)
console.log('总耗时:', performance.now() - t0)  // ≈ 1000ms（全并发）
```

**特点**：所有请求同时发出，无限制。10 个请求 ≈ 1 秒。

### 2. 自实现并发池

```js
async function runWithPool(tasks, concurrency, onTaskDone) {
  let cursor = 0
  const results = new Array(tasks.length)
  const runners = Array.from({ length: Math.min(concurrency, tasks.length) }, async () => {
    while (cursor < tasks.length) {
      const idx = cursor++
      try {
        results[idx] = { ok: true, data: await tasks[idx]() }
      } catch (err) {
        results[idx] = { ok: false, error: err.message }
      }
      onTaskDone?.(idx, results[idx])
    }
  })
  await Promise.all(runners)
  return results
}

const tasks = Array.from({ length: 10 }, (_, i) =>
  () => fetch(`/test/concurrent?id=req-${i}&delay=1000`).then((r) => r.json())
)
const t0 = performance.now()
await runWithPool(tasks, 3)  // 并发 3
console.log('总耗时:', performance.now() - t0)  // ≈ 4000ms（⌈10/3⌉×1000）
```

**特点**：限制同时活跃的请求数，避免压垮后端。

### 3. p-limit 库

```bash
npm install p-limit
```

```js
import pLimit from 'p-limit'

const limit = pLimit(3)  // 并发 3
const tasks = Array.from({ length: 10 }, (_, i) =>
  limit(() => fetch(`/test/concurrent?id=req-${i}&delay=1000`).then((r) => r.json()))
)
const t0 = performance.now()
await Promise.all(tasks)
console.log('总耗时:', performance.now() - t0)  // ≈ 4000ms
```

---

## 本仓库前端测试页

访问 `http://localhost:5173` → 切到「并发请求池测试」Tab。

### 功能

- **总请求数**：1-100
- **并发数**：1-20
- **单次 delay**：0-10000ms
- 实时显示**活跃请求数**（当前并发执行中）
- 测试完显示：
  - 总耗时
  - 成功 / 失败数
  - 加速比
  - 每个请求的耗时和服务端线程名
  - 串行预估 vs 并发预估对比

### 测试用例建议

| 用例 | 总数 | 并发 | delay | 预期总耗时 |
|---|---|---|---|---|
| 串行基线 | 10 | 1 | 1000 | ~10s |
| 并发 2 | 10 | 2 | 1000 | ~5s |
| 并发 5 | 10 | 5 | 1000 | ~2s |
| 全并发 | 10 | 10 | 1000 | ~1s |
| 全并发 | 10 | 20 | 1000 | ~1s（并发数超过请求数无意义） |

---

## 后端实现

`mall-admin/src/main/java/com/phil/mall/controller/TestController.java`:

```java
@GetMapping("/concurrent")
public CommonResult<Map<String, Object>> concurrent(
        @RequestParam("id") String id,
        @RequestParam(value = "delay", defaultValue = "1000") int delay) {
    long startMs = System.currentTimeMillis();
    String thread = Thread.currentThread().getName();
    try {
        if (delay > 0) Thread.sleep(delay);
    } catch (InterruptedException e) {
        Thread.currentThread().interrupt();
    }
    long endMs = System.currentTimeMillis();
    // ... 返回 id / thread / startMs / endMs / elapsedMs / delay
}
```

### 注意事项

- **线程池上限**：Spring Boot 默认 Tomcat `max-threads=200`，并发超过 200 会排队
- **不要在生产开此接口**：纯测试用，无鉴权，任何人都能调
- **delay 上限**：建议前端限制 10 秒以内，避免占用线程太久

---

## 通用响应格式

```json
{
  "code": 200,
  "message": "操作成功",
  "data": ...
}
```

| code | 含义 |
|---|---|
| 200 | 成功 |
| 404 | 参数验证失败 |
| 500 | 系统失败 |
