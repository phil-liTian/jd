# 天环广场配置驱动组件案例

## 案例背景

- **配置 Key**: `THHomeConfig`
- **MallID**: 11916
- **商场**: 天环广场
- **环境**: 正式 (mp.mallcoo.cn)

## 配置结构

### 首页 Logo（配置中心）
- `logo` (image) - 首页 Logo 图片

### 集团切换（globalData）
- mc-mall-tab 从 `getApp().globalData.mallInfoList` 提取商场列表生成 Tab
- 多于 1 个商场时显示切换 Tab

## 涉及组件

1. **mc-home-logo** - 导航栏 Logo 组件,固定在顶部,从配置中心读取 logo
2. **mc-mall-tab** - 集团切换 Tab,从 globalData.mallInfoList 动态生成

## 关键改造点

1. **navBarHeight 动态计算**: 使用 `wx.getMenuButtonBoundingClientRect()` 计算
2. **数据来源分离**: Logo 走配置中心,集团切换走 globalData
3. **降级容错**: Logo 配置读取失败不影响页面渲染
4. **页面接入**: 在 `index.json` 注册组件 + `index.wxml` 引入 template + 直接使用组件标签

## 文件结构

```
custom/天环广场/extra/
├── apis/config.js              # getAppConfig 封装(固定 MallID=11916)
├── components/
│   ├── mc-home-logo/           # Logo 组件(配置中心)
│   │   ├── index.js
│   │   ├── index.json
│   │   ├── index.scss
│   │   └── index.wxml
│   └── mc-mall-tab/            # 集团切换 Tab(globalData)
│       ├── index.js
│       ├── index.json
│       ├── index.scss
│       └── index.wxml
└── template/
    ├── mcHomeLogoCCode.wxml    # Logo 模板壳
    └── mcMallTabCCode.wxml     # Tab 模板壳
```
