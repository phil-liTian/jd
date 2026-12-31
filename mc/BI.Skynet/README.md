# skynet

## Project setup
```
npm ci
```

本项目使用 Node.js 14、npm 6 和 Vue CLI 4 构建。`package-lock.json` 保持
v1 格式，以便 npm 6 按锁定版本安装依赖；Vue 与 `@vue/compiler-sfc` 固定为
3.3.8。CI 请使用 `npm ci`，避免重新解析版本范围后引入不兼容的依赖。

### Compiles and hot-reloads for development
```
npm run serve
```

### Compiles and minifies for production
```
npm run build
```

生产环境构建：
```
npm ci
npm run build:product
```

### Lints and fixes files
```
npm run lint
```

### Customize configuration
See [Configuration Reference](https://cli.vuejs.org/config/).
