- [气泡位置计算规则](气泡位置计算规则.md) — 进度条上方气泡/标签位置计算通用规则，适用于升级进度条等场景

- [会员卡数据获取方法](会员卡数据获取.md) — home-member-card 组件会员名称/等级/积分/绿心/券数的真实接口来源与字段映射

- [配置中心 saveConfig/saveValue 分离机制](配置中心saveValue写值机制.md) — customv3 配置中心 schema 与 value 是两个独立接口——新增 value key 必须走 saveValue，saveConfig 只写 schema

- [新天地V3文章分类组件模式](新天地V3文章分类组件模式.md) — home-news / home-project-overview 等「文章分类驱动」首页横滑组件的标准实现模式(配置中心分类ID + getArticleList + 跳转链路)

- [新天地V3 CustomV3 接口数据层级](新天地V3自定义接口数据层级.md) — 新天地V3 Xtd3* 自定义接口(CustomV3ApiRes 格式)业务数据在 res.d.data 而非 res.d

- [dataset 命名小驼峰规范](dataset-naming-rule.md) — 微信小程序 WXML data-* 与 JS dataset 字段一律小驼峰，与 prop 的 kebab-case 区分；含 sourceType 别名映射需在取数和归一化两处都应用的踩坑经验

> **编码规范已迁移至** [`.joycode/rules/`](../rules/README.md)

- [docs/apis 是接口定义入口(按模块分子文件)](docs-apis接口定义入口.md) — 项目明确的接口定义统一登记在 docs/apis/，按业务模块拆分子 md 文件（如 gift.md / promotion.md），新增/确认接口须先查此目录

- [dataset 命名小驼峰规范](dataset-naming-rule.md) — 微信小程序 WXML data-* 与 JS dataset 字段一律小驼峰，与 prop 的 kebab-case 区分

- [通用 H5 跳转 URL 规范](url.md) — 项目内 H5 URL 统一用 getPageUrl 拼装(pre/next→domain/a/pre/mallId/next)，query 后置；源头 Mall/utils/route/routeConfig.js

- [配置中心集团层规则](配置中心集团层规则.md) — 跨商场共享的配置中心 key 应存集团层 MallID=10000，C端读取时固定传 MallID=10000

- [活动价格处理口径(PayType 分流)](活动价格处理口径.md) — 活动报名费用(积分/金额/混合/免费)统一按接口 PayType 字段分流的官方口径,及字段来源

- [光环集团绿色出行配置greenInfoConfig](光环集团绿色出行配置.md) — 光环集团 userCenterGreenInfo 组件 H5 跳转地址已改为配置中心 configList2 体系(key=greenInfoConfig),正式环境已落地

- [图片预加载用隐藏mc-image而非wx.getImageInfo](图片预加载用隐藏mc-image.md) — 小程序内预加载远程图片进缓存时,wx.getImageInfo 对部分域名会跨域失败,应改用隐藏渲染的 mc-image 组件预渲染

- [scroll-view 隐藏滚动条](scroll_view_hide_scrollbar.md) — scroll-view 隐藏滚动条用 wxml 属性 show-scrollbar={{false}} + enhanced，不用 CSS ::-webkit-scrollbar

- [创建小程序模板前需先上传草稿](发布模板需先上传草稿.md) — mp-mcp createTemplate 依赖微信草稿库已存在对应版本，需先上传草稿再创建模板

- [新天地V3商户子分类独立接口](新天地V3商户子分类独立接口.md) — 新天地V3 views/shop/index 子分类加载路径——必须通过 shop/GetListMallSubCategory 异步拉取，不能从 GetListMallCategory 返回值的 SubList 字段直接读

- [路由规则顺序与结尾锚定](路由规则顺序与结尾锚定.md) — 多子页面模块的路由配置：子页面路由必须放主页前、主页规则用 `(?:\?|$)` 锚定结尾，否则 goRoutePage 会误匹配子页面 URL 始终跳主页
- [commonBehavior 展开不注入实例方法](common-behavior-spread.md) — `Behavior({...common})` 顶层展开的 isLogin/formatImgUrl 等会被忽略，组件需 `import common` 后用 `common.xxx()` 调用
- [identityIcon slot 改造不能丢 card-main](identityIcon-component.md) — 珠光集团 UserInfoStyle==5 identityIcon slot 改造须保留 `.card-main` 包裹层，不能删掉用 `.identity-icon-list` 替代
- [多页面共享样式需完整同步](multi-page-style-sync.md) — 珠光集团 home/center 双页面共享样式同步时须完整读取源文件逐块同步，不能只挑部分选择器
- [aibee 分包合并去重 + aibee.json 带注释解析](aibee-subpackage-merge.md) — aibee_sdk 构建钩子合并分包前须按 root 去重，aibee.json 带 //注释须用 strip-json-comments 解析
- [小程序 CSS 背景图需上传 CDN](小程序CSS背景图CDN上传.md) — 小程序 wxss background-image 不支持本地路径，大图上传 CDN 用 URL，小图标用 base64
