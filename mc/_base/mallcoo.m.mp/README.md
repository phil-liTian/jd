# mallcoo.fun.mp

## Project setup
```
npm install
```

### Compiles and hot-reloads for development
```
npm run serve
```

### Compiles and minifies for production
```
npm run build
```

### Lints and fixes files
```
npm run lint
```

### 新增一个C端的移动端页面
```
1. 不用mp下的layout
2. C端路由meta中需设置auth: false，不会用户权限拦截，不分运营层、商场层
```

### host
- #游戏抽奖
- 127.0.0.1 fun1.mp-t.mallcoo.cn

### 前端开发需添加配置 .env.development.local

```

# just a flag
# base api
VUE_APP_LOCAL = 'https://mp-t.mallcoo.cn'
VUE_APP_BASE_API = '/api/api/fun'
```