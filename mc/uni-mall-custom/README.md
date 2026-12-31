# 多端定制项目
- Mall 是多端标准项目，作为子模块引入，与定制目录隔离
- Custom 是定制目录，以商场名称作为目录名称

# 标准项目环境准备
## 初始化子模块 Mall
- git submodule update --init --recursive（备注：本地遇到跑不通此命令时用另一种方式：在Mall下面拉取多端标准项目的代码，去掉最外层的uni-mall-cli层级）

## 安装标准项目依赖
- cd Mall
- yarn install（注意：标准版建议使用yarn安装项目依赖，npm可能会发生未知的错误）

## 创建微信小程序、支付宝小程序扩展JSON文件（不在git版本控制中）
- 在标准项目Mall根目录下创建：
- 微信小程序参考：http://wiki.mallcoo.cn/pages/viewpage.action?pageId=57278659
- 支付宝小程序参考：http://wiki.mallcoo.cn/pages/viewpage.action?pageId=57278657

# 定制项目环境准备
## 安装定制项目依赖
- npm install

## 创建本地环境变量（不在git版本控制中）
- 根目录下创建.env文件，内容是：CUSTOM_MALL=武汉荟聚
- “武汉荟聚” 是 Custom目录中具体某个定制商场的目录名称

# 运行项目
## 打包定制目录到标准项目中
- npm run build   非自动监听，只打包一次
- npm run serve   自动监听，监听文件修改自动打包
## 运行各平台环境应用
- npm run dev:h5   H5网页应用，一般在前期开发阶段使用H5来预览效果，因为H5编译速度更快，后期再针对指定平台做兼容性处理
- npm run dev:mp-alipay   支付宝小程序
- npm run dev:mp-weixin   微信小程序

# 发布项目
## 运行各平台环境应用
- npm run build:mp-alipay-production   支付宝小程序
- npm run build:mp-weixin-production   微信小程序