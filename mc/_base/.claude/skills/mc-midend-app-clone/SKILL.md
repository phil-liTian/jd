---
name: mc-midend-app-clone
description: 在 midendpub.mallcoo.cn 上把一个 customer（默认 demo / customerId=37）下的应用克隆到另一个 customer（默认 customerId=57，即「基准版」客户），保持业务配置一致但改写 customerId 和 remark。触发场景：用户说"把 demo 的应用同步到 57"、"57 缺哪些应用就补哪些"、"从 37 复制到 57"、"按 demo 保持一致创建到目标 customer"、"midendpub 应用克隆/同步/补齐"、"基准版缺哪些应用"。只要对话中提到 midendpub、customerId 切换、应用从 demo 复制到其它客户、基准版补齐，就启用此 skill。
---

# midendpub 应用克隆

把 `midendpub.mallcoo.cn` 上一个 customer 的应用配置复制到另一个 customer，业务字段原样保留，只改 `customerId` 和 `remark`。

## 默认参数

| 参数 | 默认值 | 说明 |
|------|--------|------|
| source customerId | 37（demo） | 模板来源 |
| target customerId | 57（基准版） | 克隆目标 |
| remark | `自动化脚本创建，跟demo保持一致` | 新记录备注 |
| projectCode 列表 | 缺失项全量 | 不指定时自动 diff 出 target 缺失的所有项目 |

调用时用户可覆盖任一参数（如换 customer、自定义 remark、只复制指定 projectCode）。

> **关于 57（基准版）**：customerId=57 是「基准版」客户，代表标准化交付给所有客户的产品基线。把 demo（37）的应用同步到 57，本质是让基准版覆盖 demo 上已验证可标准化的业务配置，确保 57 作为对外交付的基准版本保持完整。这也是为什么默认方向是 37 → 57。

## 鉴权

API 需 `pub_session` 登录态。**默认走 `web-access` skill 的 CDP eval**：在用户已登录的浏览器页面上下文里 fetch，自动携带 session，cookie 过期也无需手动更新。

只在用户明确要求"用 curl"、"手动跑"或环境无法使用浏览器时，回退到 curl + 手动复制 cookie 的方式（示例见文末）。

## 工作流

### 1. 确定要克隆的 projectCode 列表

三种来源，按用户指定方式选：

- **用户显式给定列表**：直接用。
- **自动 diff 缺失项（默认）**：以 source 为基准，列出 target 缺失的 projectCode。
  - 调 `/api/app?isDel=false&pageIndex=1&pageSize=1000&customerId={source}&vsVersion=Vue&keyword=.a.mp` 拿 source 全量
  - 同样调一次 target
  - 比对 `projectCode` 全等集合，差集即要克隆的列表
- **基于已有对比文档**：如果之前已生成 `customer{target}_vs_customer{source}_diff.md`，直接读其中的缺失列表。

### 2. 单条克隆（对每个 projectCode 执行）

**Step 2.1 — 拿应用 id**

```
GET /api/app?isDel=false&pageIndex=1&pageSize=10&customerId={source}&keyword={projectCode}
```

从 `d.data[0].id` 取应用 id。若返回多条，按 `projectCode` 全等匹配挑出唯一一条；找不到则报错跳过。

**Step 2.2 — 拿完整应用 payload**

```
GET /api/app/{id}?isRes=false
```

返回该应用的完整配置（k8sConfigItems、kubeSwitchItems、sourceAddress、urlPath、projectManager 等）。

**Step 2.3 — 修改 payload**

必改字段：

```js
payload.customerId = target;          // 37 → 57
payload.remark      = "自动化脚本创建，跟demo保持一致";
```

清审计字段（让后端新建记录而非尝试更新原记录，避免主键冲突）：

```js
payload.id          = 0;
payload.createTime  = "";
payload.creatorID   = 0;
payload.creator     = "";
payload.updateTime  = "";
payload.updatorID   = 0;
payload.updator     = "";
payload.status      = 1;
payload.isDel       = false;
```

业务字段（`projectName` / `projectCode` / `serviceName` / `sourceAddress` / `urlPath` / `k8sConfigItems` / `kubeSwitchItems` / `projectManager` / `businessLineID` / `projectGroupList` / `referenceLibList` 等）**原样保留**——这是"跟 demo 保持一致"的核心。

> **注意 id 字段**：用户示例中保留了原 `id: 5570`。若后端以 `id` 为主键且不区分 customerId，POST 会变成"更新源记录"，导致源 customer 的应用被改坏。**脚本默认清零 id**（`--keep-id` 可保留原 id）；第一次跑建议默认清零，看后端响应行为再决定。

**Step 2.4 — 保存应用**

```
POST /api/app
Content-Type: application/json
Body: 修改后的 payload
```

成功响应通常含新 id。失败时把响应体原样吐出供排查。

### 3. 克隆应用配置（appconfig，每个 projectCode 对应执行）

应用本体保存后，还要把它在 source customer 下的 `.env.production` 等配置文件同步到 target，否则基准版只有空壳、无环境变量。

**Step 3.1 — 拿 source 的 appconfig 列表**

```
GET /api/appconfig?isDel=false&pageIndex=1&pageSize=10&customerId={source}&keyword={projectCode}
```

返回该 projectCode 在 source 下所有配置文件（`.env.production` / `.env.test` 等）的列表，每条含 `id`、`fileName`、`productValue`、`version` 等。

> 一个 projectCode 通常对应多条配置文件（生产/测试/模拟环境各一份），都要逐条同步。

**Step 3.2 — 拿完整 appconfig payload**

```
GET /api/appconfig/{id}?isRes=false
```

返回该配置文件的完整内容。

**Step 3.3 — 修改 payload**

必改字段：

```js
payload.customerId = target;          // 37 → 57
payload.projectId  = newProjectId;     // 用 Step 2.4 创建出来的新应用 id,不是 source 的 5570
```

清主键让后端新建（与 app 同样套路）：

```js
payload.id          = 0;
payload.creatorID  = 0;
payload.updatorID   = 0;
payload.isDel      = false;
payload.status     = 1;
// createTime / updateTime 保留原样——后端校验非空字符串,清空会 400
```

业务字段（`fileName` / `productValue` / `projectName` / `version` / `productStatus` / `title` 等）**原样保留**。

> **projectId 必须更新**：appconfig 通过 `(customerId, projectId, fileName)` 定位配置文件，若 payload 里仍带 source 的 projectId（5570）但 customerId 改成了 57，后端可能因找不到匹配应用而报错或挂在错误应用下。**一定要用 Step 2.4 返回的新 id 替换 projectId**。

**Step 3.4 — 保存 appconfig**

```
POST /api/appconfig
Content-Type: application/json
Body: 修改后的 payload
```

### 4. 批量执行 + 汇总

对 projectCode 列表逐条执行 2.1–2.4 + 3.1–3.4，**串行**（避免短时间内密集请求触发风控）。每条记录结果：

| projectCode | source app id | 新 app id | appconfig 数 | 新 config ids | 状态 | 错误信息 |
|-------------|-----------|-------------|------|---------|

完成后输出 markdown 报告，含成功/失败计数与失败明细。

## 实现方式

**bundle 了 `scripts/clone.js`**——Node 脚本，通过 CDP proxy（`http://localhost:3456/eval`）在已登录页面里依次 fetch。主 Agent 调用脚本接收 markdown 汇总即可，不必手工拼 curl。

调用前：

1. 按 `web-access` skill 前置检查启动 CDP proxy：
   ```bash
   node "/Users/litian.phil/.claude/skills/web-access/scripts/check-deps.mjs"
   ```
2. 确保浏览器里有一个打开 `midendpub.mallcoo.cn` 的 tab（脚本会自动复用，没有就自己 `/new` 一个）。

调用：

```bash
# 默认 37 → 57,自动 diff 缺失项全量克隆
node "/Users/litian.phil/mc/_base/.claude/skills/mc-midend-app-clone/scripts/clone.js"

# 指定 projectCode 列表
node "/Users/litian.phil/mc/_base/.claude/skills/mc-midend-app-clone/scripts/clone.js" --codes "catcoupon.a.mp,gift.a.mp"

# 自定义参数
node "/Users/litian.phil/mc/_base/.claude/skills/mc-midend-app-clone/scripts/clone.js" --source 37 --target 57 --remark "自定义备注"

# 调试:保留原 id(默认清零)
node "/Users/litian.phil/mc/_base/.claude/skills/mc-midend-app-clone/scripts/clone.js" --keep-id

# 指定已打开的 tab id(避免脚本新开 tab)
node "/Users/litian.phil/mc/_base/.claude/skills/mc-midend-app-clone/scripts/clone.js" --target-tab A650607093A1AD2784812B05B23C3E70
```

脚本输出 markdown 汇总表（成功/失败计数 + 每条 projectCode 的 source id、新 id、状态、错误信息），主 Agent 直接转发给用户即可。进度信息走 stderr。

## 失败处理

- **`请登录`**：session 失效。提示用户在浏览器登录后继续，无需重启 proxy。
- **POST 返回 400/500**：先把响应体原样呈现给用户，常见原因：必填字段缺失、customerId 不存在、projectCode 在 target 已存在。逐条跳过、继续后续。
- **找不到 id**：source 中没有该 projectCode，跳过并在报告中标记。
- **rate limit / 风控**：增大请求间隔，必要时改用页面内 GUI 操作作为兜底。

## curl 兜底写法

用户要求手动 curl 或无浏览器环境时使用。需用户从浏览器 DevTools 复制最新 `pub_session` cookie。

```bash
# Step 2.1
curl -s --url "https://midendpub.mallcoo.cn/api/app?isDel=false&pageIndex=1&pageSize=10&customerId=37&keyword=catcoupon.a.mp" \
  -b "pub_session=<复制>" -H "midend: false" -H "x-requested-with: XMLHttpRequest"

# Step 2.2
curl -s --url "https://midendpub.mallcoo.cn/api/app/5570?isRes=false" \
  -b "pub_session=<复制>" -H "midend: false" -H "x-requested-with: XMLHttpRequest"

# Step 2.4
curl -s --url "https://midendpub.mallcoo.cn/api/app" \
  -X POST -H "content-type: application/json" \
  -b "pub_session=<复制>" -H "midend: false" -H "x-requested-with: XMLHttpRequest" \
  --data-raw '<修改后的 JSON>'
```

## 何时不启用

- 只是查询/对比应用列表，不涉及克隆创建 → 用普通 curl/CDP fetch 即可，不需要本 skill。
- 修改源 customer 已有应用（非跨 customer 复制）→ 直接 PUT/POST，不在本 skill 范围。
- 涉及后端配置项的语义变更（不只是 customerId/remark）→ 走人工评审，不要套模板。
