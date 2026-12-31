/*
 * @Author: phil
 * @Date: 2025-07-08 17:39:18
 */
/* eslint-disable no-console */
const path = require('path')
const TransformPages = require('uni-read-pages')
const { webpack } = new TransformPages()
const CopyWebpackPlugin = require('copy-webpack-plugin')
const vueInsetLoader = path.resolve(__dirname, './loader/vue-inset-loader/index')
const ReplaceTextPlugin = require('./loader/replace-text-plugin')
function dev() {
  if (process.env.UNI_PLATFORM !== 'mp-alipay') {
    return []
  }
  return [
    new CopyWebpackPlugin([
      {
        from: path.join(__dirname, './src/ext_alipay.json'),
        to: path.join(__dirname, 'dist', process.env.NODE_ENV === 'production' ? 'build' : 'dev', process.env.UNI_PLATFORM, 'ext.json'),
      },
    ]),
  ]
}
module.exports = {
  devServer: {
    port: 80,
    https: true,
    disableHostCheck: true,
    proxy: {
      // 代理目标由 .env 文件中的 VUE_APP_DOMAIN 控制
      '/api|/API': {
        target: process.env.VUE_APP_DOMAIN,
        changeOrigin: true,
        secure: false,
        pathRewrite: {},
      },
    },
  },
  chainWebpack: (config) => {
    config.module
      .rule('vue')
      .test(/\.vue$/)
      .use(vueInsetLoader)
      .loader(vueInsetLoader)
      .options({
        insetPath: path.resolve(__dirname, './src/inset.json'),
        pagesPath: path.resolve(__dirname, './src/pages.json'),
      })
      .end()
  },
  configureWebpack: {
    plugins: [
      new webpack.DefinePlugin({
        'process.env': {
          OPEN_DEBUGGER: '"' + process.env.OPEN_DEBUGGER + '"',
        },
        ROUTES: webpack.DefinePlugin.runtimeValue(() => {
          const tfPages = new TransformPages({
            includes: ['path', 'name', 'aliasPath', 'animation', 'meta', 'rule'],
          })
          return JSON.stringify(tfPages.routes)
        }, true),
      }),
      ...dev(),
      new webpack.ProgressPlugin((percentage) => {
        percentage === 1 ? console.log('编译完成：100.00%') : console.log(`编译进度：${(percentage * 100).toFixed(2)}%`)
      }),
      new ReplaceTextPlugin({
        replaceArray: [
          // 替换规则1
          {
            test: /\.(vue|js|scss|css)$/,
            search: /\/@sources_i1/g,
            replace: process.env.VUE_APP_IMG_DOMAIN,
          },
        ],
      }),
    ],
  },
}
