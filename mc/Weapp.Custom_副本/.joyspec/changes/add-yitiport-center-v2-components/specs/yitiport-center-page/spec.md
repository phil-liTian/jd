## ADDED Requirements

### Requirement: 个人中心 V2 页面与 pageJson 渲染通道

系统 MUST 新建个人中心页面 `custom/颐堤港/views/user/center_v2/center`（四件套 `center.js` / `center.json` / `center.wxml` / `center.scss`），通过 `utils/page/initPageData.js` 以 `PageType: 2`、`Platform: 11`、`AppId: getApp().globalData.appId` 拉取后台页面编排，产出 `data.pageJson` 并以 `<template is="{{item.template}}">` 循环渲染。老页面 `views/user/center_c/**` MUST 保持原样不被修改。

#### Scenario: 页面加载拉取编排
- **WHEN** 用户进入个人中心页面
- **THEN** `onLoad` 调用 `initPageData.setPage(this)` 并以 `{ PageType: 2, Platform: 11, AppId }` 调用 `loadPageData()`，`data.pageJson` 被填充为后台配置的有序页面项数组

#### Scenario: 按后台顺序渲染
- **WHEN** `pageJson` 已就绪
- **THEN** 页面按数组顺序逐项渲染 `<template is="{{item.template}}" data="{{data:item,idx:idx,urlJson:urlJson,...}}" />`，顺序与后台 `PageItemList` 完全一致

#### Scenario: 未在映射表中的页面项被丢弃
- **WHEN** 后台返回的页面项 `Name` 在 `templateMapping_c.js` 中没有匹配的 `key`
- **THEN** 该项被置为 `null` 且不渲染，页面其余项正常显示，不报错

#### Scenario: 路由指向新页
- **WHEN** H5 链接 `mallcoo.cn/a/user/{mallId}/center` 被 `goRoutePage` 换算
- **THEN** 跳转到 `views/user/center_v2/center`（`config/route.js` 中该规则 `path` 为 `/center_v2/center`、`subpackage` 为 `views/user`）

#### Scenario: 一键回退
- **WHEN** 需要回退到老个人中心
- **THEN** 仅需将 `config/route.js` 用户中心规则的 `path` 改回 `/center_c/center`，无需改动任何组件或页面文件

---

### Requirement: 个人中心配置读取层

系统 MUST 新建 `custom/颐堤港/extra/apis/centerConfig.js`，提供 `getCenterConfig()` 与 `CENTER_KEYS`，使用独立于首页的 `PAGE_KEY`，经 `api/customv3/pageRender/get` 一次请求取回整页组件配置，返回 `{ [componentName]: configItemValues }` 形状的映射。该模块 MUST 持有模块级 Promise 缓存，使同一页面生命周期内多个组件共享一次网络请求。首页 `extra/apis/homeV2Config.js` MUST 不被修改。

#### Scenario: 多组件共享一次请求
- **WHEN** 同一页面的 6 个个人中心组件在 `attached` 中各自调用 `getCenterConfig()`
- **THEN** 仅发出一次 `pageRender/get` 网络请求，6 个组件复用同一 Promise 结果

#### Scenario: 请求失败静默降级
- **WHEN** `pageRender/get` 请求失败
- **THEN** `getCenterConfig()` 解析为空对象 `{}`，缓存被清空以便重试，组件走各自兜底逻辑，且 MUST NOT 向用户弹出任何可感知的错误提示

#### Scenario: 配置缓存可清除
- **WHEN** 页面卸载后重新进入需要重新拉取配置
- **THEN** `clearCenterConfig()` 清空模块级 Promise 缓存，下次调用重新发起请求

#### Scenario: 组件按 key 取自己的配置块
- **WHEN** 组件需要读取自身配置
- **THEN** 以 `config[CENTER_KEYS.<组件>] || {}` 取值，`CENTER_KEYS` 的每个值与后台 `componentName`、`templateMapping_c.js` 的 `key` 三者逐字相同

---

### Requirement: 模板注册三连

每个新增组件 MUST 同时完成三处注册，缺一不可：`extra/page/templateMapping_c.js` 追加 `{ key, value, convert }` 条目（`value` 不带 `CCode` 后缀）、新建 `extra/template/ydgCenter<Xxx>CCode.wxml` 模板壳（`<template name>` 为 `value + 'CCode'`）、页面 `center.json` 的 `usingComponents` 与 `center.wxml` 的 `<import>` 同步登记。`templateMapping_c.js` MUST 保持纯 CommonJS 数据导出。

#### Scenario: 映射表条目格式
- **WHEN** 向 `templateMapping_c.js` 追加个人中心组件
- **THEN** 新条目形如 `{ key: '北京太古坊-小程序-个人中心-<中文名>', value: 'ydgCenter<Xxx>', convert: function (data) { return data } }`，且 `value` 不含 `CCode`

#### Scenario: 映射表保持可被 node require
- **WHEN** `bin/wxa.js` 以 `node require` 读取 `templateMapping_c.js` 做 status/audit
- **THEN** 文件成功加载，因其未 `import` 任何小程序侧模块

#### Scenario: 模板壳透传 position
- **WHEN** 渲染模板壳
- **THEN** 壳内形如 `<mc-center-xxx position="{{data.position}}" />`，组件得以按后台 position 或当前页面路径识别配置位置

#### Scenario: 组件路径用绝对路径
- **WHEN** 在 `center.json` 的 `usingComponents` 中登记组件
- **THEN** 路径为 `/extra/components/homeV2/mc-center-xxx/index` 形式的绝对路径，MUST NOT 使用相对路径

#### Scenario: 现有首页注册项不受影响
- **WHEN** 追加个人中心注册项后
- **THEN** `templateMapping_c.js` 中既有 14 条首页条目的 `key` / `value` / `convert` 全部保持不变

---

### Requirement: 后台注册与页面编排

6 个组件 MUST 经 mp-mcp `customComponent` 以 `usedForType: 2`、`mallId: [10232]`、`env: 'dev'` 注册，`name` 与 `templateMapping_c.js` 的 `key` 逐字相同。注册完成后 MUST 调用 `PageV2/PageDoEdit` 把新组件与既有页面项按设计稿顺序写入个人中心页面 `15274` 的 `PageItemList`，每项形如 `{ PageAsse: 13, PageAsseID: <CustomPageItem ID> }`。

#### Scenario: 注册名与映射 key 一致
- **WHEN** 调用 `customComponent` 注册组件
- **THEN** 传入的 `name` 与 `templateMapping_c.js` 对应条目的 `key` 逐字相同（含中文标点），否则 `getData.js` 会把该页面项置 `null` 导致不渲染

#### Scenario: 注册不可重复调用
- **WHEN** 同一组件已注册成功
- **THEN** MUST NOT 重复调用 `customComponent`，因其 `CustomPageItem[ID]` 硬编码为 `0`、只能新建不能更新，重复调用会在后台产生同名多条记录

#### Scenario: 页面项按设计稿顺序编排
- **WHEN** 写入页面 `15274` 的 `PageItemList`
- **THEN** 顺序为：会员卡级信息 → 功能导航 → banner → 积分清零提醒 → 会员攻略 → 更多服务 → 底部logo（`PageAsseID` 1377）→ 固定菜单（`PageAsseID` 1382）

#### Scenario: 保留既有首页复用项
- **WHEN** 重写 `PageItemList`
- **THEN** 既有的 `PageAsseID` 1377（底部logo）与 1382（固定菜单）MUST 仍在列表中且位于末尾两位，不被移除

#### Scenario: 编排请求保持页面标识不变
- **WHEN** 调用 `PageV2/PageDoEdit`
- **THEN** `pageData` 中 `ID` 与 `DraftID` 均为 `15274`、`PageType` 为 `2`、`PlatForm` 为 `11`、`MallID` 为 `10232`，MUST NOT 新建页面

#### Scenario: 凭据不落盘
- **WHEN** 执行后台注册与编排
- **THEN** 登录 Cookie、`mp_session`、`login_param`、`_mallcoo_t_dev_token` 等凭据 MUST NOT 被写入仓库任何文件
