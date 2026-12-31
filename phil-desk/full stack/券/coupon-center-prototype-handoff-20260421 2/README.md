# 券中心交互原型

这是一个基于 `Vite + React + TypeScript` 的本地交互原型项目，用于向前端开发同学交接券中心、后台发券、核销，以及 C 端券包/券组件相关页面与交互。

当前项目全部使用本地 mock 数据，没有后端接口依赖。重点是让开发同学理解页面结构、字段展示、筛选项、操作入口和交互流。

## 环境要求

- Node.js 18+
- npm 9+

## 本地启动

解压后进入项目目录：

```bash
cd coupon-center-prototype-handoff-20260421
npm install
npm run dev
```

启动成功后访问：

```text
http://localhost:5173/
```

如果 5173 端口被占用，Vite 会提示新的端口，按终端输出访问即可。

## 构建检查

```bash
npm run build
```

构建命令会先执行 TypeScript 检查，再生成生产构建产物。

## 项目结构

```text
src/
  App.tsx                                      应用入口
  main.tsx                                     React 挂载入口
  pages/
    CouponCenterPage.tsx                       左侧菜单与页面切换容器
  components/
    CouponTemplateInteractionsPreview.tsx      后台券模板列表与新增券流程
    CouponCenterDetailListPage.tsx             后台券明细列表
    ThirdPartyCouponCodeListPage.tsx           后台三方券码列表
    CouponTransferRecordListPage.tsx           后台券转赠记录
    BatchIssueRecordPage.tsx                   后台发券任务、任务详情、发券详情
    CouponWriteOffPage.tsx                     后台券核销与核销记录
    CouponRevokeWriteOffPage.tsx               后台券撤销核销
    MobileOperationsPage.tsx                   移动端操作原型
    CEndCouponWalletPage.tsx                   C 端券包
    CEndCouponWidgetPage.tsx                   C 端券组件
    CreateVoucherPage.tsx                      新增券配置页
```

## 菜单与页面

左侧菜单入口在 `src/pages/CouponCenterPage.tsx`。

当前一级菜单：

- 券中心
- C端

券中心下包含：

- 券模板列表
- 券明细列表
- 三方券码列表
- 券转赠记录
- 后台发券
- 移动端操作
- 券核销
- 券撤销核销

C端下包含：

- 券包
- 券组件

## 主要交互说明

### 券模板列表

文件：`src/components/CouponTemplateInteractionsPreview.tsx`

- 展示券模板列表、状态、草稿、审批、库存、创建方、可发放方、可核销方等字段。
- 支持展开高级筛选。
- 支持新增券模板，进入两步式新增配置页。
- 支持查看线上配置/草稿配置。
- 支持编辑、删除券模板、删除草稿、复制、停用、启用、撤销提审。
- 内部券支持库存增减。
- 三方券支持导入第三方券码。
- 已激活券支持券码导出。

### 新增券配置

文件：`src/components/CreateVoucherPage.tsx`

- 第一步配置基础信息：券名称、副标题、成本、补贴、优惠内容、创建方、可发放方、可核销方等。
- 第二步配置使用规则：第三方券码、库存、券模板有效期、券码有效期、可用时段、券码展示、跳转按钮、适用业务、可核销业务、使用须知、使用范围设置等。
- 券使用范围设置下方包含券消息提醒设置；默认关闭，开启后展示券过期提醒的提前天数与通知时间。
- 创建方、券可发放方、券可核销方均使用组织树选择。

### 券明细列表

文件：`src/components/CouponCenterDetailListPage.tsx`

- 展示券实例维度信息，包括券基础信息、归属用户信息、券使用条件、发券信息、转赠信息、核销信息。
- 支持高级筛选。
- 支持查看券说明信息、券使用须知、券可发放方、券可核销方。
- 支持查看券生命周期。

### 三方券码列表

文件：`src/components/ThirdPartyCouponCodeListPage.tsx`

- 展示三方券码、使用状态、状态、三方名称、三方券模板编号、业务参数。
- 支持基础筛选和高级筛选。

### 券转赠记录

文件：`src/components/CouponTransferRecordListPage.tsx`

- 展示券基础信息、发券信息、赠与人、受赠人、领取状态。
- 支持按券信息、发券信息、转赠信息筛选。

### 后台发券

文件：`src/components/BatchIssueRecordPage.tsx`

- 后台发券任务列表展示任务信息、发券方、发券方类型、投放状态、投放结果、最后修改。
- 支持新增后台发券任务。
- 新增/编辑任务时支持：
  - 选择发券方，发券方类型由组织节点自动带出
  - 手动添加投放对象
  - 下载模板
  - 批量上传投放对象
  - 选择券模板
  - 配置本次投放量、每人领取量
- 待投放任务支持确认发券。
- 已投放任务支持查看任务详情和发券详情。
- 发券详情展示每张券的发券结果。

### 筛选项口径

- 列表页不再使用合并式“关键词”字段。
- 原“搜索券模板编号 / 券名称 / 券码 / 手机号 / UID”等字段已拆分为独立筛选项。
- 后台发券任务列表已拆分为任务编号、标题、备注。
- 选择券弹窗已拆分为券模板编号、券名称。

### 券核销

文件：`src/components/CouponWriteOffPage.tsx`

- 输入券码校验。
- 展示待核销券信息、用户信息、核销信息。
- 支持选择核销主体、填写核销数量并核销。
- 下方展示核销记录列表，支持按核销时间、核销人账号、核销业务等筛选。

### 券撤销核销

文件：`src/components/CouponRevokeWriteOffPage.tsx`

- 输入券码查询已核销记录。
- 展示券信息、核销信息。
- 选择撤销原因后提交退券/撤销核销申请。

### C端券包

文件：`src/components/CEndCouponWalletPage.tsx`

- 用手机壳样式模拟 C 端用户券包。
- 展示用户已领取的券，支持可用券/历史券切换、券类型筛选、搜索。
- 支持手动添加券。
- 添加券只支持输入券码；前端默认可以拿到当前用户身份并传给后端，不需要用户手动输入手机号或 UID。
- 点击券卡进入券详情。
- 券详情包含二维码、券码、有效期、券内容、使用时段、使用须知、适用范围。
- 适用范围按券模板配置的可核销方组织节点名称展示。

### C端券组件

文件：`src/components/CEndCouponWidgetPage.tsx`

- 用于模拟 C 端其他发券业务中展示券详情组件的场景。
- 页面背景是礼品详情/兑换业务，券组件以弹层形式展示。
- 点击背景里的券卡片可再次打开券详情弹层。
- 弹层内展示券内容、有效期、使用时段、使用须知、适用范围。
- 适用范围同券包详情，按券模板可核销方组织节点名称展示。

## Mock 数据说明

当前所有列表、详情、弹窗数据均在对应组件内本地定义，例如：

- 券模板：`CouponTemplateInteractionsPreview.tsx`
- 券明细：`CouponCenterDetailListPage.tsx`
- 后台发券：`BatchIssueRecordPage.tsx`
- C端券包：`CEndCouponWalletPage.tsx`
- C端券组件：`CEndCouponWidgetPage.tsx`

正式开发时可以将这些 mock 数据替换为接口返回数据，页面字段和交互入口可作为参考。

## 交接注意事项

- 这是交互原型，不包含真实登录、权限、接口请求、路由系统。
- 左侧菜单当前使用组件状态切换页面，没有接入 React Router。
- 样式主要使用 Tailwind CSS 原子类。
- C 端页面是桌面浏览器中的手机尺寸模拟，用于理解移动端交互，不是完整小程序工程。
- 压缩包不包含 `node_modules` 和 `dist`，请在本地执行 `npm install` 后运行。
