---
name: scroll-view 隐藏滚动条
description: 微信小程序 scroll-view 隐藏滚动条的标准做法（wxml 属性 show-scrollbar）
type: feedback
---

微信小程序中 `scroll-view` 默认会显示滚动条。需要在 wxml 上加 `show-scrollbar="{{false}}"` 和 `enhanced` 属性来隐藏滚动条，而不是用 CSS `::-webkit-scrollbar` 兜底。

**Why:** CSS `::-webkit-scrollbar` 在 iOS/Android 真机上的小程序 webview 行为不一致，且 scss 修改容易破坏编译产物（如 wxss 生成规则要求"只生成 scss"）。使用原生属性最稳妥。

**How to apply:** 任何 `scroll-view`（横滑或竖滑）需要隐藏滚动条时，直接在 wxml 上加：
```xml
<scroll-view scroll-x|y show-scrollbar="{{false}}" enhanced class="...">
```
不要修改 scss 去写 `::-webkit-scrollbar { display: none }`。