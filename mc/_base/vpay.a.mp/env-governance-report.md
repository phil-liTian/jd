# 环境变量治理报告：vpay.a.mp

> 治理时间：2026-09-02
> 操作目录：`/Users/litian.phil/mc/_base/vpay.a.mp/`
> 分支：`master_base_env`
> 治理范围：`.env.development` / `.env.production`，`.env.simulation` / `.env.staging` 按用户决策未治理；`.env.development.local` 保留不修复 bug

## 一、治理决策摘要表

| 议题 | 决策 | 执行结果 |
|---|---|---|
| `.env.development.local` 处理 | 保留文件不修复 bug | 文件保留原内容（`VUE_APP_PAGELOCAL` + `# VUE_APP_ISH = true` 注释），`vue.config.js:19` `process.VUE_APP_PAGELOCAL` 少 `.env.` 的 bug 不修复，`isH=false` 时走 `process.env.VUE_APP_LOCAL` fallback，行为不变 |
| `.env.simulation` / `.env.staging` 治理 | 不处理 | 两者都 `NODE_ENV=production`，simulation 指向 `mp-p`（预发布）、staging 指向 `mp-t`（测试），域名不同保留双份 |
| `VUE_APP_USERLOCAL`（独立子域）处理 | 扁平化为 `a/user` 路径派生 | `user.mp.mallcoo.cn` / `user.mp-t.mallcoo.cn` 三级子域扁平化为 `${mpBase}/a/user`，从 `VUE_APP_LOCAL` 派生到 `config.userUrl`，删除 env 变量 |
| `VUE_APP_LOGIN`（同主域短路径）处理 | 派生到 config.ts | `passport.mp.mallcoo.cn` 三级子域扁平化为 `${mpBase}/a/passport`，从 `VUE_APP_LOCAL` 派生到 `config.loginUrl`，删除 env 变量 |
| `VUE_APP_COOKIE_DOMAIN` 处理 | 派生到 config.ts | `mp.mallcoo.cn` / `mp-t.mallcoo.cn` 从 `VUE_APP_LOCAL` 派生 `mpHost`（去 `https://` 前缀），删除 env 变量 |
| `VUE_APP_BASE_SERVICE` 处理 | 删除 | 源码 0 引用死代码 |
| `VUE_APP_COMMPAGE` 处理 | 删除 | 源码 0 引用死代码 |
| `VUE_APP_ISH` 处理 | 保留 | `vue.config.js:5` 判断 `pathRewrite`，dev 独立保留 |
| `VUE_APP_AUTH_API` 处理 | 保留 | dev 为 `/authapi` 代理路径，prod 为 `/api`，axios baseURL 直读 env |
| `VUE_APP_UPLOAD_API` 处理 | 保留 | 独立主域 UPLOAD，源码 `api/upload.ts:4,13` 直读 |
| `VUE_APP_PIC_ROOT` 处理 | 保留 | 独立主域 IMAGE，源码 `utils/img.ts:15,20,38` 直读，`vue.config.js:73` 构建期 favicon |
| `VUE_APP_PUBLIC_PATH` 处理 | 保留 | `vue.config.js:72` 构建期 `pPath` 注入，prod 替换为 `${CM_DOMAIN_RES}` |
| `VUE_APP_LOCAL` 处理 | 保留作派生源 | 作为 `mpBase`/`mpHost`/`loginUrl`/`cookie_domain`/`userUrl` 的派生源，prod 替换为 `${CM_DOMAIN_MP}`，dev 用 `mp-base.mallcoo.net` 字面值 |

## 二、变量使用情况总表（.env.production）

| 变量 | 值（prod 治理后） | 引用形式 | 引用次数 | 涉及文件数 | 治理动作 |
|---|---|---|---|---|---|
| `NODE_ENV` | `production` | 内置 | — | — | 保留 |
| `VUE_APP_AUTH_API` | `/api` | `process.env.VUE_APP_AUTH_API` | 1 | 1 (`request_auth.ts:6`) | 保留（dev/prod 均为相对路径，axios baseURL） |
| `VUE_APP_LOCAL` | `https://${CM_DOMAIN_MP}/` | `process.env.VUE_APP_LOCAL` | 1 | 1 (`config.ts:1` 派生源) | 保留作派生源 |
| `VUE_APP_UPLOAD_API` | `https://${CM_DOMAIN_UPLOAD}/` | `process.env.VUE_APP_UPLOAD_API` | 2 | 1 (`api/upload.ts:4,13`) | 保留（独立主域 UPLOAD） |
| `VUE_APP_PIC_ROOT` | `https://${CM_DOMAIN_IMAGE}` | `process.env.VUE_APP_PIC_ROOT` | 3 | 1 (`utils/img.ts:15,20,38`) + 1 (vue.config.js:73) | 保留（独立主域 IMAGE） |
| `VUE_APP_PUBLIC_PATH` | `https://${CM_DOMAIN_RES}/mp/js/status.js` | `process.env.VUE_APP_PUBLIC_PATH` | 1 | 1 (`vue.config.js:72`) | 保留（构建期 `pPath` 注入） |
| ~~`VUE_APP_LOGIN`~~ | ~~`https://passport.mp.mallcoo.cn`~~ | ~~`process.env.VUE_APP_LOGIN`~~ | 3 | 2 (`permission.ts:95,101`, `request_auth.ts:39`) | **删除**，改为 `config.loginUrl` 派生 |
| ~~`VUE_APP_COOKIE_DOMAIN`~~ | ~~`mp.mallcoo.cn`~~ | ~~`process.env.VUE_APP_COOKIE_DOMAIN`~~ | 1 | 1 (`auth.ts:15`) | **删除**，改为 `config.cookie_domain` 派生 |
| ~~`VUE_APP_USERLOCAL`~~ | ~~`https://user.mp.mallcoo.cn`~~ | ~~`process.env.VUE_APP_USERLOCAL`~~ | 1 | 1 (`order.vue:251`) | **删除**，改为 `config.userUrl` 派生（三级子域扁平化为 `${mpBase}/a/user`） |
| ~~`VUE_APP_BASE_SERVICE`~~ | ~~`https://mp.mallcoo.cn/a/publicpage/service`~~ | — | 0 | 0 | **删除**（0 引用死代码） |
| ~~`VUE_APP_COMMPAGE`~~ | ~~`https://mp.mallcoo.cn/a/commpage`~~ | — | 0 | 0 | **删除**（0 引用死代码） |

## 三、已删除变量清单

| 变量 | .env 文件 | 删除原因 |
|---|---|---|
| `VUE_APP_LOGIN` | dev / prod | 同主域 MP 短路径变量（`passport.mp` 三级子域扁平化为 `${mpBase}/a/passport`），按 5.5 强制规则派生到 `config.ts` 的 `loginUrl`，源码使用点 3 处改用 `config.loginUrl` |
| `VUE_APP_COOKIE_DOMAIN` | dev / prod | 同主域 MP，从 `VUE_APP_LOCAL` 派生 `mpHost` 作为 cookie 域，源码使用点 1 处改用 `config.cookie_domain` |
| `VUE_APP_USERLOCAL` | dev / prod | 同主域 MP 短路径变量（`user.mp` 三级子域扁平化为 `${mpBase}/a/user`），按用户决策「扁平处理 a/user 这样」派生到 `config.ts` 的 `userUrl`，源码使用点 1 处改用 `config.userUrl` |
| `VUE_APP_BASE_SERVICE` | dev / prod | 0 引用死代码 |
| `VUE_APP_COMMPAGE` | dev / prod | 0 引用死代码 |

## 四、源码改动清单

| 文件 | 行号 | 改动内容 |
|---|---|---|
| `src/utils/config.ts` | 新建 | 派生 `mpBase`/`mpHost`/`cookie_domain`/`loginUrl`/`userUrl`，从 `VUE_APP_LOCAL` 派生 |
| `src/permission.ts` | 7 | 新增 `import config from '@/utils/config'` |
| `src/permission.ts` | 96 | `process.env.VUE_APP_LOGIN` → `config.loginUrl`（登入失败跳转） |
| `src/permission.ts` | 102 | `process.env.VUE_APP_LOGIN` → `config.loginUrl`（无 token 跳转） |
| `src/utils/request_auth.ts` | 5 | 新增 `import config from '@/utils/config'` |
| `src/utils/request_auth.ts` | 40 | `process.env.VUE_APP_LOGIN` → `config.loginUrl`（401 跳转） |
| `src/utils/auth.ts` | 2 | 新增 `import config from '@/utils/config'` |
| `src/utils/auth.ts` | 16 | `process.env.VUE_APP_COOKIE_DOMAIN` → `config.cookie_domain` |
| `src/views/mall/offline/order.vue` | 240 | 新增 `import config from '@/utils/config'` |
| `src/views/mall/offline/order.vue` | 251-253 | 删除 `let config = process.env`；`VUSERLOCAL = process.env.VUE_APP_USERLOCAL` → `VUSERLOCAL = config.userUrl`；`VLOCAL = process.env.VUE_APP_LOCAL` → `VLOCAL = config.local` |
| `.env.development` | 整文件重写 | 删除 5 个变量（LOGIN/COOKIE_DOMAIN/USERLOCAL/BASE_SERVICE/COMMPAGE），保留 5 个变量（LOCAL/AUTH_API/ISH/UPLOAD_API/PIC_ROOT/PUBLIC_PATH），域名替换为 `*-base.mallcoo.net` 字面值 |
| `.env.production` | 整文件重写 | 删除 5 个变量（LOGIN/COOKIE_DOMAIN/USERLOCAL/BASE_SERVICE/COMMPAGE），保留 5 个变量（LOCAL/AUTH_API/UPLOAD_API/PIC_ROOT/PUBLIC_PATH），域名替换为 `${CM_DOMAIN_*}` 引用形式 |
| `.env.development.local` | 保留不修复 bug | 文件保留原内容（`VUE_APP_PAGELOCAL` + 注释），`vue.config.js:19` `process.VUE_APP_PAGELOCAL` 少 `.env.` 的 bug 不修复，`isH=false` 时走 fallback `process.env.VUE_APP_LOCAL`，行为不变 |

## 五、变更前后对比

### .env.development

**变更前：**
```dotenv
// 权限菜单
VUE_APP_AUTH_API = '/authapi'
VUE_APP_ISH = false

VUE_APP_LOCAL = 'https://mp-t.mallcoo.cn/'

VUE_APP_USERLOCAL='https://user.mp-t.mallcoo.cn'

VUE_APP_LOGIN = 'https://passport.mp-t.mallcoo.cn'


VUE_APP_COOKIE_DOMAIN = 'mp-t.mallcoo.cn'


// 上传
VUE_APP_UPLOAD_API = 'https://upload3-t.mallcoo.cn/'
VUE_APP_PIC_ROOT = https://i1-t.mallcoo.cn


//帮助组件
VUE_APP_BASE_SERVICE='https://f.mp-t.mallcoo.cn:8087/a/publicpage/service'

//跳转公共相关页面
VUE_APP_PUBLIC_PATH = https://mpres-t.mallcoo.net/mp/js/status.js

//跳转公共站点域名
VUE_APP_COMMPAGE = https://mp-t.mallcoo.cn/a/commpage
```

**变更后：**
```dotenv
// 权限菜单
VUE_APP_AUTH_API = '/authapi'
VUE_APP_ISH = false

VUE_APP_LOCAL = 'https://mp-base.mallcoo.net/'

// 上传
VUE_APP_UPLOAD_API = 'https://upload3-base.mallcoo.net/'
VUE_APP_PIC_ROOT = https://i1-base.mallcoo.net

//跳转公共相关页面
VUE_APP_PUBLIC_PATH = https://mpres-base.mallcoo.net/mp/js/status.js
```

### .env.production

**变更前：**
```dotenv
NODE_ENV = production

// 权限菜单
VUE_APP_AUTH_API = '/api'

VUE_APP_LOCAL = 'https://mp.mallcoo.cn/'

VUE_APP_USERLOCAL='https://user.mp.mallcoo.cn'

VUE_APP_LOGIN = 'https://passport.mp.mallcoo.cn'


VUE_APP_COOKIE_DOMAIN = 'mp.mallcoo.cn'


// 上传
VUE_APP_UPLOAD_API = 'https://upload3.mallcoo.cn/'
VUE_APP_PIC_ROOT = https://i1.mallcoo.cn


//帮助组件
VUE_APP_BASE_SERVICE='https://mp.mallcoo.cn/a/publicpage/service'

//跳转公共相关页面
VUE_APP_PUBLIC_PATH = https://mpres.mallcoo.net/mp/js/status.js

//跳转公共站点域名
VUE_APP_COMMPAGE = https://mp.mallcoo.cn/a/commpage
```

**变更后：**
```dotenv
NODE_ENV = production

// 权限菜单
VUE_APP_AUTH_API = '/api'

VUE_APP_LOCAL = 'https://${CM_DOMAIN_MP}/'

// 上传
VUE_APP_UPLOAD_API = 'https://${CM_DOMAIN_UPLOAD}/'
VUE_APP_PIC_ROOT = https://${CM_DOMAIN_IMAGE}

//跳转公共相关页面
VUE_APP_PUBLIC_PATH = https://${CM_DOMAIN_RES}/mp/js/status.js
```

### .env.development.local

**变更前：**
```dotenv
  VUE_APP_PAGELOCAL = 'https://liteapp2.mp-t.mallcoo.cn/'
# VUE_APP_ISH = true
```

**变更后：** 文件保留不修复 bug（按用户决策）

### .env.simulation / .env.staging

未治理（按用户决策不处理）。

## 六、同主域出现次数检查（5.5 强制规则）

```bash
$ grep -oE '\$\{CM_DOMAIN_[A-Z]+\}' .env.production | sort | uniq -c | sort -rn
   1 ${CM_DOMAIN_MP}
   1 ${CM_DOMAIN_UPLOAD}
   1 ${CM_DOMAIN_RES}
   1 ${CM_DOMAIN_IMAGE}
```

**结论：** 每个 `${CM_DOMAIN_*}` 主域在 `.env.production` 中只出现 1 次，符合 5.5 强制规则——`${CM_DOMAIN_MP}` 仅在派生源 `VUE_APP_LOCAL` 中出现，其余同主域短路径变量（`loginUrl`/`cookie_domain`/`userUrl`）全部派生到 `config.ts`。

## 七、注意事项与待人工确认事项

1. **`${CM_DOMAIN_*}` 运行时注入**：`.env.production` 用 `${CM_DOMAIN_MP}` / `${CM_DOMAIN_UPLOAD}` / `${CM_DOMAIN_IMAGE}` / `${CM_DOMAIN_RES}` 引用形式，依赖 dotenv-expand 在构建时展开。CI/k8s 部署时必须确保这些变量在对应环境被注入为正确值（base 是 `*-base.mallcoo.net`，生产需对应 customerId）。

2. **`VUE_APP_USERLOCAL` 扁平化为 `a/user`**：`user.mp.mallcoo.cn` 三级子域扁平化为 `${mpBase}/a/user`，按用户决策「扁平处理 a/user 这样」。**网关侧需配置 `/a/user` 路由**指向原 `user.mp` 用户中心服务，否则 prod 跳转 `${mpBase}/a/user/Member/UserList` 会 404。如网关侧未配置，需先与后端确认 `/a/user` 路由是否已就绪。

3. **`VUE_APP_LOGIN` 扁平化为 `a/passport`**：`passport.mp.mallcoo.cn` 三级子域扁平化为 `${mpBase}/a/passport`，网关侧需配置 `/a/passport` 路由（与其他已治理项目如 `crm3.a.mp`/`custom.mpm` 等一致，应为已就绪状态）。

4. **dev 代理路径未误派生**：`.env.development` 中 `VUE_APP_AUTH_API = '/authapi'` 是 devServer 代理路径（见 `vue.config.js:24-28` `^/authapi` proxy），非完整 URL，保留不动；prod 为 `/api` 相对路径，axios baseURL 直读 env。

5. **`.env.development.local` 保留但 bug 未修复**：`vue.config.js:19` `process.VUE_APP_PAGELOCAL` 少 `.env.` 是 bug，实际永远读 `undefined`，`isH=false` 时走 `process.env.VUE_APP_LOCAL` fallback。按用户决策保留文件不修复 bug，行为不变。如未来需启用 `isH=true` 调试 liteapp2 代理，需先修复 `process.VUE_APP_PAGELOCAL` → `process.env.VUE_APP_PAGELOCAL`。

6. **`.env.simulation` / `.env.staging` 未治理**：按用户决策不处理。两者都 `NODE_ENV=production`，simulation 指向 `mp-p`（预发布），staging 指向 `mp-t`（测试），域名不同保留双份。

7. **映射表环境差异**：`env_variable_mapping.md` 给的是 base 环境（customerId=57）的值，生产环境 customerId 不同，`CM_DOMAIN_*` 的值也不同。用 `${CM_DOMAIN_*}` 引用形式让部署侧按环境注入即可。

8. **`VUE_APP_LOCAL` 尾斜杠**：值保留尾斜杠（`https://${CM_DOMAIN_MP}/`），`config.local` 也保留尾斜杠给 `order.vue:167` 的 `${VLOCAL}Shop/List` 直接拼接（等价于 `${mpBase}/Shop/List`）；`config.mpBase` 去尾斜杠用于 `loginUrl`/`userUrl` 派生（`${mpBase}/a/passport`、`${mpBase}/a/user`）。

9. **`VUE_APP_PUBLIC_PATH` 仍读 env**：`vue.config.js:72` 构建期 `pPath` 注入 `process.env.VUE_APP_PUBLIC_PATH`，保留 env 变量。prod 替换为 `${CM_DOMAIN_RES}/mp/js/status.js`，构建期由 dotenv-expand 展开。

10. **`VUE_APP_PIC_ROOT` 仍读 env**：`utils/img.ts:15,20,38` 和 `vue.config.js:73` 构建期 favicon 直读 env，保留 env 变量。prod 替换为 `${CM_DOMAIN_IMAGE}`，dev 用 `i1-base.mallcoo.net` 字面值。

11. **`VUE_APP_UPLOAD_API` 仍读 env**：`api/upload.ts:4,13` axios baseURL 直读 env，保留 env 变量。prod 替换为 `${CM_DOMAIN_UPLOAD}`，dev 用 `upload3-base.mallcoo.net` 字面值。

12. **`VUE_APP_ISH` 保留**：`vue.config.js:5` 用于 `pathRewrite` 判断（`isH ? { '^/api/pay': '' } : {}`），dev 独立保留 `false`，prod 未声明（`isH` 在 prod 时为 `false` 走默认 `pathRewrite`）。

13. **git 提交按会话规则未执行**：未自行 commit / push / merge，需用户手动执行步骤 10 的 git 流程。
