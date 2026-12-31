---
name: vite-env-governance
description: Vite 项目（Vue 3 + TypeScript）的 .env 文件治理流程：盘点 VITE_* 变量使用情况、删除未用变量、按 CM_DOMAIN 映射表替换硬编码域名、同主域短路径变量通过 config.ts 派生合并、三级子域名扁平化为路径前缀。适用于所有使用 import.meta.env.VITE_* 与 window.MallcooAPi 动态注入配置的 Vite 项目。当用户要求对 Vite 项目做 env 治理、域名替换、变量清理、CM_DOMAIN 映射时，必须使用此 skill。也适用于已有 Vue CLI 治理 skill 但项目实际是 Vite 的场景。
---

# Vite 项目 ENV 治理流程

> 适用对象：Vite 项目（`.env.development` / `.env.production`，变量前缀 `VITE_*`）
> 配套映射表：`references/env_variable_mapping.md`（CM_DOMAIN 域名清单）
> 与 Vue CLI 治理的区别：变量前缀 `VITE_*`（非 `VUE_APP_*`）、读取方式 `import.meta.env.VITE_*`（非 `process.env.*`）、config 文件为 `.ts`
> 治理原则：能删则删，能合则合，同主域短路径派生到 config.ts，三级子域名扁平化为路径前缀

---

## 一、流程概览

```
1. 盘点 .env.* → 2. 搜索引用 → 3. 删除未用 → 4. 域名替换 → 5. 同主域派生 → 6. 三级子域名扁平化 → 7. 同步源码 → 8. 自查
```

---

## 二、详细步骤

### 步骤 1：盘点 .env.* 文件中所有变量

读取 `.env.development` 和 `.env.production`，提取 `VITE_*=value` 形式的变量名。忽略注释行和空行。

### 步骤 2：搜索每个变量在源码中的引用

#### 2.1 静态引用

```bash
grep -rn "import\.meta\.env\.VITE_<VAR>" src/ --include="*.ts" --include="*.vue" --include="*.js"
```

#### 2.2 动态引用（config.ts 遍历）

Vite 项目典型的 config.ts 写法：

```ts
const config = {
  local: '',
  upload: '',
  pic: '',
  // ...
}
for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length
    ? window.MallcooAPi[`VITE_${key}`]
    : import.meta.env[`VITE_${key}`]
}
export default config
```

对这种写法：
1. config 对象的 key 列表决定了哪些 `VITE_<key>` 变量被动态读取
2. 在源码中搜 `config.<key>` 确认每个 key 的真实引用
3. **注意**：config 的 key 直接对应 `VITE_<key>`（非 `VITE_APP_config_<key>`），大小写敏感

#### 2.3 硬编码引用

搜索源码中直接拼接域名的模式（不经 config/env 读取的硬编码）：

```bash
grep -rn "mallcoo\.\(cn\|net\)" src/ --include="*.ts" --include="*.vue"
```

这些也需要治理，改为使用 `config.*`。

### 步骤 3：删除未使用变量

对引用次数为 0 的变量，在 `.env.*` 中删除变量行及紧邻注释行。

**不删除的特例**：`NODE_ENV`、用户明确要求保留的变量。

### 步骤 4：按 CM_DOMAIN 映射表替换硬编码域名

读取 `references/env_variable_mapping.md` 获取映射关系。

#### 4.1 替换规则

| 环境 | 替换方式 | 示例 |
|---|---|---|
| `.env.development` | 直接使用 base 环境域名字面值 | `http://mp-base.mallcoo.net` |
| `.env.production` | 使用 `${CM_DOMAIN_*}` 变量引用 | `http://${CM_DOMAIN_MP}` |

#### 4.2 协议统一为 http

base 环境统一使用 `http://`（非 `https://`），与已治理的其他项目保持一致。

#### 4.3 常用域名映射

| 业务含义 | CM_DOMAIN 变量 | base 域名 |
|---|---|---|
| 管理后台主域 | `CM_DOMAIN_MP` | `mp-base.mallcoo.net` |
| 文件上传 | `CM_DOMAIN_UPLOAD` | `upload3-base.mallcoo.net` |
| 图片站点 | `CM_DOMAIN_IMAGE` | `i1-base.mallcoo.net` |
| C端/小程序 | `CM_DOMAIN_M` | `m-base.mallcoo.net` |

完整映射见 `references/env_variable_mapping.md`。

#### 4.4 cookie 域名

cookie 变量如需前导点（跨子域共享），保留前导点：
```
VITE_cookie = '.${CM_DOMAIN_MP}'
```

如原值无前导点，则不加。

### 步骤 5：同主域短路径变量派生到 config.ts

**核心原则**：与 `VITE_local`（主域）域名相同或可派生的变量，从 .env 中移除，改在 config.ts 中基于 `config.local` 拼接路径。

#### 5.1 识别可派生变量

检查 `.env.*` 中值为 `<主域>/a/<path>` 或 `<子域名>.<主域>` 形式的变量：

| 模式 | 示例（原值） | 派生方式 |
|---|---|---|
| 主域 + 路径前缀 | `http://mp-base.mallcoo.net/a/coupon` | `${config.local}/a/coupon` |
| 子域名.主域 + 路径 | `http://user.mp-base.mallcoo.net/Member/...` | `${config.local}/a/user/Member/...` |
| 与主域完全相同 | `http://mp-base.mallcoo.net`（login） | 直接复用 `config.local` |

#### 5.2 三级子域名扁平化

`<subdomain>.<主域>` 形式统一改为 `<主域>/a/<subdomain>` 路径前缀：

```
# 替换前
VITE_user = http://user.mp-base.mallcoo.net/Member/UserInfoDetail?
VITE_coupon = http://coupon.mp-base.mallcoo.net

# 替换后（在 config.ts 中派生）
config.user = `${config.local}/a/user/Member/UserInfoDetail?`
config.coupon = `${config.local}/a/coupon`
```

#### 5.3 斜杠数规则

按域名后斜杠数判断是否派生：
- **≤3 个斜杠**：派生到 config.ts，从 .env 删除
- **>3 个斜杠**：保留在 .env，路径太深不适合派生

问号 `?` 后的查询参数不计入斜杠数。

#### 5.4 config.ts 派生写法

在 `for` 循环之后、`export` 之前添加派生逻辑：

```ts
const config = {
  local: '',
  upload: '',
  pic: '',
  cookie: '',
  // ...业务类
  coupon: '',
  user: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length
    ? window.MallcooAPi[`VITE_${key}`]
    : import.meta.env[`VITE_${key}`]
}

// 同主域短路径派生（从 .env 删除，基于 local 拼接）
config.coupon = `${config.local}/a/coupon`
config.user = `${config.local}/a/user/Member/UserInfoDetail?`

export default config
```

**要点**：
- config 对象中仍保留 key 声明（保证类型和结构完整）
- 派生写在 for 循环之后，会覆盖循环中读到的 undefined
- 被派生的 key 不再需要 env 变量（`.env.*` 中删除对应行）

#### 5.5 也应从 .env 移除的变量

与 `VITE_local` 完全同值、在源码中无独立引用的变量也应删除。如 `VITE_login` 值与 `VITE_local` 完全相同且源码中未使用 `config.login`，直接删除。

### 步骤 6：同步修改源码使用点

#### 6.1 硬编码域名拼接改用 config

源码中直接拼接 `config.cookie` 构造域名的写法：

```ts
// 改前
const goUserURL = ref(`https://user.${config.cookie}/Member/UserInfoDetail?`)

// 改后（直接使用已派生的 config.user）
const goUserURL = ref(config.user)
```

#### 6.2 核验无残留

```bash
grep -rn "mallcoo\.\(cn\|net\)" src/ --include="*.ts" --include="*.vue"
grep -rn "user\.\${config\." src/ --include="*.ts" --include="*.vue"
```

应为 0 匹配（.env 文件中的字面值除外）。

### 步骤 7：自查清单

- [ ] env 中所有 0 引用变量已删除
- [ ] `.env.production` 中无 `mallcoo.cn/net` 硬编码域名（全部替换为 `${CM_DOMAIN_*}`）
- [ ] `.env.development` 使用 `*-base.mallcoo.net` 字面值
- [ ] 协议统一为 `http://`
- [ ] 同主域短路径变量已从 env 移除，改由 config.ts 派生
- [ ] 三级子域名已扁平化为 `/a/<subdomain>` 路径前缀
- [ ] 斜杠 >3 的长路径变量仍保留在 .env
- [ ] config.ts 中 key 声明保留完整，派生逻辑在 for 循环之后
- [ ] 源码中硬编码域名拼接已改用 config.*
- [ ] cookie 域名前导点处理正确

---

## 三、与 Vue CLI 治理的关键差异

| 维度 | Vue CLI | Vite |
|---|---|---|
| 变量前缀 | `VUE_APP_*` | `VITE_*` |
| 读取方式 | `process.env.VUE_APP_*` | `import.meta.env.VITE_*` |
| 动态读取 | `process.env[\`VUE_APP_config_${key}\`]` | `import.meta.env[\`VITE_${key}\`]` |
| config 文件 | `config.js` | `config.ts` |
| key 命名 | `VUE_APP_config_<key>` → key | `VITE_<key>` → key（更简洁） |
| 变量展开 | dotenv-expand 内置 | Vite 内置支持 `${VAR}` 引用 |

---

## 四、实战示例（general.a.mp）

### 治理前

`.env.development`：
```
VITE_local = 'https://mp-t.mallcoo.cn'
VITE_login = 'https://passport.mp-t.mallcoo.cn'
VITE_cookie = 'mp-t.mallcoo.cn'
VITE_upload = 'https://upload3-t.mallcoo.cn/'
VITE_pic = https://i1-t.mallcoo.cn
VITE_mdomain = https://m-t.mallcoo.cn
VITE_coupon = https://coupon.mp-t.mallcoo.cn
VITE_user = 'https://user.mp-t.mallcoo.cn/Member/UserInfoDetail?'
```

### 治理后

`.env.development`：
```
VITE_local = 'http://mp-base.mallcoo.net'
VITE_cookie = 'mp-base.mallcoo.net'
VITE_upload = 'http://upload3-base.mallcoo.net/'
VITE_pic = http://i1-base.mallcoo.net
VITE_mdomain = http://m-base.mallcoo.net
```

`.env.production`：
```
VITE_local = 'http://${CM_DOMAIN_MP}'
VITE_cookie = '${CM_DOMAIN_MP}'
VITE_upload = 'http://${CM_DOMAIN_UPLOAD}/'
VITE_pic = http://${CM_DOMAIN_IMAGE}
VITE_mdomain = http://${CM_DOMAIN_M}
```

`config.ts` 新增派生：
```ts
config.coupon = `${config.local}/a/coupon`
config.user = `${config.local}/a/user/Member/UserInfoDetail?`
```

**治理决策说明**：
- `VITE_login`：与 `VITE_local` 同值且源码无引用 → 删除
- `VITE_coupon`：`coupon.<主域>` 子域名 → 扁平化为 `/a/coupon` 路径，config.ts 派生
- `VITE_user`：`user.<主域>/Member/...` → 扁平化为 `/a/user/Member/...`，config.ts 派生
- `VITE_cookie`：production 中无前导点（原值无前导点）→ 保持无前导点
- 源码 `goUserURL` 硬编码 `https://user.${config.cookie}/...` → 改用 `config.user`

---

## 五、何时不启用

- 项目是 Vue CLI（使用 `VUE_APP_*`）：用 `env-variable-governance` 的 `env-governance-procedure.md`
- 一次性 demo 项目：治理收益低
- 用户明确要求只改 .env 不动源码