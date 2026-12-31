## ADDED Requirements

### Requirement: 未登录背景图从配置中心读取
mc-home-user 组件在未登录状态下 SHALL 从配置中心 `THHomeConfig` 读取 `nologinbg` 字段作为背景图 URL。

#### Scenario: 配置中心有未登录背景图
- **WHEN** 用户未登录且配置中心 `THHomeConfig.nologinbg` 有值
- **THEN** 用户信息卡片区域展示该配置图片作为背景

#### Scenario: 配置中心无未登录背景图
- **WHEN** 用户未登录且配置中心 `THHomeConfig.nologinbg` 为空
- **THEN** 用户信息卡片区域展示 CSS 中硬编码的默认背景图

#### Scenario: 配置读取失败
- **WHEN** 用户未登录且配置中心请求失败（网络错误/接口异常）
- **THEN** 用户信息卡片区域展示 CSS 默认背景图，控制台输出 warn 日志，无用户可感知报错

### Requirement: 已登录背景图按卡级从配置中心匹配
mc-home-user 组件在已登录状态下 SHALL 从配置中心 `THHomeConfig.cardbglist` 列表中按当前用户的 `CardLevel` 值匹配对应背景图。

#### Scenario: CardLevel 精确匹配
- **WHEN** 用户已登录且 MallCard/Get 接口返回 CardLevel 值在 `cardbglist` 中有 `cardlevel` 字段完全匹配的项
- **THEN** 用户信息卡片展示该匹配项的 `bg` 字段图片作为背景

#### Scenario: CardLevel 无匹配项
- **WHEN** 用户已登录且 CardLevel 值在 `cardbglist` 中无匹配
- **THEN** 使用 `cardbglist` 列表第一项的 `bg` 图片作为降级背景

#### Scenario: cardbglist 为空
- **WHEN** 用户已登录且 `cardbglist` 列表为空或不存在
- **THEN** 不设置 inline style 背景图，走 CSS 默认样式

### Requirement: 配置结构支持运营自由增删卡级
配置中心 `THHomeConfig` 的 `cardbglist` 字段 SHALL 为 list 类型，运营可在后台自由添加/删除/排序卡级背景图项。

#### Scenario: 运营新增卡级背景图
- **WHEN** 运营在配置后台 `THHomeConfig` 的 `cardbglist` 中新增一行，填写 cardlevel 和上传 bg 图片
- **THEN** 对应 CardLevel 的用户在小程序中看到新配置的背景图

#### Scenario: 运营删除某卡级
- **WHEN** 运营删除 `cardbglist` 中某一行
- **THEN** 该卡级用户降级到列表第一项背景图

### Requirement: 单次请求覆盖全部首页配置
mc-home-user 组件 SHALL 通过 `getAppConfig('THHomeConfig')` 单次请求获取背景图配置，与 mc-home-logo 组件共享同一请求缓存（通过 `isSavePromise` 机制）。

#### Scenario: 多组件共享请求
- **WHEN** mc-home-logo 和 mc-home-user 同时调用 `getAppConfig('THHomeConfig')`
- **THEN** 仅发出一次网络请求（5s 内 promise 缓存共享）
