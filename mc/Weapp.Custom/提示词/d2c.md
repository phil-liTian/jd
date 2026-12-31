# D2C 设计稿转换指南

## 任务流程

1. 把 indexPage.vue 语义化
2. 当前项目 Mall，是 `.env.local` 中定义的 Mall
3. 把 indexPage.vue 转成小程序组件，组件保存到 `custom/{Mall}/views/user/exchangePoint/record` 中
4. 样式文件保存到 scss 中，不能删除 wxml、scss、js 文件内容
5. 注意小程序支持的标签
6. 删除 indexPage.vue

## 注意事项

1. 对当前页面新增内容语义化
2. px 改为 rpx
