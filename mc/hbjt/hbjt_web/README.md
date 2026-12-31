# 湖北交投framework

## 启动
```
npm run dev
```

## 目录结构

```
├── public
├── src                      # 主目录
│   ├── assets
│   │   ├── images
│   │   ├── style
│   │   ├── svgs
│   ├── components
│   │   ├── common           # 通用组件
│   │   ├── layouts          # 布局组件
│   │   ├── tagNav           # 标签导航
│   ├── icons                # 注册element icon
│   ├── layouts              # 布局模板
│   ├── router               # 路由
│   ├── service              # xhr
│   ├── store                # 状态管理 pinia
│   ├── types
│   ├── utils                 # 工具函数
│   ├── App.vue
│   └── main.ts
├── .env                     # 基础环境
├── .env.development         # 开发环境
├── .env.prod                # 生产环境
├── .env.test                # 测试环境
├── .eslintignore            # eslint忽略文件
├── .eslintrc.js             # eslint规则配置
├── .gitignore
├── package.json
└── tsconfig.json
└── vite.config.ts
```


## 开发须知

### 命名

- 小写驼峰命名
  - 文件夹
  - ts文件
  - 变量名
  - 函数名
- 大写驼峰命名
  - 类型
  - 类
  - ...
- 全大写单词下划线分割
  - 常量
  - ...

### 路由

1. 项目使用history模式
2. 根据业务模块进行拆封文件，在router/index.ts中汇总；
3. 使用路由懒加载

> 注；vite在开发环境使用路由懒加载会导致路由跳转时组件加载缓慢，属正常现象。发布后不受影响。

### 状态管理

使用"pinia"进行状态管理。

现有模块
- menus  菜单
- side   折叠状态
- user   用户
- pem    权限
