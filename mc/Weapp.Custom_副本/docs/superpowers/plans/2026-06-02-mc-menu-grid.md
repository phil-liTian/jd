# mc-menu-grid 组件实现计划

> **面向 AI 代理的工作者：** 必需子技能：使用 superpowers:subagent-driven-development（推荐）或 superpowers:executing-plans 逐任务实现此计划。步骤使用复选框（`- [ ]`）语法来跟踪进度。

**目标：** 将天环广场首页金刚区 template 改造为独立 Component，支持多行横滑 + 动态滚动条指示器

**架构：** 新建 `mc-menu-grid` 组件接收现有 `data` 对象，内部用 scroll-view 实现横滑，通过 SelectorQuery 判断是否超屏来控制滚动条显示。原 template 文件改为薄包装引用组件。

**技术栈：** 微信小程序原生 Component + SCSS + scroll-view

---

## 文件结构

| 文件 | 操作 | 职责 |
|------|------|------|
| `custom/天环广场/extra/components/mc-menu-grid/index.json` | 创建 | 组件声明 |
| `custom/天环广场/extra/components/mc-menu-grid/index.js` | 创建 | 组件逻辑（超屏检测、滚动进度、跳转） |
| `custom/天环广场/extra/components/mc-menu-grid/index.wxml` | 创建 | 组件模板（scroll-view + 图标 + 滚动条） |
| `custom/天环广场/extra/components/mc-menu-grid/index.scss` | 创建 | 组件样式 |
| `custom/天环广场/extra/template/menuCCode.wxml` | 修改 | 改为薄包装引用组件 |
| `custom/天环广场/views/home/index_c/index.json` | 修改 | 注册 mc-menu-grid 组件 |
| `custom/天环广场/views/home/index_c/index.wxml` | 修改 | 导入新 template 路径 |

---

### 任务 1：创建组件骨架文件

**文件：**
- 创建：`custom/天环广场/extra/components/mc-menu-grid/index.json`
- 创建：`custom/天环广场/extra/components/mc-menu-grid/index.js`
- 创建：`custom/天环广场/extra/components/mc-menu-grid/index.wxml`
- 创建：`custom/天环广场/extra/components/mc-menu-grid/index.scss`

- [ ] **步骤 1：创建 index.json**

```json
{
  "component": true,
  "usingComponents": {}
}
```

- [ ] **步骤 2：创建 index.js 骨架**

```javascript
const common = require('../../../utils/common.js')

Component({
  options: {
    addGlobalClass: true,
  },
  properties: {
    data: { type: Object, value: {} },
  },
  data: {
    showScrollbar: false,
    scrollProgress: 0,
  },
  lifetimes: {
    attached() {
      this.checkOverflow()
    },
  },
  methods: {
    checkOverflow() {
      setTimeout(() => {
        const query = this.createSelectorQuery()
        query.select('.scroll-wrap').boundingClientRect()
        query.select('.scroll-content').boundingClientRect()
        query.exec(([container, content]) => {
          if (container && content) {
            this._containerWidth = container.width
            this._contentWidth = content.width
            this.setData({
              showScrollbar: content.width > container.width,
            })
          }
        })
      }, 300)
    },
    onScroll(e) {
      const { scrollLeft, scrollWidth } = e.detail
      const clientWidth = this._containerWidth || 0
      const maxScroll = scrollWidth - clientWidth
      if (maxScroll > 0) {
        this.setData({
          scrollProgress: scrollLeft / maxScroll,
        })
      }
    },
    onIconTap(e) {
      const { url } = e.currentTarget.dataset
      if (url) {
        common.goRoutePage(url)
      }
    },
  },
})
```

- [ ] **步骤 3：创建 index.wxml**

```xml
<view class="menu-grid" style="{{data.BgPhoto ? 'background-image: url(' + data.BgPhoto + ')' : ''}};{{data.BgColor ? 'background-color: ' + data.BgColor : ''}};">
  <!-- 非横滑模式 -->
  <view class="grid-wrap" wx:if="{{data.RevealEffect !== 2}}">
    <view class="grid-icons {{data.cssCol}}">
      <view
        class="grid-icon"
        wx:for="{{data.MenuItemList}}"
        wx:key="index"
        data-url="{{item.Url}}"
        bindtap="onIconTap"
      >
        <image class="grid-icon-pic" src="{{item.Photo}}" mode="aspectFill" />
        <text class="grid-icon-text" style="{{data.FontColor ? 'color:' + data.FontColor : ''}}">{{item.Name}}</text>
      </view>
    </view>
  </view>

  <!-- 横滑模式 -->
  <scroll-view
    wx:else
    class="scroll-wrap"
    scroll-x
    enhanced
    show-scrollbar="{{false}}"
    bindscroll="onScroll"
  >
    <view class="scroll-content">
      <view class="scroll-row" wx:for="{{data.rows}}" wx:key="index" wx:for-item="row">
        <view
          class="grid-icon"
          wx:for="{{row.MenuItemList}}"
          wx:for-index="iconIdx"
          wx:for-item="item"
          wx:key="iconIdx"
          data-url="{{item.Url}}"
          bindtap="onIconTap"
        >
          <image class="grid-icon-pic" src="{{item.Photo}}" mode="aspectFill" />
          <text class="grid-icon-text" style="{{data.FontColor ? 'color:' + data.FontColor : ''}}">{{item.Name}}</text>
        </view>
      </view>
    </view>
  </scroll-view>

  <!-- 滚动条 -->
  <view class="scrollbar-area" wx:if="{{showScrollbar}}">
    <text class="scrollbar-hint">向左滑动查看更多</text>
    <view class="scrollbar-track">
      <view class="scrollbar-thumb" style="left: {{scrollProgress * 100}}%;" />
    </view>
  </view>
</view>
```

- [ ] **步骤 4：创建 index.scss**

```scss
.menu-grid {
  position: relative;
  background-repeat: no-repeat;
  background-size: 100% auto;
}

// 非横滑网格
.grid-wrap {
  padding: 16rpx 0;
}

.grid-icons {
  display: flex;
  flex-wrap: wrap;
}

.grid-icons.col-3 .grid-icon { width: 33.333%; }
.grid-icons.col-4 .grid-icon { width: 25%; }
.grid-icons.col-5 .grid-icon { width: 20%; }

// 横滑模式
.scroll-wrap {
  width: 100%;
  white-space: nowrap;
}

.scroll-content {
  display: inline-block;
}

.scroll-row {
  display: flex;
  white-space: nowrap;
}

// 图标
.grid-icon {
  display: inline-flex;
  flex-direction: column;
  align-items: center;
  padding: 16rpx 0;
  width: 20%;
  box-sizing: border-box;
  flex-shrink: 0;
}

.grid-icon-pic {
  width: 90rpx;
  height: 90rpx;
  border-radius: 50%;
}

.grid-icon-text {
  display: block;
  margin-top: 24rpx;
  font-size: 22rpx;
  color: rgb(89, 89, 89);
  line-height: 1;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  max-width: 100%;
  text-align: center;
}

// 滚动条区域
.scrollbar-area {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 16rpx 0 24rpx;
}

.scrollbar-hint {
  font-size: 19rpx;
  font-weight: 500;
  color: #808080;
  line-height: 1;
}

.scrollbar-track {
  position: relative;
  width: 200rpx;
  height: 4rpx;
  background-color: #ffffff;
  margin-top: 18rpx;
  border-radius: 2rpx;
}

.scrollbar-thumb {
  position: absolute;
  top: -2rpx;
  width: 80rpx;
  height: 8rpx;
  background-color: rgb(138, 112, 72);
  border-radius: 4rpx;
  transition: left 0.1s linear;
}
```

- [ ] **步骤 5：Commit**

```bash
git add custom/天环广场/extra/components/mc-menu-grid/
git commit -m "feat(天环广场): 新建 mc-menu-grid 金刚区组件骨架"
```

---

### 任务 2：修改 Template 包装 + 注册组件

**文件：**
- 修改：`custom/天环广场/extra/template/menuCCode.wxml`
- 修改：`custom/天环广场/views/home/index_c/index.json`
- 修改：`custom/天环广场/views/home/index_c/index.wxml`

- [ ] **步骤 1：修改 menuCCode.wxml 为薄包装**

将 `custom/天环广场/extra/template/menuCCode.wxml` 全部内容替换为：

```xml
<template name="menuCCode">
  <mc-menu-grid data="{{data}}" />
</template>
```

- [ ] **步骤 2：在首页 index.json 注册组件**

在 `custom/天环广场/views/home/index_c/index.json` 的 `usingComponents` 末尾添加：

```json
"mc-menu-grid": "/extra/components/mc-menu-grid/index"
```

完整 diff（在 `"mc-mall-tab"` 行之后添加）：

```diff
     "mc-home-logo": "/extra/components/mc-home-logo/index",
-    "mc-mall-tab": "/extra/components/mc-mall-tab/index"
+    "mc-mall-tab": "/extra/components/mc-mall-tab/index",
+    "mc-menu-grid": "/extra/components/mc-menu-grid/index"
```

- [ ] **步骤 3：确认首页 index.wxml 的 template 导入**

首页 `index.wxml` 第 11 行已有：
```xml
<import src="/template/menuCCode.wxml"/>
```

由于构建系统会将 `custom/天环广场/extra/template/menuCCode.wxml` 覆盖到 `dist/template/menuCCode.wxml`（构建优先级：商场 extra > 定制通用 > Mall），所以无需修改导入路径。但需确认构建时此文件会被正确覆盖。

如果构建后 `dist/template/menuCCode.wxml` 仍然是原始版本，则需改为从 `/extra/template/` 导入：

```xml
<!-- 将第 11 行改为 -->
<import src="/extra/template/menuCCode.wxml"/>
```

并在 custom extra template 导入区添加对应注释。

- [ ] **步骤 4：Commit**

```bash
git add custom/天环广场/extra/template/menuCCode.wxml
git add custom/天环广场/views/home/index_c/index.json
git add custom/天环广场/views/home/index_c/index.wxml
git commit -m "feat(天环广场): menuCCode template 改为引用 mc-menu-grid 组件"
```

---

### 任务 3：横滑布局适配 + 每行图标数动态计算

**文件：**
- 修改：`custom/天环广场/extra/components/mc-menu-grid/index.js`
- 修改：`custom/天环广场/extra/components/mc-menu-grid/index.wxml`
- 修改：`custom/天环广场/extra/components/mc-menu-grid/index.scss`

- [ ] **步骤 1：完善 index.js 中横滑行宽度计算**

在 `properties` 中添加 observer，当 data 变化时重新计算列宽：

```javascript
properties: {
  data: {
    type: Object,
    value: {},
    observer(newVal) {
      if (newVal && newVal.RevealEffect === 2 && newVal.rows) {
        this.checkOverflow()
      }
    },
  },
},
```

在 `data` 中添加计算值：

```javascript
data: {
  showScrollbar: false,
  scrollProgress: 0,
  colCount: 5,
},
```

在 `lifetimes.attached` 中设置列数：

```javascript
attached() {
  const colCount = this.data.data.IndexMenuStyle || 5
  this.setData({ colCount })
  if (this.data.data.RevealEffect === 2) {
    this.checkOverflow()
  }
},
```

- [ ] **步骤 2：更新 index.wxml 横滑行中 icon 宽度**

scroll-row 中每个 grid-icon 添加动态宽度样式：

```xml
<view class="scroll-row" wx:for="{{data.rows}}" wx:key="index" wx:for-item="row">
  <view
    class="grid-icon"
    wx:for="{{row.MenuItemList}}"
    wx:for-index="iconIdx"
    wx:for-item="item"
    wx:key="iconIdx"
    style="width: calc(100vw / {{colCount}});"
    data-url="{{item.Url}}"
    bindtap="onIconTap"
  >
    <image class="grid-icon-pic" src="{{item.Photo}}" mode="aspectFill" />
    <text class="grid-icon-text" style="{{data.FontColor ? 'color:' + data.FontColor : ''}}">{{item.Name}}</text>
  </view>
</view>
```

- [ ] **步骤 3：更新 index.scss 横滑布局**

确保横滑行中的 icon 不换行，宽度由内联样式控制：

```scss
.scroll-row {
  display: flex;
  flex-wrap: nowrap;

  .grid-icon {
    flex-shrink: 0;
    width: 20%; // 默认值，被内联 style 覆盖
  }
}
```

- [ ] **步骤 4：Commit**

```bash
git add custom/天环广场/extra/components/mc-menu-grid/
git commit -m "feat(天环广场): mc-menu-grid 横滑布局适配动态列数"
```

---

### 任务 4：滚动条进度条定位优化

**文件：**
- 修改：`custom/天环广场/extra/components/mc-menu-grid/index.wxml`
- 修改：`custom/天环广场/extra/components/mc-menu-grid/index.scss`

- [ ] **步骤 1：用 transform 替代 left 实现滑块定位**

将 `index.wxml` 中滚动条滑块改为使用 `translateX`（性能更好）：

```xml
<view class="scrollbar-area" wx:if="{{showScrollbar}}">
  <text class="scrollbar-hint">向左滑动查看更多</text>
  <view class="scrollbar-track">
    <view class="scrollbar-thumb" style="transform: translateX({{scrollProgress * 150}}%);" />
  </view>
</view>
```

说明：`150%` = `(轨道宽度 - 滑块宽度) / 滑块宽度 × 100%`。轨道 200rpx，滑块 80rpx，最大移动距离 = 120rpx = 150% × 80rpx。

- [ ] **步骤 2：更新 scss 滑块样式**

```scss
.scrollbar-thumb {
  position: absolute;
  top: -2rpx;
  left: 0;
  width: 80rpx;
  height: 8rpx;
  background-color: rgb(138, 112, 72);
  border-radius: 4rpx;
  will-change: transform;
  transition: transform 0.05s linear;
}
```

- [ ] **步骤 3：Commit**

```bash
git add custom/天环广场/extra/components/mc-menu-grid/
git commit -m "feat(天环广场): mc-menu-grid 滚动条用 transform 优化性能"
```

---

### 任务 5：埋点 + 构建验证

**文件：**
- 修改：`custom/天环广场/extra/components/mc-menu-grid/index.js`
- 修改：`custom/天环广场/extra/components/mc-menu-grid/index.wxml`

- [ ] **步骤 1：添加埋点支持**

在 `index.js` 的 `onIconTap` 方法中添加埋点：

```javascript
onIconTap(e) {
  const { url, eventarg, iconname, iconurl } = e.currentTarget.dataset
  if (eventarg) {
    try {
      common.saAddEventArg(e.currentTarget.dataset)
    } catch (ex) {}
  }
  if (url) {
    common.goRoutePage(url)
  }
},
```

- [ ] **步骤 2：在 index.wxml 图标元素上补全埋点属性**

横滑模式的 icon view 添加 data 属性：

```xml
<view
  class="grid-icon"
  wx:for="{{row.MenuItemList}}"
  wx:for-index="iconIdx"
  wx:for-item="item"
  wx:key="iconIdx"
  style="width: calc(100vw / {{colCount}});"
  data-url="{{item.Url}}"
  data-eventarg="home_2_0_{{iconIdx + 1}}"
  data-iconname="{{item.Name}}"
  data-iconurl="{{item.Photo}}"
  bindtap="onIconTap"
>
```

非横滑模式同理：

```xml
<view
  class="grid-icon"
  wx:for="{{data.MenuItemList}}"
  wx:key="index"
  data-url="{{item.Url}}"
  data-eventarg="home_2_0_{{index + 1}}"
  data-iconname="{{item.Name}}"
  data-iconurl="{{item.Photo}}"
  bindtap="onIconTap"
>
```

- [ ] **步骤 3：构建并验证**

```bash
npm run build
```

验证项：
1. `dist/extra/components/mc-menu-grid/` 目录存在且包含 index.js/wxml/wxss/json
2. `dist/template/menuCCode.wxml` 内容为薄包装版本（`<mc-menu-grid data="{{data}}" />`）
3. 微信开发者工具打开 `dist/` 无编译错误

- [ ] **步骤 4：Commit**

```bash
git add custom/天环广场/extra/components/mc-menu-grid/
git commit -m "feat(天环广场): mc-menu-grid 埋点支持 + 构建验证通过"
```

---

## 自检结果

**规格覆盖度：**
- ✅ 金刚区横滑（scroll-view scroll-x）— 任务 1 步骤 3
- ✅ 多行布局 — 任务 1 步骤 3 (`data.rows` 循环)
- ✅ 每行图标数可配置 — 任务 3 (`colCount` 动态计算)
- ✅ 一屏内不显示滚动条 — 任务 1 步骤 2 (`checkOverflow`)
- ✅ 滚动条含文字+进度条 — 任务 1 步骤 3 + 任务 4
- ✅ 数据复用 MenuItemList — 任务 1 步骤 2 (properties.data)
- ✅ 图片 90×90rpx — 任务 1 步骤 4
- ✅ 样式参考 Deco 设计稿 — 任务 1 步骤 4
- ✅ 埋点保持 — 任务 5

**占位符扫描：** 无 TODO/TBD。

**类型一致性：** `checkOverflow`、`onScroll`、`onIconTap` 命名在所有任务中一致。`colCount`、`showScrollbar`、`scrollProgress` 在 JS 和 WXML 中一致。
