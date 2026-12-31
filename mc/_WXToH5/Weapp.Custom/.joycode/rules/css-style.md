# CSS / SCSS 编码规范

本文档汇总项目中所有与样式相关的硬性规范与约定。

---

## 1. CSS 嵌套层数

**CSS 嵌套不超过 3 层。**

---

## 2. 禁止使用 flex `gap` 属性

在 CSS 中**禁止使用** `gap`、`row-gap`、`column-gap` 属性。

**Why:** 微信小程序低版本基础库对 flex gap 兼容性不足,可能导致布局异常。

**How to apply:** 需要设置 flex 子元素间距时,改用 `margin-top` / `margin-bottom` / `margin-left` / `margin-right` 实现。

---

## 3. SCSS 编译规则

编译验证时只使用 `scss` 文件,**不要生成 `wxss` 文件**。项目中样式文件统一使用 `.scss` 格式。

**Why:** 用户明确要求用 scss 不用 wxss,项目构建工具会自动处理 scss → wxss 的转换。

**How to apply:** 写样式时直接写 `.scss` 文件,编译验证时检查 scss 语法正确即可,不需要手动执行 sass 命令生成 `.wxss`。

---

## 4. CSS 类名缩短规范(card-level-swiper 组件已验证)

**前缀规则:**

| 前缀 | 含义 |
|------|------|
| `cs-` | card-swiper(卡片轮播区) |
| `lv-` | level(等级导航栏) |
| `cs-up-` | card-swiper upgrade(升级区) |
| `cs-pv-` | card-swiper privilege(权益区) |

**修饰符缩短:**

| 短 | 长 |
|----|----|
| `--cur` / `--past` / `--fut` | `--current` / `--past` / `--future` |
| `-txt` | `-text` |
| `-w` / `-f` | `-wrap` / `-fill` |
| `-prog` | `-progress` |
| `-img` | `-image` |

**Why:** 小程序 wxml 中类名会编译进包体积,短类名减少包大小;且 wxml 模板中动态类名拼接更简洁易读。

**How to apply:** 新天地V3 会员权益模块组件统一使用此前缀体系;其他模块可参考此思路但不必强制一致。

---

## 5. 弹窗/对话框高度策略

**弹窗不要写死 `height`，用 `min-height` + `max-height` + `overflow-y: auto`。**

**Why:** 弹窗内容量常因状态/数据动态变化（如含 `mode="widthFix"` 图片高度自适应），写死 height 会导致内容超出被截断、或内容少时空白浪费。底部按钮用 `position: absolute` 固定在高度写死的容器内尚可，但高度动态后按钮会与内容重叠。

**正确写法:**

```scss
.dialog {
  min-height: 788rpx;   // 设计稿最小高度，内容少时不塌缩
  max-height: 80vh;     // 内容多时可滚动
  overflow-y: auto;     // 超出滚动
}

.dialog-btn {
  margin: 48rpx auto 0;  // 流式布局，不用 absolute
}
```

**错误写法:**

```scss
.dialog {
  height: 788rpx;       // ❌ 写死高度
  overflow: hidden;     // ❌ 内容被截断
}

.dialog-btn {
  position: absolute;   // ❌ 高度动态后错位
  bottom: 62rpx;
}
```