---
name: common-components
description: Use when developers need to use common UI components in WeChat mini-program projects, including popups, dialogs, loading, image components, form components, navigation components, and shopping-related components.
---

# Common Components

微信小程序项目常用组件完整指南。

## ⚠️ 重要提示

**在创建或使用任何组件之前,务必:**
1. 先 `node bin/wxa.js status` 查当前商场真实存在的组件（基于文件系统，不靠记忆）
2. 查看对应组件的 reference 文档了解详细用法

## 组件分类

### 基础组件 (Mall/components)

| 组件 | 用途 | 详细文档 |
|-----|------|---------|
| **mc-dialog** | 对话框/模态框 | [references/dialog.md](references/dialog.md) |
| **mc-confirm** | 确认框 | [references/confirm.md](references/confirm.md) |
| **mc-loading** | 加载提示 | [references/loading.md](references/loading.md) |
| **mc-empty** | 空状态提示 | [references/empty.md](references/empty.md) |
| **mc-toast** | 轻提示 | 内置组件 |

### 表单组件

| 组件 | 用途 | 详细文档 |
|-----|------|---------|
| **mc-delinput** | 删除输入框 | [references/delinput.md](references/delinput.md) |
| **mc-search** | 搜索框 | [references/search.md](references/search.md) |
| **mc-switch** | 开关 | [references/switch.md](references/switch.md) |
| **mc-uploadImg** | 图片上传 | [references/uploadImg.md](references/uploadImg.md) |
| **mc-areacode-picker** | 区号选择器 | [references/areacode-picker.md](references/areacode-picker.md) |
| **mc-datetime-picker** | 日期时间选择器 | [references/datetime-picker.md](references/datetime-picker.md) |
| **mc-calendar** | 日历 | [references/calendar.md](references/calendar.md) |

### 导航组件

| 组件 | 用途 | 详细文档 |
|-----|------|---------|
| **mc-navbar** | 导航栏 | [references/navbar.md](references/navbar.md) |
| **mc-float-navi** | 浮动导航 | [references/float-navi.md](references/float-navi.md) |
| **mc-floatnavi-global** | 全局浮动导航 | [references/floatnavi-global.md](references/floatnavi-global.md) |

### 展示组件

| 组件 | 用途 | 详细文档 |
|-----|------|---------|
| **mc-swiper** | 轮播图 | [references/swiper.md](references/swiper.md) |
| **mc-marquee** | 跑马灯 | [references/marquee.md](references/marquee.md) |
| **mc-richtext** | 富文本 | [references/richtext.md](references/richtext.md) |
| **mc-star** | 星级评分 | [references/star.md](references/star.md) |
| **mc-countdown** | 倒计时 | [references/countdown.md](references/countdown.md) |

### ⭐ 扩展组件

> **推荐优先使用扩展组件，功能更完善、维护更及时**
> **真实位置因组件而异——用 `node bin/wxa.js status` 查当前商场真实存在的组件，别凭记忆假设。**

| 组件 | 用途 | 真实位置 | 文档 |
|-----|------|---------|------|
| **mc-image** | 增强图片组件 | ✅ 共享层 `custom/定制通用文件夹/extra/components/mc-image` | [references/image.md](references/image.md) |
| **mc-confirm** | 增强确认框 | ✅ 共享层 `custom/定制通用文件夹/extra/components/mc-confirm` | [references/confirm-enhanced.md](references/confirm-enhanced.md) |
| **mc-switch** | 开关 | ✅ 共享层 `custom/定制通用文件夹/extra/components/mc-switch` | [references/switch.md](references/switch.md) |
| **memberQrcode** | 会员二维码 | ✅ 共享层 `custom/定制通用文件夹/extraComponents/memberQrcode`（注意是 **extraComponents/** 非 extra/components/） | [references/memberQrcode.md](references/memberQrcode.md) |
| **mc-popup** | 通用弹窗 | ⚠️ **不在共享层**，仅部分商场 `custom/{商场}/extra/components/mc-popup`（步步高星城天地 / 君超中心 / 重庆IFS 等）；用前先 `wxa status` 确认 | [references/popup.md](references/popup.md) |

## 快速开始

### 快速参考

查看 [组件快速参考](references/quick-reference.md) 获取常用组件的引入方式和基本用法。

### 1. 在页面 JSON 中引入组件

```json
{
  "usingComponents": {
    "mc-dialog": "/components/mc-dialog/mc-dialog",
    "mc-loading": "/components/mc-loading/mc-loading",
    "mc-empty": "/components/mc-empty/mc-empty"
  }
}
```

### 2. 在 WXML 中使用

```xml
<!-- 对话框 -->
<mc-dialog visible="{{dialogVisible}}" title="提示" bind:confirm="handleConfirm">
  这是对话框内容
</mc-dialog>

<!-- 加载提示 -->
<mc-loading visible="{{loading}}"></mc-loading>

<!-- 空状态 -->
<mc-empty type="nodata" message="暂无数据"></mc-empty>
```

### 3. 在 JS 中控制

```javascript
Page({
  data: {
    dialogVisible: false,
    loading: false
  },
  
  showDialog() {
    this.setData({ dialogVisible: true })
  },
  
  handleConfirm() {
    this.setData({ dialogVisible: false })
  }
})
```

## 最佳实践

### 1. 组件引入

```javascript
// ✅ 推荐: 在页面 JSON 中按需引入
{
  "usingComponents": {
    "mc-dialog": "/components/mc-dialog/mc-dialog"
  }
}

// ❌ 不推荐: 全局引入所有组件(增加包体积)
```

### 2. 组件命名

```xml
<!-- ✅ 推荐: 使用组件原名 -->
<mc-dialog></mc-dialog>

<!-- ❌ 不推荐: 自定义别名 -->
<my-dialog></my-dialog>
```

### 3. 事件处理

```javascript
// ✅ 推荐: 使用 bind 语法
<mc-dialog bind:confirm="handleConfirm"></mc-dialog>

// ❌ 不推荐: 使用 bindconfirm
<mc-dialog bindconfirm="handleConfirm"></mc-dialog>
```

### 4. 属性传递

```xml
<!-- ✅ 推荐: 使用数据绑定 -->
<mc-empty message="{{emptyMessage}}"></mc-empty>

<!-- ❌ 不推荐: 直接写字符串 -->
<mc-empty message="暂无数据"></mc-empty>
```

## ⚠️ 常见错误 (Red Flags)

**如果你发现自己正在做以下事情,立即停止并查看现有组件:**

### 🚫 错误1: 重复创建已有组件
```javascript
// ❌ 错误 - 不检查就创建新弹窗组件
Component({
  properties: { visible: Boolean },
  methods: { /* 自己实现弹窗逻辑 */ }
})

// ✅ 正确 - 使用现有组件
// 在页面 JSON 中:
{
  "usingComponents": {
    "mc-dialog": "/components/mc-dialog/mc-dialog"
  }
}
```

**合理化借口 vs 现实:**
| 借口 | 现实 |
|------|------|
| "自己写更简单" | 现成组件经过验证,节省大量时间 |
| "查文档太慢" | 创建新组件+测试需要更长时间 |
| "现有组件不完全满足需求" | 扩展组件功能更强大,可自定义样式 |

### 🚫 错误2: 不使用扩展组件
```xml
<!-- ❌ 错误 - 使用基础 image，没有懒加载 -->
<image src="{{url}}" mode="aspectFill" />

<!-- ✅ 正确 - 使用增强版 mc-image -->
<mc-image 
  src="{{url}}" 
  mode="aspectFill"
  lazy-load="{{true}}"
  error-img="/static/error.png"
/>
```

**为什么优先使用扩展组件:**
- ✅ 功能更完善 (懒加载、错误处理、占位图等)
- ✅ 维护更及时 (定制通用文件夹持续更新)
- ✅ 性能更优化 (经过多个项目验证)

### 🚫 错误3: 使用错误的引入路径
```json
{
  "usingComponents": {
    // ❌ 错误 - 使用相对路径，容易出错
    "mc-dialog": "../../../components/mc-dialog/mc-dialog",
    
    // ✅ 正确 - 使用绝对路径
    "mc-dialog": "/components/mc-dialog/mc-dialog"
  }
}
```

**路径规则:**
- 基础组件: `/components/{组件名}/{组件名}`
- 扩展组件: `/extra/components/{组件名}/index`

### 🚫 错误4: 全局引入所有组件
```json
// ❌ 错误 - 在 app.json 中全局引入
{
  "usingComponents": {
    "mc-dialog": "/components/mc-dialog/mc-dialog",
    "mc-loading": "/components/mc-loading/mc-loading",
    // 引入所有组件...
  }
}

// ✅ 正确 - 在页面 JSON 中按需引入
{
  "usingComponents": {
    "mc-dialog": "/components/mc-dialog/mc-dialog"
  }
}
```

**为什么不要全局引入:**
- 增加小程序包体积
- 影响首屏加载速度
- 可能导致组件冲突

### 🚫 错误5: 直接修改组件源码
```scss
// ❌ 错误 - 直接修改组件内部样式
.mc-dialog {
  background: red !important; // 强制覆盖
}

// ✅ 正确 - 使用 externalClasses 或 custom-class
<mc-dialog custom-class="my-dialog" />

// 页面样式
.my-dialog {
  background: red;
}
```

**自定义样式的正确方式:**
1. 使用组件提供的 `custom-class` 属性
2. 使用组件的 `externalClasses` 属性
3. 修改组件的样式隔离配置 (styleIsolation)

### 🚫 错误6: 使用错误的事件绑定
```xml
<!-- ❌ 错误 - 使用旧语法 -->
<mc-dialog bindconfirm="handleConfirm"></mc-dialog>

<!-- ✅ 正确 - 使用推荐语法 -->
<mc-dialog bind:confirm="handleConfirm"></mc-dialog>
```

**事件绑定规范:**
- 推荐: `bind:事件名` (冒号语法，更清晰)
- 不推荐: `bind事件名` (旧语法，可读性差)

## 组件选择决策图

```
需要使用组件?
    ↓
查看组件分类表格 → 找到合适的组件?
    ↓                      ↓
   是                     否 → 查看扩展组件
    ↓                           ↓
阅读 reference 文档            找到合适的组件?
    ↓                      ↓      ↓
在页面 JSON 引入              是     否 → 评估是否真的需要新组件
    ↓                      ↓
在 WXML 使用           阅读文档并使用
```

## 常见问题

**Q: 如何查找组件的使用方法?**
A: 查看对应的 reference 文档,或查看组件目录下的 README.md

**Q: 组件样式冲突怎么办?**
A: 使用组件的 `externalClasses` 属性,或修改组件的样式隔离配置。详见[常见错误5](#错误5-直接修改组件源码)

**Q: 如何自定义组件样式?**
A: 通过组件的 `custom-class` 属性或 `externalClasses` 传入自定义样式类。详见[常见错误5](#错误5-直接修改组件源码)

**Q: 组件如何触发页面事件?**
A: 使用 `this.triggerEvent('eventName', detail)` 触发自定义事件

**Q: 基础组件和扩展组件如何选择?**
A: 优先使用扩展组件，功能更完善。详见[扩展组件](#-扩展组件-custom定制通用文件夹extra)

**Q: 为什么推荐使用绝对路径?**
A: 绝对路径更清晰，不受文件位置影响，避免路径错误。详见[常见错误3](#错误3-使用错误的引入路径)

## 组件开发规范

### 目录结构

```
mc-component/
├── mc-component.js      # 组件逻辑
├── mc-component.json    # 组件配置
├── mc-component.wxml    # 组件模板
└── mc-component.scss    # 组件样式
```

### 命名规范

- **组件名**: 小写字母 + 连字符 (如: `mc-dialog`)
- **属性名**: 小驼峰命名 (如: `visible`, `showCancel`)
- **事件名**: 小写字母 + 连字符 (如: `bind:confirm`)

## 相关文件

- **基础组件目录**: `Mall/components/`
- **扩展组件目录**: `custom/定制通用文件夹/extra/components/`
- **扩展组件目录2**: `custom/定制通用文件夹/extraComponents/`