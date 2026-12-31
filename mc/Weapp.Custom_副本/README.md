# 定制项目
本地化ext配置文件
https://joyspace.jd.com/sheets/eg2Uy608ZCQkG958HHyR

- Mall 是标准版小程序，作为子模块引入，与定制目录隔离
- custom 定制目录，以商场 mid 作为目录

# Mall 文件 develop4.0 分支

`2.4.25（2020-2-25）以后的版本，打包新的小程序，需要在对应商场的基础信息中，配置授权小程序——绑定服务器域名—— download域名`
https://i1.mallcoo.cn,https://m.mallcoo.cn,https://thirdwx.qlogo.cn,https://wx.qlogo.cn

# 2020.3.13 develop4.0 分支，修改了 home/index/homePageData 文件，在这之后更新的定制小程序，需要同步更新该文件；（小程序多首页配置）

朝大已修改；

## 初始化子模块 Mall

`git submodule update --init --recursive`
（备注：本地遇到跑不通此命令时用另一种方式：在 Mall 下面拉取标准版小程序的代码，去掉最外层的 Mallcoo.Weapp.Mall 层级）

## 配置 node、node-sass 环境 参考文档

`http://wiki.mallcoo.cn/pages/viewpage.action?pageId=32931971`

## 安装插件包

`npm i`

## 创建本地环境变量 不在 git 版本控制中

- 创建 .env.local 文件
- `{ "MALL": "青浦吾悦广场" }`

### 创建好定制目录后运行，生成 env.local 列表

> npm run bin:local

## 监听 scss, 生成 wxss

`npm run gulp`

## extra 这里放定制的公共资源，字体，样式，组件等, - 参考银泰 extra.scss

```
* _variables.scss
* minxins.scss
* common.scss
* font
* 组件
...
```

# 配置

```
## custom/#/config/route.js
## custom/#/config/ext.josn
```
# 设置ext.json
`npm run ext 10232`
(备注：如需增加配置可以在bin/extJsonConfig.js中增加对应上传的配置，格式同)



# route

```
2019.4
{
  //首页
  rule: 'mallcoo.cn\\/a\\/home\\/\\d*$',
  path: '/custom/home/index/index',
  isHome: true,  //替换首页
},
{
  rule: 'mallcoo.cn\\/abc\\/abc\\/\\d*$',
  path: '/custom/abc/index',
  isNew: true,  //新增页面
},
{
  // park比较特殊，需要用到park目录内layoutConfig配置，
  * 新页面必须放到park内部同层级路径下
  * 重命名 加 xxx_1

  //首页
  rule: 'mallcoo.cn\\/a\\/parking\\/\\d*$',
  path: '/views/park/index_1/index',
  isPark: true,
},
{
  rule: 'mallcoo.cn\\/abc\\/abc\\/\\d*$',
  path: '/custom/abc/index',
  retain: true,  //保留老页面内容
},

```

```
# 2019.12.24 更新
* subpackage 分包
* 删除分包路径, 最后一级文件夹（相同路径结构，资源路径不变）命名 _c 代表定制custom

## 兼容老版配置（增加custom分包），源页面需放进custom目录
{
  //登录
  rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/Login',
  path: '/identity/identity',
  subpackage: 'custom',
},
{
  //服务列表
  rule: 'mallcoo.cn\\/a\\/content\\/\\d*\\/service\\/list',
  path: '/service/list_c/index',
  subpackage: 'views/content',
  isNew: true,
},
{
  //用户中心
  rule: 'mallcoo.cn\\/a\\/user\\/\\d*\\/center',
  path: '/center_c/center',
  subpackage: 'views/user',
  auth: false,
},
{
  "rule": "mallcoo.cn\\/a\\/parking\\/\\d*\\/ParkFee\\/FeeDetails",
  "path": "/ParkFee/FeeDetails_c/FeeDetails",
  subpackage: 'views/park',
},
```

```
# 2020.4.16 更新
* 新天地 分包 迁移
* 支持 自建分包 如： newPackage 任意名字
{
  //服务列表
  rule: 'mallcoo.cn\\/a\\/content\\/\\d*\\/service\\/list',
  path: '/content/service/list/index',
  subpackage: 'newPackage',
}
```

```
# 2021.03.19 更新
* 处理gulpfile.js编译sass报错问题
* 迁移老项目代码，统一打包分支、规范项目命名、修改组件引用路劲
```

```
# 2021.12.28 更新
* 定制了登录页的商场统一修复了登录开卡流程
* 包含这些商场：三里屯太古里、武汉花园道、新鸿基、焱界、新天地V2
```
