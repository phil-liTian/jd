# 香港置地V2 个人中心 实施计划

> 流水线：`page-build-pipeline`。阶段 2/3/4 属 PageV2（pagejson），阶段 5 属 customv3（配置值），两条线可并行，阶段 6 需两套都完成。

## 阶段 0：spec 规划
- [x] 设计稿解析（3 个展示态、10 个功能入口、视觉关键值）
- [x] `requirements.md`（含待确认事项表）
- [x] `design.md`（组件拆分 + `configItems` schema）
- [x] `tasks.md`
- [x] **阻塞项已确认**：mallId=10232 / page_id=15281 / env=test / pageRender key=`hklandcenterconfig`

## 阶段 1：组件代码 + 页面壳
- [x] `extra/config/centerConstants.js`：`CENTER_PAGE_KEY`、`CENTER_KEYS`、`SERVICE_DEFS`(10 项)、`SERVICE_VISIBLE`
- [x] `extra/apis/centerConfig.js`：`pageRender/get` + 模块级缓存（照 `homeConfig.js`）
- [x] `extra/extraUtils/customComponentConfig.js`：`POSITION_MAP` 追加 `views/user/center_c/index → center`
- [x] `wbc-center-member-info` 四件套（用户小卡复用首页 + 消费进度 + 三态降级）
- [x] `wbc-center-service` 四件套（4×3 网格 + 身份过滤 + 上下架 + 排序 + 兜底）
- [x] `wbc-center-tabbar` 四件套（复用首页固底形状，配置读 `homeConfig` 不走 `centerConfig`）
- [x] 3 个模板壳 `extra/template/wbcCenter*CCode.wxml`
- [x] `extra/page/templateMapping_c.js` 追加 3 项（key 与阶段 2 注册名逐字一致）
- [x] `views/user/center_c/` 页面壳 + `templateList.wxml`
- [x] `config/route.js` 登记路由、`config/bin.js` 拷贝 `views/user`
- [ ] 图标素材导出（10 项，注意「我的需求」清扫 icon 非嵌套 INSTANCE）

## 阶段 2：注册自定义页面项（PageV2）
- [x] `mp-mcp customComponent` 并行创建 3 项，`usedForType: 2`、`mallId: [10232]`
- [x] 校验 `customPageItemResult.success === true`（3 项均成功）

## 阶段 3：查 PageAsseID
- [x] `build_pagejson.py --dry-run` 查询到 PageAsseID：**1408, 1409, 1410**

## 阶段 4：搭建 pagejson
- [x] `build_pagejson.py --used-for-type 2 --page-id 15281` 挂载 3 项，已发布
- [x] page_id=15281 为本次新建（个人中心页面原不存在）

## 阶段 5：注册组件定义 + 配置值（customv3）
- [x] 会员信息组件 `configItems: []` → `COMP_C4A4350BD1684260`（纯接口驱动，仍建定义挂页面）
- [x] 会员服务组件 → `COMP_134B03B08AD64C0D`（深度2 / 9节点：title + services list）
- [x] 固底组件定义 → **复用首页**（`wbc-center-tabbar` 读 `homeConfig`，不单独建 customv3 定义）
- [x] `hklandcenterconfig` 页面创建，挂 2 个组件，已发布（版本5）
- [ ] 后台填样例值（services 列表）—— C 端有 `SERVICE_DEFS` 10 项兜底，不配也能跑
- [x] `pageRender/get?key=hklandcenterconfig` 回读校验（生效组件数=2）

## 阶段 6：C 端联调验证
- [ ] `gethomepage` 返回 3 个组件、顺序一致
- [ ] `pageRender/get` 各组件 `configItemValues` 字段对齐 C 端解析
- [ ] 真机三态：CASE1 已解锁 / CASE2 已登录未解锁 / CASE3 未登录
- [ ] 真机身份组合：office 显示「我的访客」、apartment 显示「我的需求」、office_apartment 全显
- [ ] 未登录点入口 → 跳登录 → 回跳目标页
- [ ] 降级容错：断网 / 空配置 / 脏数据无 Toast
- [ ] 视觉对照 Figma（网格 4×3 间距、消费进度条、固底凸起）
