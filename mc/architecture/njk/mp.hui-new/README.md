# MP Hui New - 前端分离项目

## 项目概述
这是一个将.NET MVC项目转换为前后端分离架构的项目，使用Vite构建工具和Nunjucks模板引擎。

## 技术栈
- **构建工具**: Vite
- **模板引擎**: Nunjucks (.njk)
- **开发服务器**: Express.js
- **配置文件**: JSON格式

## 项目结构
```
mp.hui-new/
├── config/                    # 配置文件
│   ├── development.json       # 开发环境配置
│   └── product.json          # 生产环境配置
├── src/                      # 源代码目录
│   ├── base/                 # 基础模板
│   │   └── layout.njk        # 布局模板
│   └── promotion/            # 促销模块
│       ├── mallPromList.njk  # 促销列表页面
│       └── mallPromListView.njk # 促销列表视图
├── public/                   # 静态资源
│   └── assets/               # 资源文件
├── build-njk.js              # NJK到HTML构建脚本
├── dev-server.js             # 开发服务器
├── vite.config.js            # Vite配置
└── package.json              # 项目配置
```

## 快速开始

### 安装依赖
```bash
npm install
```

### 开发模式
```bash
npm run dev
```
访问 http://localhost:3000 查看页面

### 构建生产版本
```bash
npm run build
```
构建结果将输出到 `dist/` 目录

## 功能特性

### 1. NJK模板处理
- 自动将 `.njk` 文件转换为 `.html` 文件
- 支持配置变量替换
- 处理基本的Nunjucks语法（block、extends等）

### 2. 配置管理
- 支持开发环境和生产环境配置
- 自动替换模板中的配置变量
- 配置文件格式为JSON

### 3. 开发服务器
- 支持热更新
- 动态模板渲染
- 静态资源服务

### 4. 构建优化
- 资源文件处理
- 输出目录结构优化
- 支持哈希文件名

## 配置说明

### 配置文件结构
配置文件包含以下主要字段：
- 域名配置（SiteDomain_*）
- 服务地址配置（Service_*）
- 资源路径配置（DynamicImagePath等）

### 模板变量替换
模板中的 `{{变量名}}` 会被配置文件中的对应值替换

## 开发指南

### 添加新页面
1. 在 `src/` 目录下创建 `.njk` 文件
2. 使用Nunjucks语法编写模板
3. 运行 `npm run dev` 查看效果

### 修改配置
编辑 `config/development.json`（开发环境）或 `config/product.json`（生产环境）

### 静态资源
将静态资源放在 `public/assets/` 目录下，通过 `/assets/` 路径访问

## 注意事项
- NJK模板中的复杂逻辑需要手动转换为JavaScript
- 动态数据通过URL参数获取，使用 `getUrlParam()` 函数
- 生产构建时会清空dist目录

## 脚本说明
- `npm run dev`: 启动开发服务器
- `npm run build`: 构建生产版本
- `npm run build:njk`: 仅构建NJK模板
- `npm run preview`: 预览构建结果