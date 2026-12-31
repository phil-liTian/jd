参考用例 v/shopping/shoplist

## 最新文档(1.3.7 版本): <a href="https://www.mescroll.com/uni.html">https://www.mescroll.com/uni.html</a>

## 近期已更新优化的内容:

1. 微信小程序, app, h5 使用高性能 wxs 和 renderjs, 下拉刷新更流畅丝滑, 尤其能明显解决 Android 小程序下拉卡顿的问题
2. 新增`入门极简`示例, 国际化`mescroll-i18n.vue`示例, 轮播吸顶菜单`mescroll-swiper-sticky.vue`示例
3. 新增 "局部区域滚动" 的案例: mescroll-body-part.vue 和 mescroll-uni-part.vue
4. 新增 me-video 视频组件, 解决 APP 端视频下拉悬浮错位的问题, 参考 mescroll-options.vue 示例
5. 新增 me-tabs 组件,tabs 支持水平滑动; 优化 mescroll-more 和 mescroll-swiper 的案例, 顶部 tab 支持水平滑动
6. 吸顶悬浮提供了原生 sticky 和监听滚动条实现的示例: sticky.vue 和 sticky-scroll.vue (推荐使用 sticky 样式实现)
7. mescroll.scrollTo(y)的 y 支持 css 选择器, 包括跨自定义组件的后代选择器, 支持滚动到子组件的 view (参考 mescroll-options.vue)
8. topbar 顶部是否预留状态栏的高度, 默认 false; 还可支持设置状态栏背景: 如 '#ffff00', 'url(xxx) 0 0/100% 100%', 'linear-gradient(xx)'
9. down.bgColor 和 up.bgColor 加载区域的背景,不仅支持色值, 而且还是支持背景图和渐变: 如 'url(xxx) 0 0/100% 100%', 'linear-gradient(xx)'
10. topbar,bgColor 支持一行代码定义 background: [https://www.runoob.com/cssref/css3-pr-background.html](https://www.runoob.com/cssref/css3-pr-background.html) <br/> <br/> <a href="https://ext.dcloud.net.cn/plugin?id=343&update_log">查看更多 ... </a>

<br/>

#### mescroll 不支持 nvue,也暂无支持的计划哈,so sorry~
