# 珠光集团配置驱动组件案例

## 案例背景

- **配置 Key**: `zhuguangHomeConfig`
- **MallID**: 11916
- **环境**: 正式 (mp.mallcoo.cn)
- **后台地址**: https://mp.mallcoo.cn/a/custom/common/ConfigDetail2/zhuguangHomeConfig?MallID=11916

## 配置结构

### Tab 1 - 公共组件
- `logoList` (list) - 商场 Logo 列表
  - 子项: `mallId` (input) + `logo` (image)
- `bgImage` (image) - 会员卡背景图

### Tab 2 - 活动组件
- `tabs` (list) - 活动 Tab 列表
  - 子项: `label` (input) + `sourceType` (select)
  - sourceType 选项: promotion / coupon / activity / gift / sns

## 涉及组件

1. **switchMall** - 商场切换组件,读取 `logoList` 合并商场 Logo
2. **memberCard** - 会员卡组件,读取 `bgImage` 设置背景图
3. **activity** - 活动组件,读取 `tabs` 动态生成 Tab 并按 sourceType 路由取数

## 文件说明

- `switchMall.js` - switchMall 组件核心改造代码片段
- `memberCard.js` - memberCard 组件核心改造代码片段
- `activity.js` - activity 组件核心改造代码片段
- `activity.wxml` - activity 组件 wxml 核心结构片段

## 关键改造点

1. **配置读取**: 使用 `getZhuguangHomeConfig()` 统一读取配置
2. **降级容错**: 所有配置读取失败时保留默认数据,仅 `console.warn`
3. **先渲染后合并**: switchMall 先渲染 `globalData.mallInfoList`,再异步合并 Logo
4. **UI 复用**: activity 组件中 promotion 与 gift 共用三列小卡片 UI