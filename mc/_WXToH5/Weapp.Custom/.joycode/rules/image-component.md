# 图片组件规范

- 禁止使用原生 `<image>` 标签,一律改用 `<mc-image>`。
- `<mc-image>` **必须**用 `<view>` 包裹,不可裸露使用。
- `json` 引入:

```json
"mc-image": "/extra/components/mc-image/index"
```

**正确写法:**

```xml
<view class="your-img-class">
  <mc-image src="{{url}}" mode="widthFix" lazy-load="{{true}}" />
</view>
```

**错误写法:**

```xml
<!-- 错误1:使用原生 image -->
<image src="{{url}}" mode="widthFix" />

<!-- 错误2:mc-image 缺少 view 包裹 -->
<mc-image src="{{url}}" mode="widthFix" />
```

**Why:** 项目统一使用 mc-image 组件(支持懒加载、占位图等增强能力),且裸露的 mc-image 在部分场景下布局会异常,需要 view 作为容器。

**背景图必须立即渲染(noLazyLoad):** 作为整屏/楼层背景的 `mc-image`(通常是绝对定位铺满父容器的底图)**必须传 `noLazyLoad` 属性**。

**Why:** `mc-image` 组件(`custom/定制通用文件夹/extra/components/mc-image/index.wxml`)默认走 `wx:else` 分支——先显示占位图/灰块,再用一个隐藏的 `no-show-image` 预加载,等 `bindload` 后才切换显示真实图。背景图若走此分支,首屏会先出现灰块再闪烁切换,体验差。传 `noLazyLoad` 会走组件的 `wx:if` 分支,直接立即渲染真实图,无占位延迟。

**How to apply:** 凡 `mc-image` 用于背景层(常见于 `position: absolute` 满铺、class 名含 `bg`/`background`/`travel-bg` 等),一律加 `noLazyLoad` 属性。普通内容图(商品图/文章封面/图标)不加,保留默认的懒加载+占位逻辑。

---

## widthFix 模式不要写死容器高度

**`mode="widthFix"` 时,容器只设 `width`,不设 `height`,让图片按原始宽高比自动撑开。**

**Why:** `widthFix` 的语义就是「宽度固定、高度按比例自适应」。若容器写死 `height`,与 widthFix 矛盾,图片要么被裁剪要么容器留白。

**正确写法:**

```scss
.img-wrapper {
  width: 400rpx;
  border-radius: 12rpx;
  overflow: hidden;
  /* 不设 height */
}
```

```xml
<view class="img-wrapper">
  <mc-image src="{{url}}" mode="widthFix" lazy-load="{{true}}" />
</view>
```

**错误写法:**

```scss
.img-wrapper {
  width: 400rpx;
  height: 240rpx; /* ❌ 与 widthFix 矛盾 */
}
```

**正确写法(背景图):**

```xml
<view class="floor-bg">
  <mc-image src="{{bgImage}}" mode="aspectFill" noLazyLoad />
</view>
```

**错误写法(背景图):**

```xml
<view class="floor-bg">
  <mc-image src="{{bgImage}}" mode="aspectFill" />
</view>
```

**How to apply:** 编写或修改任何 wxml 文件时,凡涉及图片展示,均遵守此规范。