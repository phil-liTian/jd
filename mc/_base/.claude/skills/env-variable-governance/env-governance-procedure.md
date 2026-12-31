---
name: env-governance-procedure
description: Vue CLI 项目的 .env 文件治理流程：盘点变量使用情况、删除未用变量、合并同值变量、按 CM_DOMAIN 映射表替换硬编码域名。适用于所有使用 process.env.VUE_APP_* 与 window.MallcooAPi 动态注入配置的 Vue CLI 项目。
---

# ENV 治理流程

> 适用对象：Vue CLI 项目（`.env.development` / `.env.production`等）
> 配套映射表：`env_variable_mapping.md`（CM_DOMAIN 域名清单，按 customerId 区分环境）
> 治理原则：lazy senior dev —— 能删则删，能合则合，能引用不字面，能复用不新造

---

## 一、流程概览

```
1. 盘点 .env.*       → 2. 搜索引用  → 3. 用户确认  → 4. 删除未用  → 5. 合并同值 + 5.5 同主域强制派生  → 6. 替换域名 + 路径派生  → 7. 同步源码  → 8. 生成报告  → 9. 勾选分批清单  → 10. 提交代码并合并到 dev 分支  → 11. 自查清单（见四）
```

每一步都要走完。跳步会导致：删错变量 / 漏改使用点 / 域名替换不一致 / 斜杠 >3 的长路径误派生 / 同主域变量未派生到 config.js。
治理交付前必须走第四章「自查清单」，逐项核对。

---

## 二、详细步骤

### 步骤 1：盘点 .env.* 文件中所有变量

读取所有 `.env.*` 文件（`.env.development` / `.env.production`等），提取 `KEY=value` 形式的变量名，忽略注释行（`#` / `//`）和空行。

**注意：** 同时记录每个变量上方紧邻的注释行，删除时要一起删。

### 步骤 2：搜索每个变量在源码中的引用情况

#### 2.1 静态引用搜索

```bash
grep -r "process\.env\.VARIABLE_NAME" . \
  --include="*.js" --include="*.ts" --include="*.vue" \
  --exclude-dir=node_modules --exclude-dir=dist
```

#### 2.2 动态引用搜索（关键，易遗漏）

很多 Vue CLI 项目用「对象 key 遍历 + 模板字符串」的方式批量读取 `VUE_APP_config_*`：

```js
// src/utils/config.js 典型写法
let config = {
  localMode: '',
  baseApi: '',
  mpUrl: '',
  // ...
}
for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {}).?.length
    ? window.MallcooAPi[`VUE_APP_config_${key}`]
    : process.env[`VUE_APP_config_${key}`]
}
```

**对这种写法，必须：**
1. 读 `config.js` 中的 key 列表，拿到所有 `VUE_APP_config_<key>` 的「真实」变量名（注意大小写：key 是 `aiApi`，对应变量是 `VUE_APP_config_aiApi`，不是 `VUE_APP_config_aiapi`）。
2. 在源码中搜索 `BI_config.<key>` 或 `config.<key>` 的使用点（导出后的引用名可能不同，先 grep 导出名）。

#### 2.3 统计每个变量

- **引用次数**（总匹配行数）
- **涉及文件数**（去重后的文件数）
- **是否仅注释中出现**（注释中的引用不算真实引用，但删除时注释也要改）

### 步骤 3：向用户确认关键决策

治理前确认以下 2 类问题，不要自作主张（域名替换形式与治理范围已固定，无需咨询）：

#### 3.1 域名替换策略（内网/客户专属域名）

- 项目中如果有 `mp.intra.panasonic.cn` 这类**内网/客户专属域名**，不在 CM_DOMAIN 映射表中，如何处理？
  - 保留原值？
  - 强制替换为最近的 CM_DOMAIN 变量？
  - 跳过该 env 文件，仅治理其他文件？

#### 3.2 变量去留

- `VUE_APP_ENV` 这类在源码中 0 引用但可能是环境标识的变量，是否删除？
- `VUE_APP_BASE_SYSAPI` 这类仅注释出现、0 真实引用的，是否删除？

#### 3.3 已固定规则（无需咨询）

- **域名替换形式**：`.env.production` 一律用 `${CM_DOMAIN_*}` 变量引用形式（依赖 dotenv-expand / vite define 展开，CI/k8s 注入），不修改 vite/vue 配置文件；`.env.development` 用 `*-base.mallcoo.net` 字面值
- **治理范围**：固定为 `.env.development` + `.env.production`，`.env.test` / `.env.simulation` 等其他 env 文件不动

### 步骤 4：删除未使用变量

对每个引用次数为 0 的变量，在 `.env.*` 中删除：
- 变量行本身
- 紧邻其上方的注释行（`#` 或 `//` 开头）
- 紧邻其下方的空行（如果有）

**不要删除的特例：**
- `NODE_ENV`：Vue CLI 内置变量
- `VUE_APP_*_PROXY` 类变量：通常仅在 `vue.config.js` 的 devServer proxy 中使用，搜不到 `process.env` 引用属正常
- 用户明确要求保留的变量

### 步骤 5：合并同值变量

#### 5.1 识别同值变量

对每个 env 文件，找出值完全相同的变量组。例如：

```dotenv
VUE_APP_config_analysisUrl = http://mp-base.mallcoo.net
VUE_APP_config_dashboardUrl = http://mp-base.mallcoo.net
VUE_APP_config_mpUrl = http://mp-base.mallcoo.net
VUE_APP_config_bigmanage = http://mp-base.mallcoo.net
VUE_APP_config_mpmanage = http://mp-base.mallcoo.net
```

#### 5.2 选择合并目标

向用户确认合并到哪个变量名。推荐选语义最通用的（如 `mpUrl` 而非 `analysisUrl`）。

#### 5.3 执行合并

1. 在 `.env.*` 中删除被合并的变量行，保留合并目标行。
2. 在 `src/utils/config.js`（或等价配置文件）中删除被合并的 key。
3. 同步修改 `src/` 下所有使用点（见步骤 7）。

#### 5.4 项目无 config.js 时的合并方案

**场景：** 项目原本没有 `src/utils/config.js`（或等价配置文件），所有变量通过 `process.env.VUE_APP_*` 静态读取，没有动态 key 遍历机制。此时 5.3 中「在 config.js 删除被合并的 key」不适用——需要**新建** config.js 来做派生合并。

**识别条件：**
- `src/utils/` 下没有 `config.js`（或 `BI_config.js` 等等价文件）
- 源码中没有 `process.env[\`VUE_APP_config_${key}\`]` 这类动态读取
- 多个变量值是同主域 + 路径前缀（如 `https://${CM_DOMAIN_MP}/a/passport` / `https://${CM_DOMAIN_MP}/a/msg`）

**处理步骤：**

1. **识别主域变量**：通常是 `VUE_APP_local` / `VUE_APP_mpUrl` / `VUE_APP_baseUrl` 等，值为 `${CM_DOMAIN_*}` 主域（可能带尾斜杠）。

2. **识别可派生变量**：同主域 + 路径前缀，按 6.6 规则斜杠 ≤3 派生、>3 保留。

3. **新建 `src/utils/config.js`**：
   ```js
   const local = process.env.VUE_APP_local;
   const mpBase = local.endsWith('/') ? local.slice(0, -1) : local;

   const config = {
     local,
     login: `${mpBase}/a/passport`,
     msgApi: `${mpBase}/a/msg`,
     parkApi: `${mpBase}/a/park`,
     // ...其他派生变量
   };

   export default config;
   ```
   **尾斜杠处理（关键）：**
   - `config.local` 保留原值（含尾斜杠），给使用点 `${config.local}a/email/tpllist` 这类直接拼 `a/...` 的场景
   - `config.login` 等派生值去尾斜杠，给 `${config.login}/login` 这类拼 `/login` 的场景
   - 派生时先 `slice(0, -1)` 去尾斜杠，再拼接 `/a/<sub>`，避免出现 `//a/<sub>`

4. **修改源码使用点**：
   - 加 `import config from "@/utils/config"`（或相对路径 `"./config"`）
   - `process.env.VUE_APP_login` → `config.login`，`process.env.VUE_APP_msgapi` → `config.msgApi`，以此类推
   - 逐文件处理，用 `Edit` 精确替换，不要跨文件批量 sed

5. **删除 env 中派生变量**：`.env.development` / `.env.production` 中删除被派生的变量，保留：
   - 主域变量（`VUE_APP_local` 等，作为派生源头）
   - 代理路径变量（`VUE_APP_BASE_*API = '/xxx'`，dev 走 devServer 代理）
   - 独立域变量（`VUE_APP_upload` / `VUE_APP_pic` 等非主域 URL）
   - cookie 域变量（`VUE_APP_cookie`，非 URL 形式）

**dev 代理路径冲突（重要）：**

`.env.development` 中 `VUE_APP_BASE_PARKAPI='/parkapi'` 这类 devServer 代理路径保留在 env 不派生，但源码 `request_park.js` 的 `baseURL` 改用 `config.parkApi` 后，dev 时会走主域直连（`mp-base.mallcoo.net/a/park`）而非代理（`/parkapi`）。两种处理方式：
- **A. 改用 config 派生值**：dev/prod 统一走主域直连，放弃 dev 代理。需在报告中提示「如 dev 直连 base 环境有 CORS 问题，需调整 vue.config.js 代理或保留 request_*.js 读 env」
- **B. request_*.js 保留读 env**：仅 prod 走 config 派生，dev 仍读 `process.env.VUE_APP_BASE_PARKAPI`。需在 `config.js` 中加环境判断：`const parkApi = process.env.NODE_ENV === 'development' ? process.env.VUE_APP_BASE_PARKAPI : \`${mpBase}/a/park\``

推荐 A 方案（源码统一，env 职责单一），在报告中明确提示 dev 代理失效风险。

#### 5.5 同主域变量强制派生规则（强制）

> **强制规则**：所有值引用相同 `${CM_DOMAIN_*}` 的变量，必须派生到 `config.js` 中处理，不得在 `.env` 中保留多个同主域变量。`.env.production` 中每个 `${CM_DOMAIN_*}` 主域只允许出现 1 次（即派生源变量，如 `VUE_APP_LOCAL` / `VUE_APP_AUTHCONFIG` / `VUE_APP_M` 等主域直读变量），其余同主域变量一律从 `config.js` 派生。

**识别条件：**
- `.env.production` 中有 ≥2 个变量值引用了同一个 `${CM_DOMAIN_*}` 主域
- 例如 `VUE_APP_AUTHCONFIG = 'https://${CM_DOMAIN_MP}'` 和 `VUE_APP_LOGIN = 'https://${CM_DOMAIN_MP}/a/passport'` 并存

**处理步骤：**

1. 用检查命令定位所有同主域变量：
   ```bash
   # 统计每个 CM_DOMAIN_* 主域在 .env.production 中出现的次数（>1 即为需派生的疑点）
   grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   ```
   出现次数 >1 的主域即为需派生的目标。

2. **识别派生源**：选值最短、最通用的变量作为派生源（如 `VUE_APP_AUTHCONFIG = 'https://${CM_DOMAIN_MP}'`，纯主域无路径）。如该主域原本无派生源变量（所有变量都带路径前缀），需新增一个纯主域变量作为派生源（dev 用 `*-base.mallcoo.net` 字面值，prod 用 `${CM_DOMAIN_*}` 引用形式）。

3. **识别可派生变量**：同主域 + 路径前缀的变量，按 6.6 规则斜杠 ≤3 派生、>3 保留。派生到 `src/utils/config.js`：
   ```js
   const local = process.env.VUE_APP_AUTHCONFIG
   const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
   const mpHost = mpBase.replace(/^https?:\/\//, '')
   const config = {
     mpBase, mpHost, cookie_domain: mpHost,
     loginUrl: `${mpBase}/a/passport`,
     signoutUrl: `${mpBase}/a/passport/LoginOut`,
     passwordUrl: `${mpBase}/a/passport`,
     handleUrl: `${mpBase}/a/publicpage/service`,
     authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
     // ...其他同主域短路径变量
   }
   export default config
   ```

4. **修改源码使用点**（见步骤 7）：`process.env.VUE_APP_LOGIN` → `config.loginUrl`，逐文件处理。

5. **删除 env 中派生变量**：`.env.development` / `.env.production` 中删除被派生的变量，保留派生源。

**多主域场景：** 如项目同时使用 `${CM_DOMAIN_MP}` 和 `${CM_DOMAIN_M}`（如 fun.a.mp），每个主域都应有自己的派生源变量（如 `VUE_APP_AUTHCONFIG` 派生 MP 主域、`VUE_APP_M` 派生 M 主域），每个主域在 `.env.production` 中只允许出现 1 次。

**独立子域例外：** `coupon-mp.mallcoo.cn` / `transfer-mp.mallcoo.cn` / `user-mp.mallcoo.cn` / `plugin-mp.mallcoo.cn` 等独立子域（无 CM_DOMAIN 映射）的字面值保留在 env，不派生。

### 步骤 6：按 CM_DOMAIN 映射表替换硬编码域名

#### 6.1 读取映射表

读取 `references/env_variable_mapping.md`，获取 `CM_DOMAIN_*` → 域名清单。注意映射表的环境（customerId）：base 环境的值是 `*-base.mallcoo.net`，test 环境是 `*-midend-t.mallcoo.net`，生产环境需对应 customerId。

#### 6.2 替换规则

- 只替换域名部分，路径保持不变
- 优先精确匹配；找不到时根据域名语义推断（含 `i1`/图片 → `CM_DOMAIN_IMAGE`；含 `res` → `CM_DOMAIN_RES`；含 `upload` → `CM_DOMAIN_UPLOAD`；含 `bi` → `CM_DOMAIN_BIMP` 或 `CM_DOMAIN_BMP`；主服务/MP → `CM_DOMAIN_MP`）
- 推断结果必须告知用户，让其确认

#### 6.3 替换示例

```dotenv
# 替换前
VUE_APP_config_baseApi = http://mp.intra.panasonic.cn/api/bi/api
VUE_APP_config_cookie = .mp-t.mallcoo.cn

# 替换后（引用形式）
VUE_APP_config_baseApi = http://${CM_DOMAIN_MP}/api/bi/api
VUE_APP_config_cookie = .${CM_DOMAIN_MP}
```

#### 6.4 cookie 域名特殊处理

`.env.*` 中 `VUE_APP_config_cookie` 这类值是「点开头的域名」，替换时保留前导点：

```dotenv
VUE_APP_config_cookie = .${CM_DOMAIN_MP}
```

#### 6.5 三级子域名前缀扁平化

对于 `http://<subdomain>.${CM_DOMAIN_*}` 形式的 URL（如 `http://pmsn.${CM_DOMAIN_MP}`），统一改为 `http://${CM_DOMAIN_*}/a/<subdomain>` 路径前缀形式，不再使用三级子域名：

```dotenv
# 替换前
VITE_APP_PMSN_API = http://pmsn.${CM_DOMAIN_MP}

# 替换后
VITE_APP_PMSN_API = http://${CM_DOMAIN_MP}/a/pmsn
```

**原因：**
- 减少三级子域名 DNS / ingress 依赖，部署侧无需为每个子服务单独配 ingress 规则
- 主域名 + 路径前缀（`/a/<subdomain>`）走统一网关路由，CI/k8s 只需注入一个 `CM_DOMAIN_*`

**对策：**
- 治理时遇到 `<subdomain>.${CM_DOMAIN_*}` 形式，统一改为 `${CM_DOMAIN_*}/a/<subdomain>` 路径前缀形式
- 改完后在报告中提示「对应服务需在网关侧配置 `/a/<subdomain>` 路由」
- 如果该路径前缀在网关侧尚未配置，先与用户确认是保留旧三级域名还是等待网关侧补配置

#### 6.6 路径派生：按域名后斜杠数判断，短路径派生、长路径保留 .env

`.env.*` 中值含 `/api/*` 或 `/a/*` 路径前缀的完整 URL，按「域名后斜杠数」判断去留：

- **斜杠 ≤3 个** → 短路径，从 `.env` 删除，改在 `src/utils/config.js` 中从 `mpUrl` 拼接派生
- **斜杠 >3 个** → 完整地址，保留在 `.env`（路径太深、可读性差，派生后字符串过长不便维护）

**斜杠数计算方式：** URL 中域名后（即 `https://domain` 之后）的 `/` 数量。例如 `http://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd` 域名后为 `/a/console/pmsn/account/editpwd`，共 5 个斜杠。

| 变量示例 | 域名后路径 | 斜杠数 | 治理动作 |
|------|---------|:---------:|---------|
| `baseApi = http://${CM_DOMAIN_MP}/api/bi/api` | `/api/bi/api` | 3 | 派生 |
| `bimApi = http://${CM_DOMAIN_MP}/api/bim` | `/api/bim` | 2 | 派生 |
| `loginUrl = http://${CM_DOMAIN_MP}/a/passport/login` | `/a/passport/login` | 3 | 派生 |
| `changePwd = http://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd` | `/a/console/pmsn/account/editpwd` | 5 | **保留 .env** |
| `docsUrl = http://${CM_DOMAIN_MP}/a/mdocs/Support/Detail?docType=2&docID=247` | `/a/mdocs/Support/Detail`（问号后不计） | 3 | 派生 |

```dotenv
# 替换前（.env 中管理完整 URL）
VUE_APP_config_baseApi = http://${CM_DOMAIN_MP}/api/bi/api
VUE_APP_config_baseLogin = http://${CM_DOMAIN_MP}/a/passport/login
VUE_APP_config_changePwd = http://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd

# 替换后（.env 只保留主域名 + 斜杠 >3 的完整地址）
VUE_APP_config_mpUrl = http://${CM_DOMAIN_MP}
VUE_APP_config_changePwd = http://${CM_DOMAIN_MP}/a/console/pmsn/account/editpwd
```

```js
// src/utils/config.js 派生逻辑（仅斜杠 ≤3 的短路径派生，长路径仍读 env）
const mpUrl = config.mpUrl
config.baseApi = `${mpUrl}/api/bi/api`
config.bimApi = `${mpUrl}/api/bim`
config.baseLogin = `${mpUrl}/a/passport/login`
config.changePwd = process.env.VUE_APP_config_changePwd  // 斜杠 5，保留读 env
```

**原因：**
- `.env` 职责单一：只管理「主域名 / cookie 域 / 代理路径 / 深层完整地址」等值，短路径前缀放源码派生更利追溯
- 路径前缀（`/api/bi/api` / `/a/passport/login` 等）是业务约定，相对稳定，放在源码中派生更利于重构
- 深层路径（斜杠 >3）派生后字符串过长（如 `/a/console/pmsn/account/editpwd`），保留 .env 更易维护，且如 `docID` 变化时改 .env 即可
- 减少同主域名多次重复声明（一个 `mpUrl` 派生多个短路径 URL，避免 `.env` 中 7+ 行同主域名 URL 冗余）

**对策：**
- 治理时识别 `.env` 中值含 `/api/*` 或 `/a/*` 的变量，按斜杠数判断：≤3 派生删除，>3 保留
- 在 `config.js` 末尾（`for` 循环之后）加派生逻辑，从 `mpUrl` 拼接短路径 URL；长路径变量仍用 `process.env.VUE_APP_config_*` 读取
- `config.js` 中对应的 key 仍保留在 `config` 对象初始声明中（保证 `BI_config.<key>` 使用点能读到派生值或 .env 值）
- **dev 代理路径例外**：`.env.development` 中 `baseApi = /biapi` / `bimApi = /api_bim` 这类 devServer 代理路径不是完整 URL，保留不动（dev 时走代理而非直连主域名）
- 报告中提示「短路径从 .env 迁移到 config.js 派生；长路径（斜杠 >3）仍保留 .env，如需修改路径改 .env 即可」
- 如果 `public/config/config.js` 曾注入这些带路径的变量，派生逻辑会覆盖注入值（派生在 `for` 循环之后执行）；如需保留注入覆盖能力，删除对应派生行即可
- **判断时注意：** 问号 `?` 后的查询参数（如 `?docType=2&docID=247`）不计入斜杠数，只看路径部分
- **★ 与 5.5 强制规则的协同：** 即使某个变量斜杠 ≤3 适合派生，但如该主域在 `.env.production` 中已出现 1 次（派生源已存在），其他同主域变量必须派生到 `config.js`，不得在 `.env` 中保留任何同主域短路径变量。斜杠 >3 的长路径变量是**唯一例外**，可保留在 `.env`（但如出现次数统计 >1，仍需在报告中说明该保留的必要性）

### 步骤 7：同步修改源码使用点

#### 7.1 改名场景（如合并变量后）

对所有 `BI_config.<被合并变量名>` 使用点，逐个替换为 `BI_config.<合并目标变量名>`。

**用 `Edit` 的 `replace_all=true` 批量替换单文件内多处引用。**

**逐文件处理，不要跨文件批量 sed**（容易误伤注释、字符串）。

#### 7.2 注释行也要改

源码中注释行（如 `// location.href = BI_config.dashboardUrl + ...`）也要同步改，保持注释与代码一致。否则未来取消注释时会报错。

#### 7.3 核验

```bash
grep -rn "BI_config\.(被合并变量名)" src/
```

应为 0 匹配。如有残留，逐一处理。

### 步骤 8：生成治理报告

在项目根目录生成 `env-governance-report.md`，包含：

1. **治理决策摘要表**：议题 / 用户决策 / 执行结果
2. **每个 env 文件的变量使用情况总表**：变量 / 引用形式 / 引用次数 / 涉及文件数 / 治理动作
3. **已删除变量清单**：变量 / 删除原因
4. **源码改动清单**：文件 / 行号 / 改动内容
5. **变更前后对比**：每个 env 文件的原内容 vs 新内容
6. **注意事项与待人工确认事项**：如 `CM_DOMAIN_*` 运行时注入、devServer 代理冲突、未治理的 env 文件、硬编码 mock 域名等

### 步骤 9：勾选分批清单

如果项目来源自分批清单（如 `0/env_governance_batch.md`），治理完成后需在该清单中把对应项目的 `☐` 改为 `☑`。

**操作要点：**
- 只改对应项目那一行的复选框字符，不动其他行
- 用 `Edit` 精确替换，不要用 `replace_all`
- 勾选后无需在分批清单中追加治理摘要，详情已在项目根目录的 `env-governance-report.md` 中

### 步骤 10：提交代码并合并到 dev 分支

治理完成并通过 `env-governance-report.md` 记录后，按以下流程将改动合并到 dev 分支并推送远程。

**前提：** 用户明确同意执行 git 操作后才能开始（会话规则默认禁止 git commit / push / merge）。

**操作步骤：**

1. **在治理分支提交改动**（治理分支通常命名为 `master_base_env`）：
   ```bash
   git -C <project_dir> status --short          # 确认改动文件
   git -C <project_dir> add <files>             # 添加治理涉及的文件
   git -C <project_dir> commit -m "chore(env): 治理 env 变量，<本次治理摘要>"
   ```
   - 提交信息按 Conventional Commits：`chore(env): <imperative summary>`，subject ≤50 字符，需要时附简短 body 说明删除了哪些变量、域名替换策略
   - 必须包含治理的 `.env.*` 文件、`src/utils/config.js`（如有改动）、`env-governance-report.md`（如有新建）

2. **切到 dev 分支并拉取最新**：
   ```bash
   git -C <project_dir> checkout master_base_dev
   git -C <project_dir> pull origin master_base_dev
   ```

3. **合并治理分支到 dev 分支**：
   ```bash
   git -C <project_dir> merge master_base_env --no-edit
   ```
   - 优先 fast-forward；如出现冲突，逐文件解决后 `git add` + `git commit`，不要用 `--no-verify` 跳过钩子

4. **推送到远程**：
   ```bash
   git -C <project_dir> push origin master_base_dev
   ```

5. **回填治理分支**（可选，保持治理分支与 dev 同步）：
   ```bash
   git -C <project_dir> checkout master_base_env
   git -C <project_dir> merge master_base_dev --no-edit
   git -C <project_dir> push origin master_base_env
   ```

**操作要点：**
- 用 `git -C <dir>` 而非 `cd`，保持工作目录稳定
- 合并前先 `pull` 避免 fast-forward 失败
- 推送失败不要 `--force`，先排查原因（如远程有新提交需先 pull --rebase）
- 推送成功后，如远程提示创建 MR 的 URL，可在交付总结中附给用户

---

## 三、常见坑与注意事项

### 3.1 动态读取的「假未使用」

**现象：** `process.env.VUE_APP_config_foo` 在源码中搜不到，但删了之后线上报 `undefined`。

**原因：** `src/utils/config.js` 用 `process.env[\`VUE_APP_config_${key}\`]` 动态读取，grep 静态字符串搜不到。

**对策：** 先读 `config.js`，拿到 key 列表，再在源码中搜 `BI_config.<key>` 的真实引用。

**无 config.js 的项目例外：** 如果项目原本没有 config.js（所有变量静态读取 `process.env.VUE_APP_*`），不存在动态读取问题，但合并同主域变量时需新建 config.js 做派生（见 5.4）。

### 3.2 变量名大小写不匹配

**现象：** `.env` 里写 `VUE_APP_config_aiapi`，但 `config.js` 的 key 是 `aiApi`（驼峰），实际读到的是 `VUE_APP_config_aiApi`，小写的 `aiapi` 从未被读到。

**对策：** 比对 `.env` 变量名与 `config.js` key 的大小写，不一致时以 `config.js` 为准修正 `.env`。

### 3.3 cookie 域名前导点

`.env` 中 `VUE_APP_config_cookie = .mp-t.mallcoo.cn` 替换为 `${CM_DOMAIN_MP}` 时，前导点要保留：

```dotenv
VUE_APP_config_cookie = .${CM_DOMAIN_MP}
```

否则 cookie 会被写到子域名，跨子域共享失效。

### 3.4 devServer 代理路径 vs 绝对 URL

`.env.development` 中 `VUE_APP_config_baseApi = /biapi` 是 devServer 代理路径，不是真实 URL。如果按 CM_DOMAIN 替换成 `http://mp-base.mallcoo.net/api/bi/api`，dev 时浏览器会直连该域名而非走代理，可能 CORS 不通。

**对策：** 治理 dev 环境前向用户确认：是保留代理路径，还是换成字面值直连。如果换成字面值，要在报告中提示「可能需要同步调整 `vue.config.js` 的 devServer proxy 配置」。

### 3.5 `${CM_DOMAIN_*}` 的运行时注入

`.env.production` 用 `${CM_DOMAIN_MP}` 引用，依赖 dotenv-expand 在构建时展开。CI/k8s 部署时必须确保 `CM_DOMAIN_MP` 在对应环境被注入为正确值（base 是 `mp-base.mallcoo.net`，生产可能是其他值）。

**对策：** 在报告中明确提示「部署侧需注入 `CM_DOMAIN_*` 环境变量」。

### 3.6 注释中的引用也要改

源码中 `// location.href = BI_config.dashboardUrl + ...` 这种注释行，合并变量后也要同步改成 `BI_config.mpUrl`，否则未来取消注释时会报 `undefined`。

### 3.7 `public/config/config.js` 的运行时注入

如果项目有 `public/config/config.js` 写 `window.MallcooApi = {}`，`src/utils/config.js` 会优先读 `window.MallcooAPi`，空对象时才回退到 `process.env`。这意味着：

- 部署后 `VUE_APP_config_*` 的值会被打到 bundle 里（构建时注入）。
- 想运行时动态切换环境，需要在 `public/config/config.js` 中注入对应键值。

**对策：** 治理时不动 `public/config/config.js`，但在报告中提示这个机制。

### 3.8 映射表环境差异

`env_variable_mapping.md` 给的是某个 customerId（如 57=base）的值。生产环境 customerId 不同，`CM_DOMAIN_MP` 的值也不同。

**对策：** 用 `${CM_DOMAIN_MP}` 引用而非字面值，让部署侧按环境注入。报告中提示「映射表值是 base 环境，生产需对应 customerId」。

### 3.9 同主域变量未派生到 config.js（强制）

**现象：** 治理后 `.env.production` 中仍有多个变量值引用同一个 `${CM_DOMAIN_*}` 主域（如 `VUE_APP_AUTHCONFIG = 'https://${CM_DOMAIN_MP}'` 和 `VUE_APP_LOGIN = 'https://${CM_DOMAIN_MP}/a/passport'` 并存），违反 5.5 节强制规则。

**原因：** 治理时只删了部分同主域变量，漏掉了 login/signoutUrl/passwordUrl/handleUrl/authConfigApi 等短路径变量的派生，让它们继续以 env 变量形式存在；或治理时未识别到多个变量共用同一主域。

**对策：**
- 治理步骤 5.5 中新增的同主域出现次数统计，对每个 `${CM_DOMAIN_*}` 主域在 `.env.production` 中的出现次数必须 ≤1（派生源例外），>1 即为遗漏
- 检查命令：
  ```bash
  grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
  ```
- 发现 >1 的主域，将该主域下所有斜杠 ≤3 的短路径变量派生到 `config.js`，仅保留派生源（如 `VUE_APP_AUTHCONFIG` / `VUE_APP_LOCAL` / `VUE_APP_M` 等主域直读变量）
- 如该主域原本无派生源变量（所有变量都带路径前缀），需新增一个纯主域变量作为派生源
- 多主域场景（如同时使用 `${CM_DOMAIN_MP}` 和 `${CM_DOMAIN_M}`）：每个主域都应有自己的派生源变量，每个主域在 `.env.production` 中只允许出现 1 次

---

## 四、治理自查清单（交付前必走）

> 每项治理完成后，**必须**对照本清单逐项自查。任意一项未满足就回到对应步骤补齐，不要跳过。
> 配套 review skill：`.claude/skills/env-governance-review/SKILL.md`（独立 review 流程，可在交付前调起）。

### 4.1 变量去留自查

- [ ] **0 引用变量已全部删除**（步骤 4）：对每个 env 文件，所有 `process.env.VUE_APP_*` 0 引用的变量（含注释中引用、动态 key 遍历的假未用变量）都已删除，含紧邻的注释行和空行。
- [ ] **`NODE_ENV` / `VUE_APP_*_PROXY` / 用户明确要求保留的变量未误删**（步骤 4 特例）。
- [ ] **动态读取的假未用变量已识别**（3.1）：`src/utils/config.js`（如存在）中 `process.env[\`VUE_APP_config_${key}\`]` 遍历的 key 列表已全部确认有真实引用，未被误删。

### 4.2 同值合并与路径派生自查

- [ ] **同主域变量已合并 / 派生**（步骤 5 + 6.6）：`.env.production` 中同 `${CM_DOMAIN_*}` 主域的短路径变量（斜杠 ≤3）已删除，改由 `src/utils/config.js` 派生；同值变量已合并到语义最通用的目标变量。
- [ ] **★ 同主域出现次数 ≤1**（步骤 5.5 强制规则）：每个 `${CM_DOMAIN_*}` 主域在 `.env.production` 中只出现 1 次（派生源例外）。用 `grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn` 检查，>1 即为遗漏，需补齐派生。
  - **复核方法**：对每个出现 >1 的主域，列出该主域下所有变量，将斜杠 ≤3 的短路径变量派生到 `config.js`，仅保留派生源
  - **多主域场景**：每个主域独立计数（如 `${CM_DOMAIN_MP}` 和 `${CM_DOMAIN_M}` 分别 ≤1）
  - **独立子域例外**：`coupon-mp.mallcoo.cn` / `transfer-mp.mallcoo.cn` 等无 CM_DOMAIN 映射的字面值不计入
- [ ] **斜杠 >3 的长路径变量仍保留在 .env**（步骤 6.6）：对每个被派生的变量，已核对「域名后斜杠数 ≤3」。**斜杠 >3 的变量必须保留在 .env**，不能派生到 config.js。
  - **复核方法**：列出所有派生变量，对每个变量值计算 `域名后的 '/' 数量`（问号 `?` 后的查询参数不计入）。>3 → 回退到 .env 保留，config.js 改 `process.env.VUE_APP_*` 读取。
  - **常见误判**：`/a/pms/mallapp/list`（4 斜杠）、`/a/bi/biapi/api/mall/redirect/to/tag/list`（7 斜杠）这类深层路径不能派生。
  - **★ 与 5.5 强制规则的协同**：如某主域在 `.env.production` 中出现 >1 且其中一个是斜杠 >3 的长路径变量，该长路径变量仍可保留在 .env，但需在报告中明确说明保留的必要性（斜杠 >3 派生后字符串过长不便维护）
- [ ] **项目无 config.js 时已按 5.4 新建**：如项目原本无 `src/utils/config.js`，派生合并时已新建 config.js，尾斜杠处理已就位（`local` 保留尾斜杠、派生值去尾斜杠）。
- [ ] **dev 代理路径未误派生**（步骤 6.6 例外）：`.env.development` 中 `baseApi = /biapi` 这类 devServer 代理路径（非完整 URL）保留不动，未按 CM_DOMAIN 替换。
- [ ] **dev 代理冲突已在报告中提示**（5.4 A/B 方案）：如 `request_*.js` 改用 config 派生值，dev 直连可能 CORS 不通的风险已在报告中提示。

### 4.3 域名替换自查

- [ ] **硬编码域名已替换为 `${CM_DOMAIN_*}`**（步骤 6.2）：`.env.production` 中所有 `*.mallcoo.cn` / `*.mallcoo.net` 字面值已替换为引用形式（dev 用 `*-base.mallcoo.net` 字面值例外）。
- [ ] **cookie 域名保留前导点**（6.4）：`VUE_APP_*_cookie = .mp-t.mallcoo.cn` → `.${CM_DOMAIN_MP}`，前导点未丢。
- [ ] **三级子域名已扁平化**（6.5）：`<subdomain>.${CM_DOMAIN_*}` → `${CM_DOMAIN_*}/a/<subdomain>`，网关侧需配 `/a/<sub>` 路由的风险已在报告中提示。
- [ ] **映射表环境差异已在报告中提示**（3.8）：`${CM_DOMAIN_*}` 是 base 环境值，生产需对应 customerId 的提示已写入报告。

### 4.4 源码同步自查

- [ ] **所有 `BI_config.*` / `process.env.VUE_APP_*` 使用点已同步修改**（步骤 7）：合并 / 派生后被改名的变量，源码中所有使用点（含注释行）已替换为合并目标名或 `config.*`。
- [ ] **核验无残留**：`grep -rn "BI_config\.(被合并变量名)" src/` 为 0 匹配；`grep -rn "process.env.VUE_APP_(被派生变量名)" src/` 为 0 匹配（保留在 .env 的长路径变量除外）。
- [ ] **变量名大小写已对齐**（3.2）：`.env` 变量名与 `config.js` key 的大小写已比对，不一致时已以 `config.js` 为准修正 `.env`。

### 4.5 交付物自查

- [ ] **`env-governance-report.md` 已生成**（步骤 8）：含决策摘要表 / 变量使用情况总表 / 已删除变量清单 / 源码改动清单 / 变更前后对比 / 待人工确认事项 6 个章节。
- [ ] **分批清单已勾选**（步骤 9）：`0/env_governance_batch.md` 中对应项目的 `☐` 已改为 `☑`（用 `Edit` 精确替换，未动其他行）。
- [ ] **git 提交按会话规则未执行**：未自行 commit / push / merge，已提示用户手动执行（步骤 10 的前提）。

---

## 五、交付物

1. 修改后的 `.env.development` / `.env.production`（及按用户决策治理的其他 env 文件）
2. 修改后的 `src/utils/config.js`（如合并变量，去除冗余 key）
3. 修改后的 `src/` 下所有 `BI_config.*` 使用点（如合并变量）
4. `env-governance-report.md`（项目根目录）
5. 治理分支已合并到 `master_base_dev` 并推送到远程

---

## 六、何时不启用

- 项目不是 Vue CLI（如 Vite / Next.js / 纯 Node 服务）：env 加载机制不同，流程需调整。
- 一次性脚手架项目、demo 项目：治理收益低于成本。
- 用户明确要求「只改 .env 不动源码」：跳过步骤 7，但要在报告中提示「源码中 `BI_config.*` 读取的被合并变量会变成 undefined」。
