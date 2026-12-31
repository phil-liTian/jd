# 颐堤港个人中心 V2 配置化组件

## 为什么

颐堤港（北京太古坊 TPB+）首页已完成 homeV2 改版：12 个配置驱动组件 + `pageJson` 模板渲染通道，运营可在后台拖拽排序、改数据。个人中心却仍是老页面 `views/user/center_c/center`——166 行手写 WXML、组件标签写死，与新版设计语言（液态玻璃卡面、卡级主题、展开折叠交互）完全脱节，且运营无法调整模块顺序与显隐。

设计稿已交付 10 个画板，覆盖未登录、电子会员、银级、金级、铂金级、钻石级、折叠态、展开已保级、未保级、业态切换弹窗共 10 种状态。后台侧个人中心页面（`PageType=2`，DraftID `15274`）已建好，并已挂上首页的「底部logo」「固定菜单」两个页面项，等待本次新组件接入。

现在做的理由：首页 homeV2 架构已验证可用（配置自取 + Promise 缓存 + 模板注册三连），个人中心照此平移的边际成本最低；再拖下去设计稿会与首页进一步分叉。

## 变更内容

**新建个人中心页面 `views/user/center_v2/center`**，照 `views/home/index_c/index` 结构接 `initPageData`（`PageType=2`、`Platform=11`）产出 `pageJson` 循环渲染。老页面 `center_c` 原样保留不动，仅把 `config/route.js` 的用户中心路由指向新页，便于一键回退。

**新增 6 个配置驱动定制组件**（均落在 `custom/颐堤港/extra/components/homeV2/`，与首页组件同目录同架构）：

| 组件 | 覆盖设计区块 | 关键状态 |
|------|-------------|---------|
| `mc-center-card` | 会员信息（会员卡 + 会员号 + 积分/券包 + 升级里程） | 未登录 / 5 个卡级 / 展开·折叠 / 已保级·未保级 |
| `mc-center-nav` | 功能位（我的活动·我的权益·我的订单·我可兑换） | 角标数量 |
| `mc-center-banner` | banner + 品牌视频轮播（并入同一组件，按配置项类型渲染图片卡或视频卡） | 图片 / 视频 / 多图指示点 |
| `mc-center-points-expire` | 积分清零提醒胶囊 | 有待过期积分 / 无则不渲染 |
| `mc-center-guide` | 会员攻略四宫格（会员礼遇·会员权益·积分规则·条款细则） | — |
| `mc-center-services` | 更多服务（我的预约·个人信息·无感积分·买单记录·智能客服·退出账号） | 折叠 / 展开 |

**复用首页组件**：底部返回顶部 + 太古坊 logo 用 `mc-footer-logo`，固底菜单与业态切换气泡弹层用 `mc-tab-bar`（设计稿「弹窗状态」即该组件已有的 `pu-` 弹层，无需新建）。

**新增配置读取层** `extra/apis/centerConfig.js`：独立 `PAGE_KEY`，与首页 `bjtgfhomeconfig` 互不干扰，沿用 `pageRender/get` + 模块级 Promise 缓存。

**后台注册与编排**：6 个组件经 mp-mcp `customComponent`（`usedForType=2`、`mallId=[10232]`、`env=dev`）注册，再调 `PageV2/PageDoEdit` 把新组件与既有 1377/1382 两项按设计稿顺序写入页面 `15274` 的 `PageItemList`。

## 能力

### 新增能力

- `yitiport-center-page`: 个人中心 center_v2 页面、`pageJson` 渲染通道、配置读取层与后台注册编排
- `yitiport-center-components`: 6 个个人中心配置驱动定制组件的渲染与交互契约

## 影响

**新增文件**

- `custom/颐堤港/views/user/center_v2/{center.js,center.json,center.wxml,center.scss}`
- `custom/颐堤港/extra/apis/centerConfig.js`
- `custom/颐堤港/extra/components/homeV2/mc-center-{card,nav,banner,points-expire,guide,services}/{index.js,index.json,index.wxml,index.scss}`
- `custom/颐堤港/extra/template/ydgCenter{Card,Nav,Banner,PointsExpire,Guide,Services}CCode.wxml`

**修改文件**

- `custom/颐堤港/config/route.js` — 用户中心路由 `path` 由 `/center_c/center` 改为 `/center_v2/center`
- `custom/颐堤港/extra/page/templateMapping_c.js` — 追加 6 条个人中心注册项（现有 14 条首页项不动）

**不动的文件**

- `custom/颐堤港/views/user/center_c/**` — 老页面完整保留，回退只需改回 route
- `custom/颐堤港/extra/apis/homeV2Config.js` — 首页配置层不受影响

**外部系统**

- mp-t.mallcoo.cn（dev）新增 6 条 `CustomPageItem` 记录（`usedForType=2`，mallId 10232）
- mp-t.mallcoo.cn 个人中心页面 `15274` 的 `PageItemList` 被重写为有序 8 项

**依赖**：无新增 npm 依赖。构建仍走 legacy `gulpfile.js`，由开发者手工编译。

## 待确认

- 生产环境（`env=prod`、mallId `11944`）是否同步注册与编排？本次按用户指令仅做 dev/10232，生产留作独立变更。
- 卡级接口字段映射：`mc-center-card` 的卡级 key、保级状态、升级/保级进度百分比取自哪个接口字段，需在实施阶段对照 `extra/apis/user.js` 既有 `getMallCardUpConditionStandard` / `getNewMallCardPreDeCondition` 确认。
