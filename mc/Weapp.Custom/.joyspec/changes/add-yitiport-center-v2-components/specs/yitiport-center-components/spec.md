## ADDED Requirements

### Requirement: 会员卡级信息组件

系统 MUST 提供 `mc-center-card`，承载设计稿「会员信息」整区：会员卡（650×362、圆角 30rpx）、会员号条、积分与券包行（650×86）、以及可展开折叠的升级里程面板（液态玻璃卡 650×560、圆角 30rpx）。组件 MUST 覆盖未登录、5 个卡级、展开/折叠、已保级/未保级共 10 种设计状态。类名前缀为 `cc-`。

#### Scenario: 已登录卡面展示
- **WHEN** 用户已登录且接口返回会员信息
- **THEN** 卡面显示圆形头像、昵称、编辑图标、卡级徽章（如「金级会员」）、认证徽章（如「写字楼认证会员」）与右侧竖排卡级英文名（如 `Gold`）

#### Scenario: 卡级主题切换
- **WHEN** 接口返回的卡级为银级 / 金级 / 铂金级 / 钻石级
- **THEN** 卡面主色分别取 `#a0a0a0` / `#624536` / `#a08e7a` / `#1b1b1b`，由组件内硬编码的卡级主题常量表按卡级 key 查表得出

#### Scenario: 未知卡级兜底
- **WHEN** 接口返回的卡级 key 不在主题常量表中
- **THEN** 回落到电子会员（基础级）主题，组件正常渲染且 MUST NOT 报错或白屏

#### Scenario: 未登录态
- **WHEN** 用户未登录
- **THEN** 卡面区替换为引导卡：头像占位图 + 「加入太古坊会员」「领取新人专享礼」两行文案 + 右侧「登录/注册」按钮；会员号条、积分券包行与升级里程面板 MUST NOT 渲染

#### Scenario: 点击登录注册
- **WHEN** 未登录用户点击「登录/注册」
- **THEN** 以当前页面路径为回跳地址进入授权页

#### Scenario: 会员号与二维码
- **WHEN** 已登录
- **THEN** 深色会员号条显示「会员号：」+ 会员卡号，右侧二维码图标可点击唤起会员码

#### Scenario: 积分与券包
- **WHEN** 已登录
- **THEN** 显示「我的积分」+ 千分位格式化积分值、「我的券包」+ 券数量、右侧「查看积分明细 >」胶囊按钮

#### Scenario: 点击查看积分明细
- **WHEN** 用户点击「查看积分明细 >」
- **THEN** 跳转到积分明细页

#### Scenario: 折叠态
- **WHEN** 升级里程面板处于折叠状态（默认）
- **THEN** 面板高度收起为 321rpx 区域，显示「查看我的升级里程」引导文案与直径 56rpx、填充 `#c49c83` 的圆形「+」展开按钮；升级里程明细 MUST NOT 渲染

#### Scenario: 点击展开升级里程
- **WHEN** 用户点击「+」展开按钮
- **THEN** 面板展开为 867rpx 区域并渲染卡级进度条、级别标签行、有效期、双环形进度与「升级详情 >」，「+」按钮变为「×」收起按钮

#### Scenario: 卡级标签行
- **WHEN** 升级里程面板展开
- **THEN** 渲染 580×38 的级别标签行「待升级 / 银级 / 金级 / 铂金级 / 钻石级」，当前卡级标签为圆角 19rpx、填充 `#a08e7a`、文字白色，其余标签文字为 `#a08e7a`、字号 24rpx

#### Scenario: 卡级进度条
- **WHEN** 升级里程面板展开
- **THEN** 渲染 580×8、圆角 4rpx 的进度条，底色白色、已完成段填充 `#a08e7a`，宽度按当前消费额占下一级门槛的比例计算，右侧显示下一级门槛金额

#### Scenario: 已保级角标
- **WHEN** 当前卡级已完成保级
- **THEN** 面板左上角显示「已保级」斜角角标

#### Scenario: 未保级角标
- **WHEN** 当前卡级未完成保级
- **THEN** 面板左上角显示「待升级」斜角角标

#### Scenario: 双环形进度
- **WHEN** 升级里程面板展开
- **THEN** 渲染两个 200×200 环形进度：左环为升级进度，环内显示百分比整数 + `%`、环下显示差额金额与「今日升级还需消费」；右环为保级进度，环下显示差额金额与「卡级有效期内保级再消费」

#### Scenario: 进度百分比封顶
- **WHEN** 升级或保级进度计算值超过 100 或为负
- **THEN** 渲染值被夹取到 `[0, 100]` 区间，环形不溢出

#### Scenario: 有效期与攻略入口
- **WHEN** 升级里程面板展开
- **THEN** 显示「当前级别有效期：」+ 日期（字号 18rpx、色值 `#a08e7a`）与「升级攻略 >」按钮（114×28、圆角 14rpx、填充白色 60% 透明）

#### Scenario: 点击升级攻略与升级详情
- **WHEN** 用户点击「升级攻略 >」或「升级详情 >」
- **THEN** 分别跳转到后台配置的对应链接

#### Scenario: 登录态变化后刷新
- **WHEN** 页面 `show` 时登录态与组件内记录的状态不一致
- **THEN** 组件重新拉取会员信息与券包数量并刷新展示，无需重启页面

---

### Requirement: 功能导航组件

系统 MUST 提供 `mc-center-nav`，渲染 650×164、圆角 30rpx、填充白色 15% 透明、白色描边、上下内边距 34rpx 的玻璃卡，内含 4 个等分导航项「我的活动 / 我的权益 / 我的订单 / 我可兑换」，项间以竖分隔线隔开。每项由图标与文字组成，支持右上角数字角标。类名前缀为 `cn-`。

#### Scenario: 正常展示
- **WHEN** 个人中心加载且该组件有配置
- **THEN** 渲染 4 个导航项，每项上方为图标、下方为名称，项之间显示竖分隔线

#### Scenario: 数字角标
- **WHEN** 某导航项的角标数量大于 0
- **THEN** 该项图标右上角显示红色圆形角标与数量数字

#### Scenario: 无角标
- **WHEN** 某导航项的角标数量为 0 或未配置
- **THEN** 该项 MUST NOT 渲染角标

#### Scenario: 点击导航项
- **WHEN** 用户点击某导航项
- **THEN** 跳转到该项配置的链接

#### Scenario: 配置缺失不渲染
- **WHEN** 后台未配置任何导航项
- **THEN** 组件整体不渲染，页面上不留空白占位

---

### Requirement: Banner 与品牌视频组件

系统 MUST 提供 `mc-center-banner`，以单一组件同时承载设计稿的图片 banner（650 宽、圆角）与品牌视频卡（650×402、圆角、含播放按钮与「点击并播放品牌视频」提示），按配置项的类型字段决定每一屏渲染图片卡还是视频卡，多屏时以横向轮播呈现并显示指示点。类名前缀为 `cb-`。

#### Scenario: 图片类型渲染
- **WHEN** 配置项类型为图片
- **THEN** 渲染该屏为图片卡，点击跳转到该项配置的链接

#### Scenario: 视频类型渲染
- **WHEN** 配置项类型为视频
- **THEN** 渲染该屏为视频封面卡，叠加圆形播放按钮与「点击并播放品牌视频」文案

#### Scenario: 点击播放视频
- **WHEN** 用户点击视频卡
- **THEN** 开始播放该项配置的品牌视频

#### Scenario: 多屏指示点
- **WHEN** 配置项数量大于 1
- **THEN** 轮播下方显示指示点，当前屏指示点为加长条形、其余为圆点，切换时同步更新

#### Scenario: 单屏不显示指示点
- **WHEN** 配置项数量等于 1
- **THEN** MUST NOT 渲染指示点

#### Scenario: 过滤无效项与上下架时间
- **WHEN** 配置项缺少图片/视频地址，或不在配置的上下架时间区间内
- **THEN** 该项被过滤不渲染；若过滤后列表为空则组件整体不渲染

---

### Requirement: 积分清零提醒组件

系统 MUST 提供 `mc-center-points-expire`，渲染一条 650 宽的胶囊提示条，文案形如「{积分数}积分将于{日期}过期」，并在其上方叠加一枚圆形「+」按钮。无待过期积分时组件 MUST NOT 渲染。类名前缀为 `cp-`。

#### Scenario: 有待过期积分
- **WHEN** 接口返回待过期积分数量大于 0
- **THEN** 渲染胶囊提示条，积分数以千分位格式化，日期按设计稿格式展示

#### Scenario: 无待过期积分
- **WHEN** 待过期积分数量为 0 或接口未返回
- **THEN** 组件整体不渲染，页面上不留空白占位

#### Scenario: 点击提示条
- **WHEN** 用户点击胶囊提示条或「+」按钮
- **THEN** 跳转到后台配置的积分相关链接（如积分明细或积分换礼）

---

### Requirement: 会员攻略组件

系统 MUST 提供 `mc-center-guide`，渲染「会员攻略」标题与 2×2 四宫格卡片「会员礼遇 / 会员权益 / 积分规则 / 条款细则」。每张卡片由背景色、背景线稿插画、圆形图标与名称组成，四卡背景色各不相同。类名前缀为 `cg-`。

#### Scenario: 正常展示
- **WHEN** 个人中心加载且该组件有配置
- **THEN** 渲染标题「会员攻略」与 4 张卡片，按 2 行 2 列排布

#### Scenario: 卡片样式
- **WHEN** 渲染每张卡片
- **THEN** 卡片含独立背景色与背景插画图，左侧为圆形描边图标、右侧为名称文字

#### Scenario: 点击卡片
- **WHEN** 用户点击某张卡片
- **THEN** 跳转到该卡片配置的链接

#### Scenario: 卡片数量可变
- **WHEN** 后台配置的卡片数量不等于 4
- **THEN** 按实际数量渲染，仍保持 2 列布局依次换行，不出现错位或空卡

#### Scenario: 配置缺失不渲染
- **WHEN** 后台未配置任何卡片
- **THEN** 组件整体不渲染

---

### Requirement: 更多服务组件

系统 MUST 提供 `mc-center-services`，默认折叠为一张玻璃卡并显示「点击查看更多服务」与圆形「+」按钮；展开后以 3 列网格渲染服务项「我的预约 / 个人信息 / 无感积分 / 买单记录 / 智能客服 / 退出账号」，并把「+」切换为「×」收起按钮。类名前缀为 `cs-`。

#### Scenario: 折叠态
- **WHEN** 组件处于折叠状态（默认）
- **THEN** 渲染 700×168 区域的玻璃卡，内含「点击查看更多服务」文案与圆形「+」按钮；服务项 MUST NOT 渲染

#### Scenario: 点击展开
- **WHEN** 用户点击「+」按钮或折叠卡
- **THEN** 展开为 700×408 区域并以 3 列网格渲染全部服务项，按钮变为「×」

#### Scenario: 点击收起
- **WHEN** 展开状态下用户点击「×」
- **THEN** 收起回折叠态

#### Scenario: 服务项展示
- **WHEN** 渲染服务项
- **THEN** 每项上方为圆形描边图标、下方为名称，按配置顺序从左到右、从上到下排布

#### Scenario: 点击服务项
- **WHEN** 用户点击某服务项
- **THEN** 跳转到该项配置的链接

#### Scenario: 退出账号需确认
- **WHEN** 用户点击「退出账号」
- **THEN** 先弹出确认提示，确认后才执行退出登录

#### Scenario: 未登录隐藏退出账号
- **WHEN** 用户未登录
- **THEN** 「退出账号」项 MUST NOT 渲染

---

### Requirement: 组件通用实现约束

所有 6 个新增组件 MUST 落在 `custom/颐堤港/extra/components/homeV2/` 下、与首页组件同构：`behaviors` 引入 `commonBehavior`，在 `lifetimes.attached` 中调用 `getCenterConfig()` 自取配置，`properties` 仅暴露 `position`，`index.json` 为 `{ "component": true, "usingComponents": { "mc-image": "/extra/components/mc-image/index" } }`。

#### Scenario: 配置到位前不渲染
- **WHEN** 组件尚未取回配置
- **THEN** `data.show` 为 `false`、根节点 `wx:if="{{show}}"` 不渲染，避免首屏闪烁

#### Scenario: 链接统一归一化
- **WHEN** 从配置中读取任何链接字段
- **THEN** 一律经 `extractLinkUrl()` 处理，兼容字符串与 `{ Url }` 对象两种后台取值形态

#### Scenario: 跳转统一走基座
- **WHEN** 组件内执行页面跳转
- **THEN** 统一调用 `commonBehavior` 提供的 `gotoPage` 或基座 `goRoutePage`，MUST NOT 直接调用 `wx.navigateTo`

#### Scenario: 图片一律用 mc-image 并由 view 包裹
- **WHEN** 组件渲染任何图片
- **THEN** 使用 `<view><mc-image ... /></view>` 结构，MUST NOT 使用原生 `<image>` 标签

#### Scenario: 背景图立即渲染
- **WHEN** 图片用作整屏或楼层背景（绝对定位满铺）
- **THEN** 该 `mc-image` MUST 传 `noLazyLoad`，避免首屏灰块闪烁

#### Scenario: 文本节点一律用 view
- **WHEN** 组件渲染任何文本
- **THEN** 使用 `<view>` 包裹，MUST NOT 出现 `<text>` 标签

#### Scenario: 样式约束
- **WHEN** 编写组件样式
- **THEN** 仅产出 `.scss` 文件（不产出 `.wxss`）、单位用 `rpx`（视觉效果与全屏尺寸除外）、嵌套不超过 3 层、MUST NOT 使用 flex `gap` 属性

#### Scenario: 横滑列表隐藏滚动条
- **WHEN** 组件内使用横向滚动容器
- **THEN** 在 `scroll-view` 上使用 `scroll-x enhanced show-scrollbar="{{false}}"` 属性，MUST NOT 在 scss 中写 `::-webkit-scrollbar`

#### Scenario: 类名前缀不冲突
- **WHEN** 为组件编写类名
- **THEN** 使用各自独有前缀 `cc-` / `cn-` / `cb-` / `cp-` / `cg-` / `cs-`，MUST NOT 复用已被首页组件占用的 `hb-` / `ui-` / `nc-` / `fl-` / `nl-` / `tb-` / `pu-`

#### Scenario: dataset 命名
- **WHEN** 在 WXML 中声明 `data-*` 属性并在 JS 中读取
- **THEN** 两端一律使用小驼峰（如 `data-linkUrl` 与 `dataset.linkUrl`）

#### Scenario: import 路径按层级计算
- **WHEN** 组件 JS 引入内部模块
- **THEN** 以 `extra/components/homeV2/<组件>/index.js` 为起点，`commonBehavior` 为 `../../commonBehavior`、同级 behavior 为 `../xxx`、`extra/apis/*` 与 `extra/extraUtils/*` 为 `../../../`、dist 基座 `utils/*` 为 `../../../../`

#### Scenario: audit 校验通过
- **WHEN** 组件落盘后运行 `node bin/wxa.js audit --path custom/颐堤港/extra/components/homeV2/mc-center-xxx`
- **THEN** 本次新增代码零违规、退出码为 0
