# 任务列表: yitiport-home-config-components

## 准备阶段
- [x] 设置开发环境（分支 `feature/yitiport-home-anim` 已创建）
- [x] 从 Mall 拉取最新 home/index（ submodule updated to 80b3fb62d）
- [x] 获取 Figma 设计稿各区块 node ID（12 个组件全部确认）
- [x] 创建 joyspec 文档（proposal/spec/design/tasks）

## 实施阶段

### 第一阶段: 首页基础 + Mock 数据
- [x] 1.1: 从 `Mall/views/home/index/` 拷贝创建 `custom/颐堤港/views/home/index_c/` 四件套 + custom.js
- [x] 1.2: 创建 `extra/mock/homeMock.js` 统一 mock 数据文件（含 12 个组件的 mock 数据）

### 第二阶段: 导航栏组件
- [x] 2.1: 创建 `mc-nav-logo` 组件（太古坊logo，154×90）+ 模板 `ydgNavLogoCCode.wxml`
- [x] 2.2: 创建 `mc-nav-search` 组件（搜索框，204×68，白底棕框）+ 模板 `ydgNavSearchCCode.wxml`
- [x] 2.3: 注册到首页 index.json + index.wxml

### 第三阶段: 用户信息组件
- [x] 3.1: 重写 `mc-home-userinfo` 组件（登录信息 + 6 快捷按钮 + 液态玻璃背景）
- [x] 3.2: 实现 4 种按钮类型非对称布局（type1/2/3/4）
- [x] 3.3: 创建模板 `ydgUserinfoCCode.wxml` 并注册

### 第四阶段: 品牌推荐组件（3 个独立）
- [x] 4.1: 创建 `mc-brand-shopping`（购物精选，弧形文字图片）+ 模板
- [x] 4.2: 创建 `mc-brand-delicacy`（珍馐美味，弧形文字图片）+ 模板
- [x] 4.3: 创建 `mc-brand-exclusive`（会员臻享礼遇，弧形文字图片）+ 模板
- [x] 4.4: 注册到首页 index.json + index.wxml

### 第五阶段: 商品横滑组件（3 个独立）
- [x] 5.1: 创建 `mc-product-food`（风味美食，标题左对齐）+ 模板
- [x] 5.2: 创建 `mc-product-fashion`（潮流风尚，标题右对齐镜像）+ 模板
- [x] 5.3: 创建 `mc-product-tech`（科技生活，标题左对齐）+ 模板
- [x] 5.4: 注册到首页 index.json + index.wxml

### 第六阶段: 资讯卡组件
- [x] 6.1: 创建 `mc-news-card` 组件（横滑资讯卡，底部文字覆盖）+ 模板
- [x] 6.2: 注册到首页 index.json + index.wxml

### 第七阶段: 底部 Logo 组件
- [x] 7.1: 创建 `mc-footer-logo` 组件（太古地产 logo + 返回顶部）+ 模板
- [x] 7.2: 注册到首页 index.json + index.wxml

### 第八阶段: 固定菜单组件
- [x] 8.1: 创建 `mc-tab-bar` 组件（左3固定 + 右1动态可展开）+ 模板
- [x] 8.2: 注册到首页 index.json + index.wxml

### 第九阶段: 首页集成
- [x] 9.1: 首页 `index.wxml` 导入所有 12 个新模板
- [x] 9.2: 首页 `index.json` 注册所有 12 个新组件
- [x] 9.3: 首页 `index.js` 加载 mock 数据并传给各组件

### 第十阶段: mp-mcp 后台注册
- [x] 10.1: 在 mp-mcp（prod, mallId=11944）注册 12 个组件 ✅ 全部成功
- [x] 10.2: 在 mp-mcp（dev, mallId=10232）注册 12 个组件 ✅ 全部成功

### 第十一阶段: 配置脚本 + 图片
- [x] 11.1: 更新 `temp/init-ydgCustomComponent-config.py` 新增 12 个组件 config items
- [x] 11.2: 从 Figma 导出图片资源 ✅ 19 个设计素材 + 1 个品牌主图已导出并上传 CDN
- [x] 11.3: 替换组件中的 placeholder 图片为真实图片 URL ✅ homeMock.js 已更新所有 CDN URL，组件 JS/WXML/SCSS 已更新

## 验证阶段
- [x] 手动检查 WXML 结构是否还原设计稿
- [x] 手动检查 rpx 换算（750 设计稿，1px=1rpx）
- [x] 手动检查编码规范（mc-image/view 包裹、禁 text、禁 gap、禁标签选择器）
- [x] 手动检查模板注册完整性（templateMapping_c.js 14条 + index.json + index.wxml）
- [x] 告知开发者手工编译验证

## 文档阶段
- [x] 确认 joyspec 文档完整（proposal/spec/design/tasks）
- [ ] 归档 joyspec change

---
*完成后使用 /joyspec:archive 归档此变更*
