# Vue CLI 微前端子应用

这是一个使用 Vue CLI 创建的 qiankun 微前端子应用。

## 项目结构

```
vue-cli-app/
├── public/
│   └── index.html          # HTML 模板
├── src/
│   ├── components/         # Vue 组件
│   │   ├── Home.vue       # 首页组件
│   │   └── About.vue      # 关于页面组件
│   ├── router/            # 路由配置
│   │   └── index.js       # 路由配置
│   ├── App.vue            # 根组件
│   └── main.js            # 应用入口文件
├── package.json           # 项目配置
└── vue.config.js          # Vue CLI 配置
```

## 启动方式

### 独立运行
```bash
cd vue-cli-app
npm run serve
```
应用将在 http://localhost:3002 启动

### 作为微前端子应用运行
1. 启动基座应用
2. 启动子应用
3. 访问 http://localhost:5173/app-vue-cli

## qiankun 配置

### 子应用配置
- 端口: 3002
- 应用名称: vueCliApp
- 激活规则: /app-vue-cli
- 容器: #subapp-viewport

### 生命周期
- `bootstrap()`: 应用启动时调用
- `mount(props)`: 应用挂载时调用
- `unmount()`: 应用卸载时调用

## 路由配置
路由使用 `createWebHistory`，在 qiankun 环境下使用 `/vue-cli-app` 作为基础路径。

## 构建配置
- 输出格式: UMD
- 跨域支持: 已配置
- 样式隔离: 严格样式隔离
