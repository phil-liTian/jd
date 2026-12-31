# 西岸中寰商户推荐菜管理：全栈实施设计

## 0. 状态、范围与证据

分析及实施日期：2026-09-22。用户已授权后端、MP 前端和 C 端接口开发。以下记录确认的设计；实际实现、测试证据与未验证环境项见 [implementation.md](implementation.md)。

| 仓库 | 本次核对基线 | 状态 |
|---|---|---|
| `/Users/qianbingshun.1/Documents/workspace/codeRep/mc-custom` | `6eebae2016df8adcaf36fe765b8af23565bde888` | 已从本地 master 创建 `feature_zhonghua_qbs`；创建时本地 master 与缓存 origin/master 相同；未 fetch，未声称远端最新 |
| `/Users/qianbingshun.1/Documents/workspace/frontCodeRep/mp.custom` | `879ee0ef75f8b0adb18751ba7cd51e12a4c6796e` | 已从本地 master 创建 `feature_zhonghua_qbs` 并实施；未 fetch |

`custom-req` 技能路由核对结果如下。知识库未覆盖，以下方案依据用户提供需求及仓库静态分析形成，不属于知识案例验证通过的处理流程。

| 业务名称 | 强匹配条件 | 强匹配命中 | 辅助匹配命中 | 排除条件命中 | 路由结论 |
|---|---|---|---|---|---|
| SM扫码积分 | SM扫码积分、酷酷猫扫码小票等 | 否 | 否 | 未进入精确索引匹配 | 排除 |
| 派样机第三方CRM | 派样机CRM、第三方CRM等 | 否 | 否 | 未进入精确索引匹配 | 排除 |
| 商户推荐菜 | 路由总表未覆盖 | 无可用条件 | 不适用 | 不适用 | 无匹配，停止知识库流程，按用户授权进行仓库设计 |

技能参考：`/Users/qianbingshun.1/.agents/skills/custom-req/references/路由总表.md`。项目 `.custom-req/config.md` 不存在，本次未初始化或改动技能知识库。

### 已核对的复用点

以下 B、F 分别指上表后端、前端仓库。路径均相对仓库根目录。

| 证据 | 已存在的能力 | 本次用法 / 限制 |
|---|---|---|
| B `source/mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/ZHongHuanController.java:27` | MP 路由 `/ZHongHuan/`，方法级 CheckPermission | 原类增加推荐菜方法；保留历史大小写 |
| B `source/mc-custom-host-api/src/main/java/com/jd/mallcoo/custom/host/open/web/controller/ZhongHuanController.java:28` | C 端路由 `/ZhongHuan` | 增加独立查询方法；不照搬停车功能强制登录需求 |
| B `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/ZHongHuanService.java:45` | 现有中环 MP 服务、默认审计字段、BizResult 包装 | 扩展本服务；不重建中环入口 |
| B `source/mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/custom/ZhongHuanService.java:83` | 现有 C 端服务 | 使用 C 端自己的 Repository，不能依赖 mpcore |
| B `source/mc-custom-pojo/src/main/java/com/jd/mallcoo/custom/pojo/mongo/base/BaseMallIdEntity.java`、`BaseEntity.java` | MallID、数值 ID、创建/修改人、时间、IsDel | 共用 POJO，不增加另一套删除状态 |
| B `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/repository/mongo/BaseRepository.java:207` | getPage、逻辑删除过滤、默认 ID 倒序、Pager | 复用公开分页 API；Service 不取得内部 mongoTemplate |
| B `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/client/mall/MallClient.java:25` | GetShopInfo、GetShopListByIDs | 保存时经公共商户 API 核实商场归属和商户名称 |
| B `source/mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/BaseController.java:37` | getResult 包装结果 | 此方法内 validate 调用已注释，新增服务必须显式校验，不能认为继承请求类已自动生效 |
| B `source/mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/ServiceBase.java:306` | public formatImgUrl | C 端生成图片完整 URL，避免再次实现路径转换 |
| F `src/api/zhonghuan-api.js`、`src/router/modules/zhonghuan.js` | 中环 API/路由已接入主路由 | 在模块内扩展，不再修改主路由导入 |
| F `src/components/selectShop/indexV2.vue` | value 对象、id/name、change(id, value)，可清空、搜索单选 | 推荐复用；不是已证实的 /Mall/Comment 同款，已有尚嘉使用实例 |
| F `src/api/shjl-api.js:101` | GetShops → `VUE_APP_Taikooli + /Shop/GetShops` | 数据源在另一服务，不能误认 mc-custom Java 自带该接口；需要环境联调 |
| F `src/utils/img.js:156`、`src/api/upload.js:24` | uploadSuccess → validImg → UpLoad，返回 path；formatImgUrl 展示 | 复用公开函数；validImg 默认允许 GIF，且组件 accept 不是强校验 |
| F `src/components/Pagination/index.vue` | 页码、条数、total，默认条数 20、可选 10/15/20/30/50 | 直接复用，无需新增分页组件 |
| F `src/utils/request_fn.js:91` | POST 默认方式、MallID 自动补充、m/e 成败包装 | 显式处理 m !== 1；业务失败仍 resolve，不能只写 catch |
| F `src/utils/permission.js`、`src/store/modules/user.js:119`、`docs/permission.md` | checkPermission 按 Name 判断，权限列表筛 SiteID=76 | 新按钮统一绑定 ShopRecommendedDishes；平台授权需核对 |

没有在两个仓库源码中搜到 `ShopRecommendedDishes` 或现成推荐菜实现。四张原型中：列表最终版增加商户 ID 列；新增页展示添加/删除菜品行、上移/下移、图片 `<5MB`；选择框提示输入大于 1 字符。用户已确认汇总正文与原型要求，图片约束为 172×198、PNG/JPG、小于5MB。

## 1. 列表查询

### 页面与交互

新增列表页 `src/views/custom/zhonghuan/shopRecommendedDishes/list.vue`，建议路由 `/a/custom/zhonghuan/shopRecommendedDishes/list`。

列表一行表示一个商户的整组推荐菜。统一关键词搜索：纯数字同时参与 shopId 精确匹配和名称匹配；其他字符匹配 shopName 或任意 dishes.name；组合条件为 OR，外层始终限制 MallID 与未删除。使用转义后的文本包含查询，不把输入当正则表达式。这个搜索交互已由用户确认。

显示列：shopId、shopName、按数组顺序排列的菜名、编辑/删除。单个菜名命中搜索后，仍展示该商户全部菜名。默认 ID 倒序；查询和重置回到第 1 页，重置清除 keyword，保留用户选择的 pageSize。分页复用 Pagination 默认 20 条和已有可选条数，不自行增加后台页大小上限。

### MP 接口

以下新接口全部 POST，统一在 `/ZHongHuan/ShopRecommendedDishes` 下；每个方法添加 `@CheckPermission(PermissionList.SHOP_RECOMMENDED_DISHES)`。常量值就是 `ShopRecommendedDishes`。

| 后缀 | JSON 入参 | BizResult 业务数据 | Service 方法 |
|---|---|---|---|
| `/GetPageList` | `MallID`, `keyword?`, `pageIndex`, `pageSize` | `Pager<ZhongHuanShopRecommendedDishesDto>` | `getShopRecommendedDishesPageList` |
| `/GetDetail` | `MallID`, `Id` | 配置 DTO | `getShopRecommendedDishesDetail` |
| `/CheckShop` | `MallID`, `shopId` | boolean，true 表示已配置 | `checkShopRecommendedDishes` |
| `/Save` | `MallID`, `id?`, `shopId`, `dishes` | 保存后的配置 DTO | `saveShopRecommendedDishes` |
| `/Delete` | `MallID`, `Id` | boolean | `deleteShopRecommendedDishes` |

契约显式约定：MallID 保留公共协议大写，新增业务字段用 lowerCamelCase；详情/删除复用 BaseIdRequest，其既有 JSON 字段是 `Id`（大写 I），前端将行数据 id 映射为请求 Id，不修改公共契约。DTO 若使用 JsonProperty，保持与表中一致。Save 新增请求不传 id（请求 DTO 使用可空 Long 保留未传状态），落库后生成 id；编辑请求传正数 id，0或负数不作为新增标记；详情/删除的 Id 必须为正数。pageIndex/pageSize 均从 1 起。Controller 直接返回一次 BizResult。已通过序列化单元测试和现有中环页面核对：BizResult 为 `{bizCode,msg,data}`，网关再包装 `{m,e,d}`，前端检查 `m===1` 和 `d.bizCode===1`，从 `d.data` 读取业务数据。实际网关报文仍需环境联调。

Pager 业务数据为 `{pageIndex,pageSize,totalCount,data:[...]}`。配置 DTO 为 `{id,shopId,shopName,dishes:[{name,imagePath}]}`；列表与详情共用这一小型 DTO，不另建仅为字段差异服务的分组类型。保存不接受可信 shopName，由公共商户接口取得。

示例 Save 请求（示例 ID 不是目标环境真实参数）：

```json
{"MallID":10001,"shopId":20001,"dishes":[{"name":"清蒸鱼","imagePath":"sp_mall/example/dish.png"}]}
```

## 2. 新增与编辑

### 存储

建议新集合 `ZhHShopRecommendedDishes`，沿用中环 Mongo 命名风格。一份商户配置一个文档，整组菜品一个有序数组；无需菜品子表、菜品 ID 或额外 sort 字段。数值主键和审计字段沿用 BaseMallIdEntity，不重建序列服务。

| Java/JSON 业务字段 | Mongo 字段 | 类型与来源 |
|---|---|---|
| id | `_id` | 继承的 long，自增基础能力 |
| MallID / 实体 mallid | `MallID` | long，当前授权商场 |
| shopId | `ShopID` | long，所选商户 |
| shopName | `ShopName` | String，服务端查询得到的保存时名称快照（Q5） |
| dishes | `Dishes` | 数组，顺序即展示顺序 |
| dishes[].name | `Name` | String，菜名 |
| dishes[].imagePath | `ImagePath` | String，上传服务返回的持久路径 |
| 继承审计字段 | `CreatorID/Creator/CreateTime/UpdatorID/Updator/UpdateTime/IsDel` | 沿用基础实体与 defaualVal；新建显式 IsDel=false |

建议对 `{MallID:1,ShopID:1}` 建 **IsDel=false 的部分唯一索引**，名称 `uk_mall_shop_active`。它直接落实“一商户只能配置一次”，并允许软删除后重新新增；不使用包含布尔 IsDel 的普通三字段唯一索引，否则第二次删除重建可能冲突。预查改善提示，最终 insert 的唯一约束处理并发新增，捕获 DuplicateKeyException 后返回相同重复提示。索引建立属于部署准备，不是本次已执行；需在目标 Mongo 环境验证部分索引可用并确认落地，不能只声明注解就当作已建索引。

本阶段拟交付一个索引说明/脚本文件，包含集合、索引键、partialFilterExpression `{IsDel:false}` 与执行后核对命令。不修改公共 Mongo 配置。若环境不支持部分索引，该部分重新确认；保存锁仍按后续已确认方案实施。

### 商户选择（Q1）

本轮在 mp.custom 内比较了以下候选，推荐复用 `src/components/selectShop/indexV2.vue`，不再要求用户查找组件。它与需求同为可搜索下拉单选，但未能证明是 `/Mall/Comment` 同款，也没有原型“输入大于1个字符”的门槛。当前复用方案保留现有组件搜索行为，不为外观提示另加字符门槛。用户已确认选择后查重拒绝的交互，并明确要求最终保存再做后端校验。

| 候选 | 静态核对结果 | 选择结论 |
|---|---|---|
| `src/components/selectShop/indexV2.vue` | el-select 单选，filterable/clearable，选项标签 name【id】，value 对象与 change(id,value)；GetShops 全量加载后本地过滤 | 推荐，接口简单；`src/views/custom/shangjia/PhotoPointConfig.vue:56` 已在编辑表单使用 |
| `src/components/selectShop/indexV3.vue` | 分组弹窗，搜索和选项按钮；按钮点击会取消其他项，搜索选择没有同样的取消逻辑 | 与下拉单选目标不同，不选 |
| `src/components/multiple_dialog/SelectShop.vue`、`SelectShopV2.vue` | value 为数组，包装 multiple_select，没有公开单选参数 | 不为本需求改造多选组件 |
| `src/views/ifsReceipt/components/Condition/components/MASelectShop/ShopBox.vue` | multiple=false 可单选，按业态分组，显式 mallId，公开 getSelectData；属于小票条件目录，页面体量和依赖较多 | 可用但不适合简单下拉表单 |
| `src/views/custom/ifs/homepage/HomeConfig.vue:1372` | 页面内 remote 搜索调用 SearchShop，携带 ShopType=activeStep；不是可直接引入组件 | 不复制 IFS 专用页面逻辑 |

页面使用推荐组件的 value 对象和 change 事件，选择后调用 CheckShop；true 时显示“此商户已有推荐菜配置”、将页面绑定对象重置为空并禁用保存，false 时允许继续。查询中或失败时不放行保存，失败提示重试。组件没有已配置项 disabled 接口，故设计为“选择后立即拒绝”，不是事先隐藏商户。若要求下拉结果本身不可点，需要另行评审最小改动，不能声称现有组件已经支持。

组件在清空分支直接赋值 this.value={}，页面仍根据 change 的 id 是否为空主动重置绑定对象。新增模式挂载选择组件；编辑模式仅展示保存的商户名称与 ID，不挂载可编辑选择控件。组件数据加载没有向父页公开 error/loading 事件，尚未在线验证响应结构 `response.data.data`；实施联调需在 MallID=10008 验证商户返回、名称/ID 搜索及清空，若发生接口结构问题，先说明具体修正范围，不默认修改公共组件。

CheckShop 请求返回时对比当前选择的 shopId，过期结果不覆盖新选择；清空时同步清空页面选中值，避免旧 id 隐藏残留。不为查重新增全商场已配置 ID 下载接口。保存必须由后端独立查重，不能依赖前端或选择阶段的结果。按 MallID、ShopID、IsDel=false 查询有效配置；新增发现任何有效配置即拒绝，编辑只排除当前 id。重复统一提示“此商户已有推荐菜配置”。

### 菜品表单与上传

新增 `src/views/custom/zhonghuan/shopRecommendedDishes/edit.vue`，共用新增/编辑页面，通过路由 query.id 区分模式。新增默认一空行；编辑 GetDetail 回显并固定商户，不能更换。

每行 name、imagePath；增加行、移除行、上移/下移仅改内存中的 dishes 数组，首/尾移动按钮禁用。Vue 行使用仅在页面内生成的稳定 key，上传期间禁止该行移除及移动；不持久化 key，不引入拖拽组件。最后一行移除后不能保存，要求至少一道完整菜。每商户最多 10 道；第 10 道添加后禁用添加按钮，删除一行后恢复；后端同步检查 dishes 数量在 1—10 之间。

上传采用页面 `el-upload` 的 http-request，调用既有公开 `uploadSuccess`，不调用组件内部方法、不改共享 validImg。调用前检查图片格式为 PNG/JPEG，JPG/JPEG 作为同一图片格式处理，不添加额外业务格式限制。将 `{width:172,height:198}` 传入以复用尺寸校验；图片大小依据原型“小于5MB”，按项目现有大小计算习惯执行 `file.size < 5*1024*1024`（等于5MB不通过）。不把图片 display width 当原图校验，也不使用上传时自动裁剪改变原始素材。

上传成功后写入 res.path，预览调用 formatImgUrl；图片提示使用正文文案，旁边补充“小于5MB”。替换图片先保留旧值，失败不覆盖；新增上传失败保持必填错误。页面维护正在上传标记并禁用保存，避免旧路径在上传未完成时被提交。对不可解码图片在页面文件预检中监听 Image.onerror 并给出错误，调用公开工具前处理；不借此重构公共工具。后端验证 imagePath 非空及允许的扩展名，不从 URL 下载图片验证尺寸。本设计的尺寸真实性由上传前校验负责；通用上传服务是否提供额外校验本次未验证，不能宣称服务端已验真。

### 保存执行顺序

1. MP 框架检查登录及权限；Service 显式验证 MallID、id、shopId 和 1—10 道菜品数组。不要依赖 BaseController 中已注释的 validate。
2. 对每行去除名称首尾空白，按常规字符串长度检查不超过15、必填和图片扩展名（前端 String.length，后端 String.length；不做中文算2或字形分割）；任何失败整单不落库。
3. 获取下述 Redis 保存锁；编辑先按 id+MallID+IsDel=false 读取并检查目标及商户未变；新增初始化待保存对象。随后执行锁内最终查重。
4. 保存查重：按 MallID、ShopID、IsDel=false 查询，编辑排除当前 id；存在其他有效配置即拒绝。新增请求无 id，查到有效配置就拒绝，不能自动转为更新；无重复时经 MallClient.GetShopInfo 核实响应成功、商场及商户一致、名称非空，使用服务端名称快照。商户服务失败终止，不用前端名称兜底。新建初始化审计字段并 insert，复用现有持久化能力生成 id，唯一冲突同样拒绝。
5. 编辑：按 `_id+MallID+IsDel=false` 查询目标；不存在时报“配置不存在或已删除”，不转为新增。校验 shopId 未变。一次文档 update 替换 Dishes 与服务端 ShopName，保留创建字段，刷新修改字段；条件更新匹配数为 0 时报告记录已失效，不能 upsert 恢复删除记录。
6. 在 finally 中按下述规则释放保存锁，再返回保存后的 DTO；前端仅在 m===1 时提示成功、返回列表并刷新；业务失败和网络失败保留表单，取消 loading。超时后不声称已失败落库，用户重试时由查重给出实际结果。

### 保存接口 Redis 分布式锁（已要求，具体参数为实施设计）

新增与编辑都使用相同锁键 `custom:zhonghuan:shopRecommendedDishes:save:{MallID}:{shopId}`，不同商户互不阻塞。参数和菜品内容基础校验后获取锁；在锁内执行商户查询、重新读取目标配置、最终查重及写入，finally 释放当前线程持有的锁。不把锁持有到页面编辑结束，也不把锁放在图片上传流程。

复用 mpcore 已有 RedissonClient 公共 API；本地证据为 `source/mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/BAHQOwnerService.java:91`（注入）、`:466`（getLock/tryLock）、`:556`（finally 中检查当前线程再 unlock）。不跨层引用 core 的 Redisson 配置，不新增一套 Redis 连接。

拟使用 `tryLock(0, TimeUnit.SECONDS)`：不等待排队，未获取时返回“此商户推荐菜正在保存，请稍后重试”，保留表单，不自动重试提交。使用无显式 leaseTime 的重载，沿用客户端续期配置；实现前核对仓库实际依赖版本和运行配置，并测试耗时保存期间锁仍有效。Redis 故障或中断时拒绝进入写入，中断恢复线程标记。仅获取成功且仍由当前线程持有时 unlock；释放异常记录日志，不能将已完成的数据写入描述为已回滚。

新增最终查重仍在锁内，数据库唯一索引保留原方案作用；锁冲突提示和业务重复提示区分。删除不扩大为新增锁改造，仍按 MallID/id/IsDel 条件更新；编辑保存不得 upsert 已删除记录。Redis 锁运行时行为尚未验证。

参考：Redisson 官方《Locks and synchronizers》（本轮核对），用于确认公共 RLock、续期与所有者解锁语义；实际项目版本能力仍以依赖和联调为准。

### 新增与编辑判定（已确认）

新增请求不传 id，编辑请求携带已有 id。前端新增组装提交对象时省略 id，不发送 id=0；后端 SaveRequest 使用 Long id，未传时为 null，不用 primitive long 的默认0混淆新增和编辑。新增在锁内先按 MallID+ShopID+IsDel=false 查询，有有效配置即拒绝，不接受前端先前的查重结果作为依据；无记录才 insert 并生成 id。编辑按 id+MallID 找目标并校验 shopId，不存在或已删除时拒绝，不使用 upsert。

用户明确不需要 version；实体、DTO、请求、前端和数据库更新条件均不增加版本字段。Redis 锁负责保存请求互斥，新增查重负责拒绝重复创建，不宣称其能识别旧编辑页面；不额外实现旧页面版本冲突拒绝。本项已确认，不再保留版本方案或待确认任务。

已实施保存锁和业务代码，未连接或修改外部数据库。

## 3. 删除

列表点击删除后弹出确认框，带商户名称和“删除该商户全部推荐菜”的明确含义。取消不发请求；确认调用 Delete。

后端按 `_id+MallID+IsDel=false` 条件设置 IsDel=true、修改审计字段，成功返回 true；未命中返回“配置不存在或已删除”。不得按 id 单独删除。删除不清理共享图片文件、不新增回收站。C 端查询随即不返回该组菜。

前端成功后保留当前搜索重新查询；若删除导致当前页超过末页，则回退到有效末页再查询。失败保持列表并提示。编辑表单内移除菜品行不调用此接口、不即时删数据库，取消编辑不会改变配置。

## 4. 权限和商场上下文

已确认测试商场 MallID=10008，生产 ID 暂未提供。核对前后端中环停车模块，以及 XAJRCService 的 custom.ZhongHuan 消息发送线索，均从请求或当前商场上下文获取 MallID，没有找到可确认的固定中环 ID。测试参数只用于测试，不固化为生产配置或代码常量。

PermissionList 新增 `SHOP_RECOMMENDED_DISHES = "ShopRecommendedDishes"`。五个 MP 方法全部加对应注解。前端新增、编辑、保存、删除按钮使用 `checkPermission('ShopRecommendedDishes')`，无权限时不请求业务数据并展示无权限提示，直达 URL 也由后端注解兜底；不改全局路由权限实现。

前端请求沿用 request，MallID 来自当前商场。现有接口包装只负责补值，不能代替服务端授权。所有 Repository 方法显式带 MallID；未来权限联调必须覆盖伪造其他商场 MallID，验证现有 MP 认证框架是否拒绝。若平台授权边界不足，先报告缺口并确认方案，不临时自建权限框架。

菜单路由在 `src/router/modules/zhonghuan.js` 增加一个独立 Layout 分组，包含 list/edit；编辑页面不单独增加平台菜单。现有主路由已导入此模块。权限点已存在不等于菜单链接已配置，未来发布时核对目标商场菜单链接、SiteID=76 权限返回与 code；不硬编码参考 MallID。

## 5. C 端接口和展示契约

新增 `POST /ZhongHuan/ShopRecommendedDishes/GetList`（这是 host-api 相对路径，部署前缀沿用 C 端网关）。请求 `{MallID,shopId}`，服务方法 `getShopRecommendedDishesList`。已确认公开只读，不加停车接口的 ALWAYS 登录限制。

数据查询条件为 MallID、ShopID、IsDel=false。无配置返回成功空数组。仅返回有序 `[{name,imageUrl}]`；imageUrl 由核心 ServiceBase.formatImgUrl(imagePath) 生成完整地址，不泄露后台审计字段和内部配置 ID。不返回数据库异常为成功空列表：基础设施失败沿用统一异常处理，调用方才能区分未配置和故障。

C 端页面接入约定：商户详情加载时携带当前商场、商户 ID；按返回数组顺序显示菜名与图片，图片显示比例 172:198；空数组隐藏推荐菜区域。查询失败不展示其他商户的旧结果，错误呈现由实际 C 端页面规范决定。管理前端 mp.custom 不承担消费端商户详情渲染。

```mermaid
sequenceDiagram
    participant MP as mp.custom 运营页面
    participant B as MP中环服务
    participant S as 公共商户/上传服务
    participant DB as 推荐菜Mongo集合
    participant C as C端中环接口
    MP->>S: 选择商户、上传图片
    MP->>B: CheckShop(MallID,shopId)
    B->>DB: 查询有效配置
    B-->>MP: 是否已配置
    MP->>B: Save(商户、有序菜品)
    B->>S: GetShopInfo核实商户
    B->>DB: 原子新增或更新整份配置
    B-->>MP: 保存后的配置
    C->>DB: 按MallID与ShopID查询有效配置
    C-->>C: 保持数组顺序并转换图片地址
```

## 6. 明确文件清单

除下面清单，不预设修改公共模块。后端以下路径以 `source/` 为起点，各模块 Java 根为 `src/main/java/com/jd/mallcoo/custom/`。

| 模块及包/文件（相对 Java 根） | 动作与内容 |
|---|---|
| mc-custom-host-mp：`host/mp/web/controller/ZHongHuanController.java` | 修改：新增五个推荐菜接口和权限注解 |
| mc-custom-host-mp：`host/mp/web/core/PermissionList.java` | 修改：新增上述权限常量 |
| mc-custom-mpcore：`mpcore/service/custom/ZHongHuanService.java` | 修改：新增五个业务方法、显式字段验证和 MallClient 调用 |
| mc-custom-mpcore：`mpcore/repository/mongo/zhonghuan/ShopRecommendedDishesRepository.java` | 新增：公开 getDetail(mallId,id)、getByShop(mallId,shopId)、updateDishes、deleteByMallAndId；复用 getPage/saveEntity，更新不 upsert |
| mc-custom-pojo：`pojo/mongo/custom/zhonghuan/ShopRecommendedDishes.java` | 新增：集合实体；Dish 静态内嵌类仅 name/imagePath |
| mc-custom-mpcontract：`mp/contract/request/zhonghuan/ZhongHuanShopRecommendedDishesPageRequest.java` | 新增：继承 BasePageRequest，加 keyword |
| mc-custom-mpcontract：`mp/contract/request/zhonghuan/ZhongHuanShopRecommendedDishesSaveRequest.java` | 新增：继承 BaseMallIDRequest，加可空 Long id、shopId、dishes；新增不传 id，编辑传已有 id，复用条目 DTO |
| mc-custom-mpcontract：`mp/contract/request/zhonghuan/ZhongHuanShopRecommendedDishesShopRequest.java` | 新增：继承 BaseMallIDRequest，加 shopId；详情/删除复用已有 BaseIdRequest，已核实继承 BaseMallIDRequest 且 @JsonProperty 为 Id |
| mc-custom-mpcontract：`mp/contract/dto/zhonghuan/ZhongHuanShopRecommendedDishesDto.java` | 新增：id、shopId、shopName、dishes，Dish 静态 DTO 为 name/imagePath |
| mc-custom-host-api：`host/open/web/controller/ZhongHuanController.java` | 修改：新增 C 端 GetList |
| mc-custom-core：`core/service/custom/ZhongHuanService.java` | 修改：新增只读方法，复用 formatImgUrl |
| mc-custom-core：`core/repository/mongo/zhonghuan/ShopRecommendedDishesRepository.java` | 新增：仅公开 getByShop(mallId,shopId)，不依赖 MP Repository |
| mc-custom-contract：`contract/request/zhonghuan/ZhongHuanShopRecommendedDishesRequest.java` | 新增：继承 C 端 BaseMallIDRequest，加 shopId |
| mc-custom-contract：`contract/dto/zhonghuan/ZhongHuanRecommendedDishDto.java` | 新增：name、imageUrl |
| 仓库根 `md/rd/zhonghuan-shop-recommended-dishes-index.md` | 已新增：集合索引命令、检查和回退说明；未执行外部迁移 |

前端文件清单（相对 mp.custom）：

| 文件 | 动作 |
|---|---|
| `src/api/zhonghuan-api.js` | 增加五个 MP 请求函数，继续使用 VUE_APP_CustomV3 和 request |
| `src/router/modules/zhonghuan.js` | 新增 list/edit 路由，保持已有停车路由 |
| `src/views/custom/zhonghuan/shopRecommendedDishes/list.vue` | 新增：搜索、表格、分页、权限、二次确认删除 |
| `src/views/custom/zhonghuan/shopRecommendedDishes/edit.vue` | 新增：商户选择与查重、菜品增删排序、图片上传、回显、保存 |

复用而不修改：Pagination、checkPermission、request、uploadSuccess/formatImgUrl、基础实体及 Repository、MallClient。Q1 的组件复用与选择后查重交互已确认，用户后续已授权实施。

## 7. 执行顺序、验证与回退

用户已授权 A 后端管理闭环与存储、B 管理前端、C C 端查询的代码实施；D 的外部平台操作与部署未执行。实际任务状态见 tasks.md。

| 验证组 | 未来必须验证的行为 |
|---|---|
| 查询 | ID、商户名称、菜名命中；OR 规则；特殊字符按文字搜索；命中菜名仍返回全组；默认排序、空结果、分页条数与末页删除 |
| 保存锁 | 同一商户两个保存请求重叠时，一个执行、另一个收到忙碌提示；不同商户可分别保存；异常释放、Redis不可用不写入、耗时请求续期；不增加版本冲突校验 |
| 保存 | 首条创建、正常编辑、缺商户/缺菜名/缺图片/空数组、15 与 16 字边界、1/10/11 道菜边界、排序后图文不串行；客户端传入假商户名称不被信任 |
| 唯一性 | 选择时查重通过、保存前被他人创建时拒绝；绕过前端直接提交也拒绝重复；顺序重复和两个并发新增均只留下一个有效配置；编辑不误判自己；删除后重建并再次删除成功 |
| 图片 | PNG/JPG 成功，GIF 等拒绝，171×198/172×199 拒绝；小于/等于/大于5MB边界；损坏图片、上传失败、上传中保存、替换失败保留原图 |
| 权限/商场 | 未登录、无权限、直达页面、跨 MallID 详情/编辑/删除、同 shopId 不同 MallID 隔离；确认平台租户授权有效 |
| C端 | 有配置返回有序名称/完整 URL，无配置/删除返回 []；数据库错误不伪装空配置；未登录也能查询 |
| 回归 | 既有中环停车配置、预约相关路由不受影响；公共商户选择和上传组件未修改 |

后端实施后先编译受影响模块，再对服务校验和真实 Mongo 条件更新/部分唯一索引做针对性验证；不以 mock 代替数据库唯一性验证。前端实施后执行目标文件 lint 和 `npm run build:test`，并在测试环境走上述操作。本次已执行 Maven 编译和针对性测试；前端依赖安装与构建受私有 npm 源不可达阻碍，具体结果见 implementation.md。

部署顺序建议：确认菜单/权限与环境参数 → 建立并核实索引 → 部署 MP/C API → 部署管理页 → 配置目标商场菜单 → 实际 C 端接入验收。具体部署操作需要届时授权；本次没有平台写入。回退时撤菜单入口、恢复前后端版本，保留新集合数据，不主动删图片或数据；新集合不影响原有业务读取。

## 8. 分析限制

- 已推荐可复用商户组件，并找到实际引用；同款组件身份和数据源在线行为仍未验证，实施前需评审差异并在测试 MallID=10008 联调。
- 未访问登录后的 `/Mall/Comment` 参考页面或权限平台；原型图片已下载并逐张查看。
- 未连接数据库，未验证部分唯一索引、通用上传服务、授权框架的运行时行为。
- `joyspec list` 与 `joyspec list --specs` 均因 command not found 无法执行；改为本地扫描现有提案。按仓库 schema 和 AGENTS.md 手工生成产物，CLI strict 校验仍待具备命令的环境执行。
- 代码已按授权实施，本地测试不等于真实 Redis/Mongo、权限、上传和浏览器联调验收通过。

## 9. 验证文件

除上述业务文件，新增 MP 服务测试 `source/mc-custom-mpcore/src/test/java/com/jd/mallcoo/custom/mpcore/service/custom/ShopRecommendedDishesTest.java`、C 查询测试 `source/mc-custom-core/src/test/java/com/jd/mallcoo/custom/core/service/custom/ShopRecommendedDishesQueryTest.java`，以及 mp.custom 的 `tests/zhonghuan-shop-recommended-dishes.test.js`。使用替身验证业务分支和契约，不代表真实中间件或浏览器验收。
