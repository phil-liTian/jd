## ADDED Requirements

### Requirement: 导航栏 Logo 组件

系统 MUST 提供导航栏 Logo 组件 `mc-nav-logo`，展示太古坊白色矢量 logo（154×90px），固定在导航栏左侧。

#### Scenario: 正常展示
- **WHEN** 首页加载
- **THEN** 在导航栏区域显示太古坊 logo 图片，尺寸 154rpx × 90rpx

---

### Requirement: 搜索组件

系统 MUST 提供搜索组件 `mc-nav-search`，展示搜索框（204×68px），白色背景 + 棕色边框 #c49c83，内含"猜你想搜"占位文字。

#### Scenario: 正常展示
- **WHEN** 首页加载
- **THEN** 显示搜索框，样式为白底棕框圆角，内含搜索图标 + "猜你想搜"文字

#### Scenario: 点击搜索
- **WHEN** 用户点击搜索框
- **THEN** 跳转到搜索页面

---

### Requirement: 用户信息组件

系统 MUST 提供用户信息组件 `mc-home-userinfo`，展示用户登录信息（头像/用户名/会员等级/积分/券包）和 6 个快捷按钮（活动日历/自助积分/积分换礼/客服助手/爱心服务/限时优惠），按钮布局为 4 种类型非对称排列。

#### Scenario: 已登录状态
- **WHEN** 用户已登录
- **THEN** 显示头像、用户名、会员等级、积分、券包 + 6 个快捷按钮

#### Scenario: 未登录状态
- **WHEN** 用户未登录
- **THEN** 显示引导登录卡片

#### Scenario: 快捷按钮布局
- **WHEN** 渲染快捷按钮区
- **THEN** type1（活动日历 236×220 白底棕圈）/ type4（自助积分 376×220 半透明底白圈）/ type2（积分换礼 248×100 半透明底横排）/ type3（客服/爱心/限时 100×100 半透明底竖排）按设计稿非对称布局排列

#### Scenario: 点击快捷按钮
- **WHEN** 用户点击快捷按钮
- **THEN** 跳转到该按钮配置的 `linkUrl`

---

### Requirement: 购物精选品牌卡组件

系统 MUST 提供品牌推荐组件 `mc-brand-shopping`，展示单张品牌大卡片（700×560），含主图轮播（4 个棕色圆点指示器）、弧形标题文字图片"购物精选｜Shopping"、品牌信息（名称/品类/楼层）、"新店推荐"角标、棕色箭头跳转按钮。

#### Scenario: 正常展示
- **WHEN** 配置返回品牌数据
- **THEN** 显示品牌卡片：主图 + 弧形文字图片 + 品牌名 + 品类 + 楼层 + 角标 + 箭头

#### Scenario: 主图轮播
- **WHEN** 品牌有多张图片
- **THEN** 自动轮播，底部显示 4 个棕色圆点指示器

#### Scenario: 点击卡片
- **WHEN** 用户点击品牌卡片或箭头
- **THEN** 跳转到配置的 `linkUrl`

---

### Requirement: 珍馐美味品牌卡组件

系统 MUST 提供品牌推荐组件 `mc-brand-delicacy`，结构与 `mc-brand-shopping` 完全一致，但弧形标题为"珍馐美味｜Delicacy"，品牌数据独立配置。

#### Scenario: 正常展示
- **WHEN** 配置返回品牌数据
- **THEN** 显示品牌卡片，弧形标题为"珍馐美味｜Delicacy"

---

### Requirement: 会员臻享礼遇品牌卡组件

系统 MUST 提供品牌推荐组件 `mc-brand-exclusive`，结构与 `mc-brand-shopping` 完全一致，但弧形标题为"会员臻享礼遇｜exclusive"，品牌数据独立配置。

#### Scenario: 正常展示
- **WHEN** 配置返回品牌数据
- **THEN** 显示品牌卡片，弧形标题为"会员臻享礼遇｜exclusive"

---

### Requirement: 风味美食商品横滑组件

系统 MUST 提供商品横滑组件 `mc-product-food`，展示分区标题（左对齐）+ "探索更多"入口 + 横向滚动的商品卡片列表。每张商品卡（323×492）：圆形顶部图（310×310 border-radius 150）+ 价格（fontSize 48 #c49c83）+ 店铺名（fontSize 24）+ 商品名（fontSize 28）+ 棕色圆形购物车按钮（72×72）。

#### Scenario: 正常展示
- **WHEN** 配置返回商品列表
- **THEN** 横向滚动展示商品卡片，标题左对齐

#### Scenario: 横向滚动
- **WHEN** 商品数量超出屏幕宽度
- **THEN** 支持横向滚动，隐藏滚动条

#### Scenario: 点击商品
- **WHEN** 用户点击商品卡片
- **THEN** 跳转到商品配置的 `linkUrl`

#### Scenario: 探索更多
- **WHEN** 用户点击"探索更多"
- **THEN** 跳转到配置的 `moreUrl`

---

### Requirement: 潮流风尚商品横滑组件

系统 MUST 提供商品横滑组件 `mc-product-fashion`，结构与 `mc-product-food` 完全一致，但分区标题**右对齐**（镜像布局），商品数据独立配置。

#### Scenario: 正常展示
- **WHEN** 配置返回商品列表
- **THEN** 横向滚动展示商品卡片，标题右对齐

---

### Requirement: 科技生活商品横滑组件

系统 MUST 提供商品横滑组件 `mc-product-tech`，结构与 `mc-product-food` 完全一致，分区标题左对齐，商品数据独立配置。

#### Scenario: 正常展示
- **WHEN** 配置返回商品列表
- **THEN** 横向滚动展示商品卡片，标题左对齐

---

### Requirement: 资讯卡组件

系统 MUST 提供资讯卡组件 `mc-news-card`，展示标题 + "探索更多" + 横向滚动的资讯卡片（450×300，圆角 30，底部文字覆盖层，标题 fontSize 36 白色）。

#### Scenario: 正常展示
- **WHEN** 配置返回资讯列表
- **THEN** 横向排列资讯卡片，每张含圆角图片 + 底部文字覆盖层

#### Scenario: 点击资讯卡
- **WHEN** 用户点击资讯卡片
- **THEN** 跳转到资讯配置的 `linkUrl`

---

### Requirement: 底部 Logo 组件

系统 MUST 提供底部 Logo 组件 `mc-footer-logo`，展示太古地产 logo + slogan + 返回顶部按钮，paddingBottom 300rpx。

#### Scenario: 正常展示
- **WHEN** 首页滚动到底部
- **THEN** 显示太古地产 logo + slogan 文字 + 返回顶部按钮

#### Scenario: 点击返回顶部
- **WHEN** 用户点击返回顶部按钮
- **THEN** 页面滚动回顶部

---

### Requirement: 固定菜单组件

系统 MUST 提供固定菜单组件 `mc-tab-bar`，左侧 3 个固定圆形按钮（商城/停车/TPB+，白底棕边 #c49c83，408×144），右侧 1 个动态按钮（零售/Retail，棕色填充 #c49c83，144×144），白色圆形背景带模糊效果，固定在页面底部。

#### Scenario: 正常展示
- **WHEN** 首页加载
- **THEN** 底部固定显示左 3 右 1 菜单按钮组

#### Scenario: 点击菜单按钮
- **WHEN** 用户点击某个菜单按钮
- **THEN** 跳转到该按钮配置的 `linkUrl`

#### Scenario: 右侧动态菜单展开
- **WHEN** 右侧动态按钮可展开
- **THEN** 展开显示更多选项

---

### Requirement: mp-mcp 后台注册

系统 MUST 在 mp.custom 配置中心后台注册所有 12 个组件，生产环境 mallId=11944（北京太古坊），测试环境 mallId=10232，命名格式为"北京太古坊-小程序-首页-{中文名}"。

#### Scenario: 生产环境注册
- **WHEN** 组件开发完成
- **THEN** 在 mp-mcp（env=prod）为 mallId=11944 注册组件

#### Scenario: 测试环境注册
- **WHEN** 组件开发完成
- **THEN** 在 mp-mcp（env=dev）为 mallId=10232 注册组件

---

### Requirement: 统一 Mock 数据

系统 MUST 在 `extra/mock/homeMock.js` 提供统一 mock 数据文件，所有组件初始从 mock 读取数据，后续可平滑替换为 `getCustomComponentConfig()` 真实接口。

#### Scenario: 开发期使用 mock
- **WHEN** 组件初始化且未接入配置中心
- **THEN** 从 `homeMock.js` 导入对应 mock 数据渲染

#### Scenario: 后续替换真实接口
- **WHEN** 配置中心数据就绪
- **THEN** 将 mock 引用替换为 `getCustomComponentConfig()` 返回值，组件结构不变
