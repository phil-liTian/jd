require('dotenv').config({ path: '.env' })
const path = require('path')
const CopyWebpackPlugin = require('copy-webpack-plugin')

// 控制台提示
console.log(`当前正在运行的是：【${process.env.CUSTOM_MALL}】项目`)

// 修补全局fs模块
const fs = require('fs')
const gracefulFs = require('graceful-fs')
gracefulFs.gracefulify(fs)

module.exports = {
  // 打包模式
  mode: 'development',
  // 入口文件
  entry: {},
  // 输出文件
  output: {},
  // 加载模块
  module: {},
  // 插件项
  plugins: [
    new CopyWebpackPlugin({
      patterns: [
        // App.vue
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/App.vue`),
          to: path.join(__dirname, './Mall/src/App.vue'),
          noErrorOnMissing: true,
        },
        /* utils */
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/libs/utils`),
          to: path.join(__dirname, './Mall/src/libs/utils'),
          noErrorOnMissing: true,
        },
        // v目录打包
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/v`),
          to: path.join(__dirname, './Mall/src/v'),
          noErrorOnMissing: true,
        },
        // c-v目录打包
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/c-v`),
          to: path.join(__dirname, './Mall/src/c-v'),
          noErrorOnMissing: true,
        },
        // config/route.json路由配置文件打包
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/config/route.json`),
          to: path.join(__dirname, './Mall/src/pages-config/subpackages/c-route.json'),
          noErrorOnMissing: true,
        },
        // conponents目录打包
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/components`),
          to: path.join(__dirname, './Mall/src/components'),
          noErrorOnMissing: true,
          globOptions: {
            ignore: [
              '**/components/((?!c-mc-))**', // 忽略components目录中不以c-mc-开头的组件
            ],
          },
        },
        // store目录打包
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/store`),
          to: path.join(__dirname, './Mall/src/store/modules'),
          noErrorOnMissing: true,
          // globOptions: {
          //   ignore: [
          //     '**/store/((?!c-))**', // 忽略store目录中不以c-开头的缓存模块
          //   ],
          // },
        },
        // styles目录打包
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/styles`),
          to: path.join(__dirname, './Mall/src/static/css'),
          noErrorOnMissing: true,
          globOptions: {
            ignore: [
              '**/styles/((?!c-))**', // 忽略styles目录中不以c-开头的样式文件
            ],
          },
        },
        // c-extra目录打包
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/c-extra`),
          to: path.join(__dirname, './Mall/src/c-extra'),
          noErrorOnMissing: true,
        },
        // config/ext.json微信小程序配置文件打包
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/config/ext.json`),
          to: path.join(__dirname, './Mall/src/ext.json'),
          noErrorOnMissing: true,
        },
        // config/ext_alipay.json支付宝小程序配置文件打包
        {
          from: path.join(__dirname, `./Custom/${process.env.CUSTOM_MALL}/config/ext_alipay.json`),
          to: path.join(__dirname, './Mall/src/ext_alipay.json'),
          noErrorOnMissing: true,
        },
      ],
      options: {
        concurrency: 100,
      },
    }),
  ],
  // 其它解决方案配置
  resolve: {
    // require时省略的扩展名，如：require('module') 不需要module.js
    extensions: ['', '.js', '.json', '.scss'],
    // 别名
    alias: {},
  },
}
