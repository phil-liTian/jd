# 静态资源目录

此目录包含从原 .NET 项目迁移的所有静态资源文件。

## 目录结构

```
assets/
├── css/           # 样式文件
├── plugins/       # jQuery 插件和第三方库
└── scripts/       # 自定义脚本
```

## 说明

- 构建时自动从 `src/assets` 复制到 `public/assets`
- 可以直接在模板中引用：`<link href="/assets/css/style.css" rel="stylesheet">`
