# crm.client（元数据 CRM 前端）

> **硬性要求（2026-09-17 用户裁定）**：本仓库的前端开发任务，AI 代理一律使用 **Kimi K3 模型**执行；派给子代理时必须显式指定模型，禁止使用默认模型代写本仓代码。

## 项目简介

元数据 CRM 的 MP 后台前端站点（微前端子应用，模块名 `clyconfig`），挂载于 `paascrm.mallcoo.cn` 基座，部署路径 `/a/clyconfig`。覆盖两大板块：

- **配置层**（又称交付层）：客户方案配置、忠诚度计划配置（特征/数值体系/层级体系/权益/时机/授权绑定），对接后端 `/api/clyconfig`（appconfig-mp）
- **运营层**：客户运营与 360、数值账户、层级账户、权益的规则与记录查询，对接后端 `/api/clyops`（appopsconfig-mp）及流程触发口 `/mp/flow/trigger/API_*`（appops）

技术栈：Vue 3.5 + TypeScript（strict）+ Vite 5 + Element Plus + Pinia + unplugin 系（文件路由/自动导入）+ Module Federation（微前端）。

## 关联项目

- **后端仓库**：`../mc-mdcrm`（元数据 CRM 后端，Java 17 多模块）。前端 `docs/` 各知识库已与后端领域文档交叉核对：客户域→`../mc-mdcrm/mc-application-cly/docs/CUSTOMER_KNOWLEDGE_BASE.md`、数值账户→`VALUE_ACCOUNT_KNOWLEDGE_BASE.md`、层级→`TIER_KNOWLEDGE_BASE.md`、权益→`mc-cly-appopsconfig/docs/BENEFIT_DOMAIN_GUIDE.md`、客户方案版本化→`mc-cly-appconfig/docs/VERSION_MANAGEMENT_CUST.md`、忠诚度版本化→`VERSION_MANAGEMENT_LOYALTY.md`、标准接口契约→`mc-application-cly/docs/api/openapi.json`。契约冲突时以后端文档为准。

## 代码约定

- 组件一律 `<script setup lang="ts">`；样式 SCSS
- 请求统一走 `src/utils/request.ts` 封装（全局 loading、取消、重试、`{m,e,d:{bizCode}}` 嵌套响应契约）；禁止绕开封装直接用 axios
- API 定义集中在 `src/api/`，按板块分文件（`clyconfig`/`clyops` 两个前缀）
- 页面路由由 `src/pages/` 目录自动生成（unplugin-vue-router），`pages/**/components/` 不生成路由
- 注释、UI 文案一律中文
- 已知技术债（改动相关文件时顺手偿还，禁止恶化）：API 层无类型定义（大量 `any`）、超大组件（1800 行级）、跨文件复制粘贴（值类型字典/树加载三件套）、i18n 装而未用（UI 文案硬编码中文）。量化清单与偿还顺序见 `docs/TECH_DEBT_AUDIT.md`

## 验证章节

- 本地开发：`npm run dev`（Vite，端口 8888；依赖公司私仓 `repo.mallcoo.cn`，本机无私仓凭据时 `npm install` 会 401——需在 VPN/内网环境或有凭据时安装）
- 构建：`npm run build`（含 vue-tsc 类型检查）；`npm run build:product` / `build:test` 不带类型检查
- 代码检查：`npx eslint src`；样式：`npm run lint:style`
- **eslint 存量报错用增量口径验收（2026-09-21 实踩）**：部分大文件（如 `src/pages/operation/account/change/list.vue`）HEAD 上就挂着数百个存量 prettier 缩进报错。验收标准定为「改动行零新增报错」：先 `git show HEAD:<文件>` 存临时副本同目录跑 eslint 取基线数，再与当前文件对比。**禁止**对这类文件跑 `eslint --fix` 全文件修存量——会把整个文件重格式化、diff 爆炸且与并行会话冲突；lint-staged 的 `--fix` 只作用于提交暂存文件，不构成全绿要求
- 后端联调：默认连本地后端（见「本地常驻开发环境」）；`.env.development.local` 未配置时回退测试环境网关（`.env.development` 的 `VITE_API_BASE_URL`），登录态依赖 `paascrm.mallcoo.cn` 统一登录
- 注意：本地 `DEV` 模式下路由守卫跳过登录校验（`router/index.ts` 的 `isDev` 分支）

## 本地常驻开发环境（必须保持可用）

用户随时会在本地页面上做手工测试与验证，本地前端与本地后端必须长期保持启动；发现未运行直接拉起，无需询问。重启属于执行类操作，直接做完汇报。

- **前端常驻**：dev server 端口 8888（`npm run dev`，热更新即最新代码），后台运行：`nohup npm run dev > .dev-server.log 2>&1 &`。会话开始时确认 `lsof -iTCP:8888 -sTCP:LISTEN` 存活，崩溃即重启；改动 `vite.config.ts` / `.env*` 后须重启才生效，重启后再次确认存活。
- **本地后端连接（默认）**：`.env.development.local`（不进 git，本机专属）声明 `VITE_API_CLYCONFIG_BASE_URL=http://127.0.0.1:8080`、`VITE_API_CLYOPS_BASE_URL=http://127.0.0.1:8085`，`vite.config.ts` 代理把 `/api/clyconfig`、`/api/clyops` 分别转发到本地 appconfig-mp（8080）/ appopsconfig-mp（8085）**并剥掉前缀**（rewrite 必须保留：两个后端服务根路径均无 `/api/cly*` 前缀，前缀是测试网关层加的；丢了 rewrite 会 404，带登录态时才暴露，未登录被 auth 拦截器以 m=1002 遮蔽不易发现）；其余 `/api`（登录 pmsn、mpres 等）仍走 `VITE_API_BASE_URL` 测试环境网关。前端同事无此文件，自动回退测试环境，互不影响。
- **后端服务管理**：后端服务归 `../mc-mdcrm/scripts/service.sh` 统一管理（`start/stop/restart/status <appconfig-mp|appopsconfig-mp>`），不要手动 kill 或裸 `mvn spring-boot:run`。收工前确认 8080/8085 存活（`lsof -nP -iTCP:8080 -sTCP:LISTEN`），挂了按别名 `restart`。
- **验证口径**：页面验证一律走 `http://localhost:8888/`（DEV 模式跳过登录校验），本地改动不要让用户去测试环境站点验证。
  - **已知坑（2026-09-09）**：本地页的基座布局（mp-layout）代码从 paascrm 代理加载，**基座层自带登录检查，跟本仓路由守卫的 DEV 跳过无关**——无基座登录态时仍会 303 到 `/a/passport/login`。此时可在测试环真机上验证（登录态可复用），或先在 paascrm 表单登录再访问本地页（playwright-cli 浏览器 **每次 open 都会丢 cookie**，需重走登录表单）。
  - **根因已查明（2026-09-25，agent-browser 网络追踪取证）**：本仓 `VITE_LOGIN_URL` 是 `https://paascrm.mallcoo.cn/a/passport/login` 绝对地址，本仓代码（路由守卫/请求拦截器）的登录跳转只会去真机站；观察到的 `http://localhost:8888/a/passport/login` 相对跳转只能来自基座 mp-layout 自己的登录检查。该路径在 vite base `/a/clyconfig` 之外 → vite 返回「public base URL」提示页 → 提示页建议链接指回 `/a/clyconfig/a/passport/login` → SPA 加载后基座再次跳转、`callbackUrl` 层层嵌套，构成死循环（且全程无 console 报错，只能看网络请求序列识别）。修复方向尚未验证：本地给 `/a/passport` 加 paascrm 代理，或让基座检查跳过本地 origin。
  - **重活**：测试环真机验证路径已验证可行：热部署（`scripts/hot-deploy.sh`）+ 测试账号登录 paascrm 直开页面；「查看接口」`type=view` 是纯读路径。
  - **已验证的本地页验收方法（2026-09-10）**：基座登录检查其实只认 `mp_session` + `login_param` 两枚 Cookie（后端本地 8085 同样校验）。用 `../mc-mdcrm/scripts/mp-login.sh` 拿 `mp_session`，再从登录响应头取 `login_param`，两枚都注入 agent-browser（localhost:8888 与 paascrm.mallcoo.cn 两个域都要）后直接开本地页即可完整验收：页面不跳登录、本地后端返回真实数据。坑：`agent-browser cookies set <名> <值>` 只传值，不要把 `名=值` 整串当值传（会静默拼成双层等号，登录态不生效）。

## 部署与发布

- 本仓在发布平台（中台 midend）注册为两个 Vue 项目（同一 git 仓库）：平台 ID 4443（域名 `paascrm.mallcoo.cn`）与平台 ID 8248（域名 `paascrm-base.mallcoo.net`），部署路径均为 `/a/clyconfig`，测试分支 `develop`。本机 mcd 别名：`clyconfig-web`（4443）、`clyconfig-web-base`（8248）。
- **「正式环境」是假的（机主 2026-09-04 明确）**：该项目从未真实发布上线，环境可随意折腾，作为给测试/产品验证的预览环境使用；发布失败、反复重提、直改容器内文件均无真实用户影响。
- **默认收尾动作（机主 2026-09-15 升级为硬性要求）**：改动用户可见行为且本地验收通过后，**必须走平台正式发布**（`mcd batch deploy clyconfig-web --env product --yes --wait` + `clyconfig-web-base` 同发）才算交付完成，热部署只作为发布前预览/临时验证手段，**不能替代正式发布**（机主 2026-09-15 明确：「正式发布是一定要做的」）。热部署会被平台重发/机器重启回滚，不进平台的改动对环境不是永久生效。
- **热部署（分钟级，验证过全链路）**：`npm run build:product && scripts/hot-deploy.sh`——本地构建→单 tar 包经 `mckube pod cp` 上传→容器内原子替换 `/mnt/myapp`→线上验证；`--check` 只对账不落盘，`--target all` 同发 paascrm+基准版。**两环境必须分别构建（2026-09-14 实踩基准版白屏）**：Vite 构建把 `VITE_API_BASE_URL`/`VITE_MF_BASE_REMOTE`/`VITE_MPRES_MANIFEST` 烤进 bundle，paascrm 产物发到基准版后页面跨域拉测试环境的 `/a/mf/mf-manifest.json`（该路径无 CORS 放行）→ 页面白屏；基准版必须用 `build:base`（`.env.base`，全指向 `paascrm-base.mallcoo.net`），脚本已按目标分别构建**并产物-目标硬校验（banner域名不匹配直接拒发，任何手工预构建路径都拦）**，禁止共享产物。**平台发布路径（8248）的构建命令不在仓库查得见（共享 Jenkins Vue 流程），一旦平台重发 8248 后须点开基准版页面验收，发现白屏立即 `npm run build:base && scripts/hot-deploy.sh --target base` 恢复**——镜像内容由平台构建决定，机器重启会回滚热部署。已知坑见脚本头部注释（cp 在 nginx 镜像容器上必报 30s 超时但数据完整，脚本以 MD5 对账为准并自动清理泄漏的交互 shell）。
- 中台项目被发布平台拒绝发测试环境（mcd 实测）：发布/验证路径就是 `mcd batch deploy clyconfig-web --env product --yes --wait`（或 -base 别名），分钟级。
- 快速验证路径（秒级，不经发布平台）：本地 `npm run dev`（host 0.0.0.0、CORS 已放行、dev 跳过登录）供同网段测试/产品直访 `http://<开发机IP>:8888/a/clyconfig/`，热更新秒级；远程人员需隧道（免登录后台暴露公网有安全风险，须评估后使用）。

### 验收与调试技巧（2026-09-17 发放规则缺陷验证沉淀）

- **发布后必须线上真机 E2E（2026-09-23 用户裁定，硬性）**：用户可见行为改动正式发布后，必须在部署环境真实页面走一遍用户路径才算验收完成——本机 dev 页验收 + 「线上产物特征串核查」**不算**端到端验收（产物核查只能说明新代码已上线）。配方：用 `../mc-mdcrm/scripts/mp-login.sh` 同款方式 curl 登录接口拿响应头里的 `mp_session` 和 `login_param` 两枚 Cookie（脚本本身只输出 mp_session，需自己抓登录响应头），`agent-browser cookies set <名> <值> --url https://paascrm.mallcoo.cn` 注入两枚后直接开真实页面走流程。基准版 UI 路径打不通，基准版可退守产物特征串核查。
- **本地 dev 页面要真实登录态**：业务接口走 `/api` 同源代理到 paascrm.mallcoo.cn，`mp_session` 对 JS 不可见（`agent-browser cookies` / HAR 均取不到）；用 `playwright-cli`（有 `cookie-list/cookie-get`）登录线上登录页后取出值，再 `agent-browser cookies set mp_session <v> --url http://localhost:8888` 注入即可调通。mp-base 登录页默认在「手机验证码登录」页签，需先切「账号登录」。
- **查不到他人数据是数据权限不是页面 bug**：配置了行列权限后，他人账号创建的规则对本账号 `getById` 返回 `bizCode=1, data=null`（静默过滤不报错），页面主体空白属正常。模拟回显要用 `agent-browser network route "**/valueGrantConfig/getById" --body <嵌套{m,e,d:{bizCode,msg,data}}>` 拦详情接口，**且时机列表 `/loyaltyTrigger/getTriggerInfoByAccount` 必须一并拦**——该列表为空时 ruleTiming 不发出初始化事件、规则详情区整体不挂载（无任何报错、只是不渲染）。
- **基准版 UI 验收受阻的替代法**：mp-base 登录成功拿 `mp_session`，但打开 paascrm-base 页面时基座拿它调 mp-base 接口（跨 origin 未携带凭据）收到 `m:1002` 后清 cookie 跳回登录页，目前 UI 路径打不通（curl 手工带 cookie 直调接口是通的）。此时改走**线上产物内容直验**：生产构建把模板里的中文转成 unicode 转义（grep 中文恒不中），改搜代码特征串（如 `Number.isFinite(`）分别比对本机 `dist/js/` 与线上 chunk；页面主 chunk 是入口 HTML 引用的 `js/index-*.js`（约 1MB），配 `curl -I` 的 `last-modified` 核实新构建已上线。
- **vite dev 变换缓存滞后**：`git stash pop` 或并行会话改文件后，dev server 可能继续给浏览器发旧 `?t=` 编号的陈旧字节码（curl 模块 URL 内容与磁盘文件不符即为证据）；`touch` 该文件触发 HMR 失效或整页重载。

## 文档导航

> 以下文档在涉及对应领域的开发、评审或排查时先读取。

- `docs/CUST_PROGRAM_KNOWLEDGE_BASE.md`：客户方案的创建、编辑、发布、版本化、业务适用范围（配置层）。
- `docs/LOYALTY_PROGRAM_KNOWLEDGE_BASE.md`：忠诚度计划各 Tab（主特征/数值体系/层级体系/权益挂载/时机/授权绑定/分层方式）的配置与保存联动（配置层）。
- `docs/TC-业务适用范围类型回显.md`：**给测试同事的 E2E 用例**——客户方案/忠诚度计划编辑页四类业务适用范围（集团/项目组/业务池/单项目）创建后重开页的回显核对；凡改动「选择业务适用范围」组件、表单初始化回填逻辑、新增范围类型时必跑。
- `docs/CUSTOMER_OPERATION_KNOWLEDGE_BASE.md`：运营侧客户列表、客户 360 详情、冻结/解冻/注销/换号/资料变更操作（运营层，流程触发口 API_customer_*）。
- `docs/VALUE_ACCOUNT_OPERATION_KNOWLEDGE_BASE.md`：数值账户配置、发放规则（含积分多步配置）、到期/余额顺延规则、手动调整、变动流水查询（运营层）；**排查发放规则编辑页回显丢失、区块白屏等问题也读它**（§6 隐性约束含 2026-09-09 两条踩坑教训）。
- `docs/TIER_OPERATION_KNOWLEDGE_BASE.md`：层级体系设置、等级列表、升降级/保级规则、保级进度、变更记录（运营层）。
- `docs/EQUITY_OPERATION_KNOWLEDGE_BASE.md`：权益列表与使用/分发/配额规则配置（运营层）。
- `docs/REQUEST_AUTH_GUIDE.md`：请求封装扩展配置（loading/取消/重试/returnOrg）、登录态与统一登录跳转、权限加载、路由守卫、全局缓存 store、**本地浏览器验收配方**（本地 dev 冒烟前必读：路径前缀、登录顺序、Cookie `path=/`、基座 1002 重定向机理）。
- `docs/URL_DEEPLINK_CONTRACT.md`：URL 直连（Deep Link）参数契约——用户中心等外部系统用 URL 参数直接打开指定体系/计划/页签的唯一权威源（通用参数表、逐页面参数矩阵、优先级与回退规则）。改 `src/utils/routeParams.ts`、接入新页面直连能力或变更参数名前必读；与本功能相关的页面变更须同步更新该文档。
- `docs/TECH_DEBT_AUDIT.md`：全仓技术债量化审计（API 类型缺失、重复代码 9 组模式、超大组件、死依赖/死文件、安全项）与偿还路线图。做架构优化、重构、评审或修改相关文件前必读。
- `docs/COMMON_COMPONENTS_GUIDE.md`：条件过滤器、时间 DSL、公式、分页、上传、多语言输入组件的用法、后端 DSL 契约与改动踩坑清单。改 `src/components/` 下这些通用组件（含排查条件值丢失、DSL 结构错）前必读；**排查或改动上传功能（含上传报「用户token错误或已过期」code 320）也必读**（§4.5 鉴权契约）。
- `docs/MICRO_FRONTEND_GUIDE.md`：模块联邦配置、基座联调、mp-layout 注入、环境变量、启动与构建命令差异。**页面白屏/启动卡住/无报错不挂载时必读**（§8-K8：mp-layout 超时被静默吞的白屏诊断三步法与 mpres 清单排查口径）。
## 领域地图（doc-init）

<!-- 覆盖度复核基线：2026-09-04 · 源码指纹 扫描 211 文件 / TypeScript 41 · JavaScript 2 · 0 子模块 · 基线提交 f5932aa -->

| 领域 | 入口锚点 |
|------|---------|
| 客户方案配置 | src/pages/plan/customer/ |
| 忠诚度计划配置 | src/pages/plan/loyalty/ |
| 客户运营与 360 | src/pages/operation/customer/ |
| 数值账户运营 | src/pages/operation/account/ |
| 层级账户运营 | src/pages/operation/level/ |
| 权益运营 | src/pages/operation/equity/ |
| 请求与登录鉴权机制 | src/utils/ 、 src/plugin/ 、 src/router/ |
| 通用业务组件机制 | src/components/ |
| 微前端集成与启动 | vite.config.ts/ 、 eslint.config.js/ 、 postcss.config.js/ 、 module-federation.config.ts/ |
