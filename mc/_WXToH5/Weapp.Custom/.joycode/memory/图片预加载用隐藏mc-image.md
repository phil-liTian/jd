---
name: 图片预加载用隐藏mc-image而非wx.getImageInfo
description: '小程序内预加载远程图片进缓存时,wx.getImageInfo 对部分域名会跨域失败,应改用隐藏渲染的 mc-image 组件预渲染'
type: feedback
---

预加载远程图片(如新手引导多屏图、轮播后续图)进本地缓存以避免翻页/切换白屏时,**不要用 `wx.getImageInfo({ src })`**,改用隐藏渲染的 `mc-image`(或原生 image)组件预渲染。

**Why:** 用户明确指出 `wx.getImageInfo` 对某些图片域名会跨域(需配置 downloadFile 合法域名/白名单),导致预加载静默失败;而 image / mc-image 组件加载不受该限制,能真正把图片拉进渲染层缓存。

**How to apply:**
- JS 里把待预加载的 src 列表塞进 data(如 `preloadSrcs`)。
- WXML 用 `wx:for` 循环渲染 `<mc-image src noLazyLoad="{{true}}">`,`noLazyLoad` 关懒加载强制立即拉取。
- WXSS 隐藏层用 `position:absolute; left:-9999rpx; opacity:0; height:0; overflow:hidden` 移出可视区,**但保持元素被渲染且有宽度**——不能用 `display:none`,否则小程序会跳过图片加载,预加载失效。
- 参考实现:custom/新天地V3/extra/components/home-guide-image/(.guide-preload)。