const path = require('path')
const TerserPlugin = require('terser-webpack-plugin')
const resolve = (dir) => path.join(__dirname, dir)

module.exports = {
  lintOnSave: false,
  productionSourceMap: false,
  transpileDependencies: ['element-plus', '@element-plus/icons-vue', 'vue-router', '@ctrl/tinycolor'],
  publicPath: '/a/pms2/',
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    https: true,
    proxy: {
      '^/authapi': {
        target: process.env.VUE_APP_LOCAL,
        pathRewrite: process.env.VUE_APP_ISH == 'true' ? { '^/authapi': '' } : {},
        logLevel:'debug',
        changeOrigin: true,
      },
      '^/vipapi': {
        target:'http://vip1.mp-t.mallcoo.cn/',
        pathRewrite: { '^/vipapi': '' },
        logLevel:'debug',
        changeOrigin: true,
      },
      //权限、菜单、用户api
      '^/authapi': {
        target: 'https://mp-t.mallcoo.cn/',
        pathRewrite: { '^/authapi': '/api' },
        changeOrigin: true,
      },
      //自动退出
      '^/api': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
      '^/api_ims': {
        target: process.env.VUE_APP_LOCAL_IMS,
        pathRewrite: { '^/api_ims': '' },
        changeOrigin: true,
      },
    },
    disableHostCheck: true,
  },
  configureWebpack: {
    optimization: {
      minimizer: [
        new TerserPlugin({
          cache: true,
          parallel: true,
          sourceMap: true, // Must be set to true if using source-maps in production
          terserOptions: {
            compress: {
              drop_console: true, //console
              drop_debugger: true,
              // https://github.com/webpack-contrib/terser-webpack-plugin#terseroptions
            },
          },
        }),
      ],
    },
  },
  chainWebpack(config) {
    config.module.rule('svg').exclude.add(resolve('src/icons')).end()
    config.module
      .rule('icons')
      .test(/\.svg$/)
      .include.add(resolve('src/icons'))
      .end()
      .use('svg-sprite-loader')
      .loader('svg-sprite-loader')
      .options({
        symbolId: 'icon-[name]',
      })
      .end()
    config.when(true, (config) => {
      config.plugin('html').tap((options) => {
        options[0].cVersion = Date.now()
        options[0].pPath = process.env.VUE_APP_MPRES_PATH
        options[0].rPath = process.env.VUE_APP_MPRES_PATH
        return options
      })
    })
  },
}
