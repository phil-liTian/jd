---
name: env-governance-review
description: 用来 review Vue CLI 项目 env 变量治理结果的自查 skill。当用户要求 review / 复核 / 检查 env 治理是否到位、是否漏删变量、是否误派生斜杠 >3 的长路径、是否漏改源码使用点、是否漏替换硬编码域名时，必须使用此 skill。也适用于治理完成后交付前的最后一道检查、或上一轮治理被用户指出遗漏后的回溯复核。
---

# ENV 治理 Review 流程

> 适用对象：已按 `env-variable-governance` skill 治理过的 Vue CLI 项目
> 配套治理 skill：`../env-variable-governance/env-governance-procedure.md`（治理流程主体）
> 配套映射表：`../env-variable-governance/references/env_variable_mapping.md`（CM_DOMAIN 域名清单）
> Review 原则：lazy senior dev —— 不替治理重做，只做"对照清单逐项核对"，发现问题指回治理步骤补齐

---

## 一、何时启动 review

**触发场景：**
- 用户在治理完成后说"review 一下"、"复核"、"检查是否漏了"
- 用户指出上一轮治理某处遗漏（如"斜杠 >3 的变量应该保留 env"），要求全面回溯
- 治理分支合并到 `master_base_dev` 之前的最后一道检查
- 多个 Vue 项目批量治理后的抽样复核

**不启动的场景：**
- 项目尚未治理（先走治理流程，review 是治理后的检查）
- 用户要求重新治理 / 推翻原方案（这是治理 skill 的范畴，不是 review）

---

## 二、Review 流程

### 步骤 1：定位治理产物

读取治理产出：
- `.env.development` / `.env.production`（及治理的其他 env 文件）
- `src/utils/config.js`（如治理中新建 / 修改）
- `env-governance-report.md`（治理报告，含变量使用情况总表和决策摘要）

**对照源**：`../env-variable-governance/env-governance-procedure.md` 第四章「治理自查清单」。

### 步骤 2：变量去留复核（对应 4.1）

#### 2.1 0 引用变量残留检查

对 `.env.*` 中每个变量，重新统计引用：

```bash
grep -rn "process\.env\.VUE_APP_<VAR>" src/ \
  --include="*.js" --include="*.ts" --include="*.vue"
```

**通过标准**：env 中所有变量都有 ≥1 真实引用（注释中的引用不算，但需在报告中提示）。0 引用变量应已删除。

**异常处理**：
- 找到 0 引用变量 → 标记为 review 发现，提示治理 skill 步骤 4 补删
- 仅注释中引用 → 标记，提示治理决策（是否删除，需用户确认）

#### 2.2 动态读取的假未用变量检查

读取 `src/utils/config.js`（如存在），找 `process.env[\`VUE_APP_config_${key}\`]` 这类动态遍历：

```js
// 典型写法
for (const key in config) {
  config[key] = window.MallcooAPi?.[`VUE_APP_config_${key}`] || process.env[`VUE_APP_config_${key}`]
}
```

**通过标准**：config.js 中所有 key 对应的 `VUE_APP_config_<key>` 变量都存在于 `.env.*` 中，未被误删。

**异常处理**：config.js 的 key 与 env 变量名大小写不一致 → 标记，提示治理 skill 3.2 节修正。

### 步骤 3：同值合并与路径派生复核（对应 4.2）—— **本 review 的核心**

#### 3.1 同主域变量未合并 / 未派生检查（强制）

> **强制规则**：所有值引用相同 `${CM_DOMAIN_*}` 的变量，必须派生到 `config.js` 中处理，不得在 `.env` 中保留多个同主域变量。`.env` 中每个 `${CM_DOMAIN_*}` 主域只允许出现 1 个"主域直读"变量（如 `VUE_APP_LOCAL` / `VUE_APP_ROOT`，作为派生源），其余同主域变量一律从 `config.js` 派生。

对 `.env.production` 中每个值含 `${CM_DOMAIN_*}` 的变量，检查：
- 是否仍有多个变量值 = 同主域 + 短路径前缀（如 `${CM_DOMAIN_MP}/a/passport` / `${CM_DOMAIN_MP}/a/msg`），且**斜杠 ≤3** 但未派生到 config.js？
- 是否有多个变量值完全相同但未合并？
- ★ **新增强制项**：统计每个 `${CM_DOMAIN_*}` 主域在 `.env.production` 中出现的次数，若同一主域出现 ≥2 次（除派生源外仍有其他变量直读该主域），必须将多出的变量派生到 config.js

**通过标准**：
- 斜杠 ≤3 的同主域短路径变量已从 .env 删除，改由 config.js 派生
- 同值变量已合并到语义最通用的目标
- ★ **每个 `${CM_DOMAIN_*}` 主域在 `.env.production` 中只出现 1 次（派生源），其余同主域变量全部在 config.js 中派生**

**异常处理**：发现同主域多变量残留 → 标记为 review 发现，提示治理 skill 步骤 5 + 6.6 补齐派生。

**检查命令**：
```bash
# 统计每个 CM_DOMAIN_* 在 .env.production 中出现的次数（>1 即为疑点）
grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
```

#### 3.2 ★ 斜杠 >3 的长路径误派生检查（关键，易遗漏）

**这是 review 的重中之重**。对 `src/utils/config.js` 中每个派生变量（非 `process.env.*` 直读的），计算其值的「域名后斜杠数」：

```
派生值示例：${mpBase}/a/passport
域名后路径：/a/passport
斜杠数：2 → ≤3，派生正确 ✓

派生值示例：${mpBase}/a/pms/mallapp/list
域名后路径：/a/pms/mallapp/list
斜杠数：4 → >3，应保留 .env，误派生 ✗
```

**斜杠数计算方式：**
- 取派生值中 `${mpBase}` / `${mpUrl}` / `${local}` 等主域变量之后的部分
- 问号 `?` 后的查询参数不计入斜杠数（如 `?docType=2&docID=247` 不算）
- 数 `/` 的数量

**逐个变量核对清单：**

| config.js 派生 key | 派生值 | 域名后路径 | 斜杠数 | 判定 |
|---|---|---|:---:|---|
| login | `${mpBase}/a/passport` | `/a/passport` | 2 | ✓ 派生 |
| msgApi | `${mpBase}/a/msg` | `/a/msg` | 2 | ✓ 派生 |
| parkApi | `${mpBase}/a/park` | `/a/park` | 2 | ✓ 派生 |
| medalSrc | `${mpBase}/a/medal/list` | `/a/medal/list` | 3 | ✓ 派生 |
| game | `${mpBase}/a/pms/mallapp/list` | `/a/pms/mallapp/list` | **4** | ✗ **应保留 .env** |
| tagSrc | `${mpBase}/a/bi/biapi/api/mall/redirect/to/tag/list` | `/a/bi/biapi/api/mall/redirect/to/tag/list` | **7** | ✗ **应保留 .env** |
| plugin | `${mpBase}/a/plugin` | `/a/plugin` | 2 | ✓ 派生 |

**通过标准**：所有斜杠 >3 的变量保留在 .env（config.js 中用 `process.env.VUE_APP_*` 读取），未被派生。

**异常处理**：
- 发现斜杠 >3 的变量被派生 → 标记为 review 发现
- 修正方法：
  1. config.js 中该变量从 `${mpBase}/...` 派生改回 `process.env.VUE_APP_<VAR>` 读取
  2. `.env.production` 加回该变量（值 = `https://${CM_DOMAIN_MP}/<原路径>`）
  3. `.env.development` 加回该变量（值 = `https://mp-base.mallcoo.net/<原路径>`）
  4. env-governance-report.md 中派生清单和保留清单同步更新

#### 3.3 dev 代理路径误替换检查

对 `.env.development` 中值非完整 URL 的变量（如 `/biapi` / `/parkapi` / `/api_bim`），检查是否被误替换为 `${CM_DOMAIN_*}` 字面值。

**通过标准**：devServer 代理路径（以 `/` 开头、非 `http` 开头）保留原样，未按 CM_DOMAIN 替换。

**异常处理**：发现被替换 → 标记，提示治理 skill 6.6 节 dev 代理路径例外。

#### 3.4 项目无 config.js 的派生方案检查

如项目原本无 `src/utils/config.js`，检查是否按治理 skill 5.4 节新建：
- config.js 是否存在
- 尾斜杠处理是否正确（`local` 保留尾斜杠给 `a/...` 直接拼场景；派生值去尾斜杠给 `/login` 拼 `/` 场景）
- dev 代理冲突是否在报告中提示（A/B 方案）

### 步骤 4：域名替换复核（对应 4.3）

#### 4.1 硬编码域名残留检查

```bash
grep -n "mallcoo\.cn\|mallcoo\.net" .env.production .env.development
```

**通过标准**：
- `.env.production` 中无 `*.mallcoo.cn` / `*.mallcoo.net` 字面值（dev 用 `*-base.mallcoo.net` 例外）
- 所有值已替换为 `${CM_DOMAIN_*}` 引用形式

**异常处理**：发现字面值 → 标记，提示治理 skill 步骤 6.2 替换。

#### 4.2 cookie 域名前导点检查

对 `VUE_APP_*_cookie` 类变量，检查值是否保留前导点：

```dotenv
# 正确
VUE_APP_config_cookie = .${CM_DOMAIN_MP}

# 错误（前导点丢失）
VUE_APP_config_cookie = ${CM_DOMAIN_MP}
```

**通过标准**：cookie 域名值以 `.${CM_DOMAIN_*}` 开头。

#### 4.3 三级子域名扁平化检查

对值含 `<subdomain>.${CM_DOMAIN_*}` 形式的变量，检查是否已扁平化为 `${CM_DOMAIN_*}/a/<subdomain>`：

```dotenv
# 正确
VUE_APP_login = https://${CM_DOMAIN_MP}/a/passport

# 错误（未扁平化）
VUE_APP_login = https://passport.${CM_DOMAIN_MP}
```

**通过标准**：所有三级子域名已扁平化为路径前缀形式。

**异常处理**：发现未扁平化 → 标记，提示治理 skill 6.5 节。报告中需提示「网关侧需配 `/a/<sub>` 路由」。

### 步骤 5：源码同步复核（对应 4.4）

#### 5.1 被合并 / 派生变量残留检查

```bash
# 被合并变量（应 0 匹配）
grep -rn "BI_config\.<被合并变量名>" src/
grep -rn "process\.env\.VUE_APP_<被合并变量名>" src/

# 被派生变量（应 0 匹配，除非该变量斜杠 >3 保留 env）
grep -rn "process\.env\.VUE_APP_<被派生变量名>" src/
```

**通过标准**：合并 / 派生后的旧变量名在源码中无残留（保留在 .env 的长路径变量除外）。

**异常处理**：发现残留 → 标记，提示治理 skill 步骤 7 同步修改使用点。

#### 5.2 config.js 引入检查

对所有应使用 `config.*` 的源码文件，检查是否已 `import config from "@/utils/config"`：

```bash
grep -rn "config\.<派生 key>" src/ --include="*.js" --include="*.vue" | head -50
```

对每个使用 `config.<key>` 的文件，确认文件顶部有 `import config from "@/utils/config"` 或等价引入。

**异常处理**：发现使用 `config.*` 但未 import → 标记，会编译报错。

### 步骤 6：交付物复核（对应 4.5）

#### 6.1 报告完整性检查

读取 `env-governance-report.md`，确认 6 个章节齐全：
1. 治理决策摘要表
2. 每个 env 文件的变量使用情况总表
3. 已删除变量清单
4. 源码改动清单
5. 变更前后对比
6. 注意事项与待人工确认事项

**异常处理**：章节缺失 → 标记，提示治理 skill 步骤 8 补齐。

#### 6.2 分批清单勾选检查

如项目来源自 `0/env_governance_batch.md`，检查对应项目的复选框是否从 `☐` 改为 `☑`。

#### 6.3 git 状态检查

```bash
git -C <project_dir> status --short
```

**通过标准**：未自行执行 commit / push / merge（会话规则禁止），改动文件留在工作区等用户手动提交。

**异常处理**：发现已 commit → 标记，违反会话规则。

---

## 三、Review 报告格式

Review 完成后，向用户输出结构化报告：

```markdown
# Env 治理 Review 报告

**项目**：<project_dir>
**Review 时间**：<YYYY-MM-DD>
**治理 skill 版本**：env-variable-governance/env-governance-procedure.md

## Review 发现汇总

| 严重度 | 数量 | 说明 |
|---|---:|---|
| 🔴 阻断（必须修） | N | 斜杠 >3 误派生 / 0 引用变量残留 / 源码使用点漏改 |
| 🟡 提示（建议修） | N | 报告章节缺失 / 注释中残留旧变量名 |
| 🟢 通过 | N | 已正确处理的项目 |

## 详细发现

### 🔴 阻断项

#### 1. 斜杠 >3 的变量被误派生

- **文件**：`src/utils/config.js:11`
- **问题**：`game: \`${mpBase}/a/pms/mallapp/list\`` 域名后 4 个斜杠，按 6.6 规则应保留 .env
- **修正**：
  1. config.js 改为 `game: process.env.VUE_APP_GAME`
  2. `.env.production` 加回 `VUE_APP_GAME = 'https://${CM_DOMAIN_MP}/a/pms/mallapp/list'`
  3. `.env.development` 加回 `VUE_APP_GAME = 'https://mp-base.mallcoo.net/a/pms/mallapp/list'`
  4. env-governance-report.md 派生清单移除 game，保留清单加入 game

#### 2. ...

### 🟡 提示项

...

### 🟢 通过项

- ✅ 0 引用变量已删除（5 个 IFRAME/video 变量）
- ✅ 同主域短路径变量已派生（login/msgApi/parkApi/medalSrc/plugin）
- ✅ 硬编码域名已替换为 ${CM_DOMAIN_*}
- ✅ cookie 前导点已保留
- ✅ 三级子域名已扁平化
- ✅ 源码使用点已同步修改
- ✅ env-governance-report.md 已生成
- ✅ 分批清单已勾选

## 待用户确认

- [ ] 是否按上述修正方法回退斜杠 >3 的派生变量？
- [ ] dev 代理冲突是否需要在 vue.config.js 中调整？
```

---

## 四、Review 与治理的协作关系

```
治理 skill（env-variable-governance）
    ↓ 产出
.env.* / config.js / report.md
    ↓ 调起
review skill（env-governance-review）  ← 本 skill
    ↓ 发现问题
回溯治理 skill 对应步骤补齐
    ↓ 通过
交付用户手动 commit + merge
```

**职责边界：**
- 治理 skill：做修改（删变量、改源码、替换域名、派生路径）
- review skill：只检查、只报告，不直接改文件（发现问题指回治理 skill 对应步骤）
- 例外：review 发现的明确小错（如斜杠 >3 误派生）可直接在 review 中修正，但需在报告中明确记录改动

---

## 五、常见 Review 盲区

### 5.1 斜杠 >3 误派生（最高频遗漏）

**现象**：治理时为了"多派生一个变量"而把斜杠 4-7 的长路径也派生了，违反 6.6 规则。

**原因**：治理时没逐个变量数斜杠，凭感觉判断。

**对策**：review 步骤 3.2 逐个变量核对斜杠数，**必须数到具体数字**，不能凭"看起来是短路径"判断。

### 5.2 注释中残留旧变量名

**现象**：源码 `// location.href = BI_config.dashboardUrl + ...` 这类注释行未同步改名。

**对策**：review 步骤 5.1 grep 时加上注释行检查（grep 不区分注释，注释中的残留也会被匹配到）。

### 5.3 dev 代理路径被误替换

**现象**：`.env.development` 中 `/biapi` 被替换成 `https://${CM_DOMAIN_MP}/api/bi/api`，dev 时浏览器直连主域名而非走代理，CORS 不通。

**对策**：review 步骤 3.3 专门检查 dev 代理路径，确认非完整 URL 的变量未被替换。

### 5.4 config.js 尾斜杠处理错误

**现象**：派生值未去尾斜杠，导致 `${mpBase}//a/passport`（双斜杠）；或 `local` 被去尾斜杠，导致 `${config.local}a/email` 拼成 `https://mp-base.mallcoo.neta/email`（缺斜杠）。

**对策**：review 步骤 3.4 检查 config.js 尾斜杠处理，对照治理 skill 5.4 节模板。

### 5.5 cookie 前导点丢失

**现象**：`.env.production` 中 `VUE_APP_cookie = ${CM_DOMAIN_MP}`（前导点丢失），cookie 被写到子域名，跨子域共享失效。

**对策**：review 步骤 4.2 专门检查 cookie 变量，确认前导点保留。

### 5.6 派生值尾斜杠与原 env 不一致

**现象**：原 env 中某个变量值有尾斜杠（如 `VUE_APP_msgapi='https://msg.mp.mallcoo.cn/'`），治理后 config.js 派生时写成 `\`${mpBase}/a/msg\``，漏掉了尾斜杠。虽然路径语义相近，但 axios 等 HTTP 客户端以 baseURL 为基准拼接请求路径时，尾斜杠有无会导致实际请求 URL 不同。

**对策**：review 步骤 3 中，对每个派生变量，必须用 `git show <base_branch>:.env.production` 拉出原始值逐一比对尾斜杠，不能仅凭报告记录判断。发现不一致时在 config.js 派生值中补齐（或去掉）尾斜杠，与原值完全一致。

### 5.7 同主域变量未派生到 config.js（强制）

**现象**：治理后 `.env.production` 中仍有多个变量值引用同一个 `${CM_DOMAIN_*}` 主域（如 `VUE_APP_LOCAL = https://${CM_DOMAIN_MP}/` 和 `VUE_APP_LOGIN = https://${CM_DOMAIN_MP}/a/passport` 并存），违反"同主域必须派生"规则。

**原因**：治理时只删了部分同主域变量，漏掉了 login/signoutUrl/passwordUrl 等短路径变量的派生，让它们继续以 env 变量形式存在。

**对策**：review 步骤 3.1 中新增的同主域出现次数统计，对每个 `${CM_DOMAIN_*}` 主域在 `.env.production` 中的出现次数必须 ≤1（派生源例外），>1 即为遗漏。所有同主域短路径变量必须派生到 `config.js` 中处理，`.env` 只保留派生源。

---

## 六、何时不启用

- 项目尚未治理：先走治理 skill，review 是治理后的检查
- 项目不是 Vue CLI（Vite / Next.js / 纯 Node）：env 加载机制不同，本 review 基于治理 skill 的规则，不适用
- 用户要求重新治理 / 推翻原方案：这是治理 skill 的范畴，不是 review
- 仅检查某个特定变量：可直接用 grep / Read，不必启动完整 review 流程
