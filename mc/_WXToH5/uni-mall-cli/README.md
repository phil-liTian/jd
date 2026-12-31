# uni-mall-cli

## 安装项目依赖
```
建议使用yarn安装项目依赖
原因：
  node-sass的安装镜像在国外，使用npm几乎是安装不上去，一般采用cnpm或者yarn
  同时又由于cnpm安装后项目运行报错，替换yarn后可正常运行
  
1. 全局安装yarn
npm install -g yarn

2. 安装项目依赖
yarn install
```

## 项目运行
```
1. 生成pages.json文件
npm run pages:build
执行该命令，一次性生成pages.json文件

npm run pages:watch
执行该命令，实时监听页面配置改动动态生成pages.json文件

2. 运行各个平台
参考：https://uniapp.dcloud.io/quickstart-cli?id=%e8%bf%90%e8%a1%8c%e3%80%81%e5%8f%91%e5%b8%83uni-app或者package.json文件

注意：在运行时node和node-sass有版本匹配要求，该项目中用到的node-sass版本是4.14.1，与之对应的node版本建议使用12.x 13.x 14.x
```
