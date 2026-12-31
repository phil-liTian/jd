# Relay 设计稿转换指南

## 订单详情页面开发

使用 Deco-prod-mcp `getCode_2255` 工具从设计稿获取代码。

### 参数说明

- **Relay URL**: `Relay://UI2Code?generateId=1979092127048552449&inspectRatio=1&styleUnit=px&type=vue`
- **生成记录 ID**: `1979092127048552449`
- **代码框架类型**: 微信原生小程序
- **比例转换**: `1px = 2rpx`

### 处理步骤

1. 语义化代码
2. 样式文件在 scss 中，不要 `line-height`、`font-family`
3. 头部标题区域（除了 mc-header）、状态栏如果存在，删除
4. 所有的 `360buyimg.com` 图片，通过 mp 上传图片功能替换
   - 环境：`production`

## 活动列表页面开发

### 文件路径

`/Users/liuyong84/Desktop/weapp/custom/天环广场/views/xdActivity/list/index.wxml`

### 参数说明

- **Relay URL**: `Relay://UI2Code?generateId=2011365189026320385&inspectRatio=1&styleUnit=px&type=vue`

### 注意事项

由于需要多套主题，因此需要设计可变换主题，各颜色都应该是变量。