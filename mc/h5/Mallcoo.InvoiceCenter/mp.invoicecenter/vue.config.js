const path = require('path')
const TerserPlugin = require('terser-webpack-plugin')
const resolve = (dir) => path.join(__dirname, dir)

module.exports = {
  lintOnSave: false,
  productionSourceMap: false,
  publicPath: '/a/invoicecenter/',
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    https: false,
    headers: {
      'Access-Control-Allow-Origin': '*' // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      //权限、菜单、用户api
      '^/authapi': {
        target: 'https://mp-t.mallcoo.cn/',
        pathRewrite: { '^/authapi': '/api' },
        changeOrigin: true,
      },
      '^/api/invoicecenter': {
        target: process.env.VUE_APP_LOCAL_INVOICE,
        // pathRewrite: { '^/api/invoicecenter': '' },
        changeOrigin: true,
      },
      //自动退出
      '^/api': {
        target: 'https://mp-t.mallcoo.cn/',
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
    output: {
      library: 'InvoicecenterApp', // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: 'umd', // 输出格式为 UMD
      jsonpFunction: 'webpackJsonp_InvoicecenterApp' // 避免与其他应用冲突
    }
  },
  chainWebpack (config) {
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
      .end();
    // 修复 qiankun 环境中 element-ui 字体路径问题
    config.module
      .rule('fonts')
      .test(/\.(woff2?|eot|ttf|otf)(\?.*)?$/)
      .use('url-loader')
      .loader('url-loader')
      .options({
        limit: 10000,
        name: 'fonts/[name].[hash:7].[ext]',
        // 在 qiankun 环境中使用绝对路径
        publicPath: process.env.NODE_ENV !== 'development' ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/invoicecenter/` : 'http://f.mp-t.mallcoo.cn:8080/a/invoicecenter/'
      })
      .end();

    config.module
      .rule('images')
      .test(/\.(png|jpe?g|gif|webp)(\?.*)?$/)
      .use('url-loader')
      .loader('url-loader')
      .options({
        limit: 10000,
        name: 'img/[name].[hash:7].[ext]',
        // 在 qiankun 环境中使用绝对路径
        publicPath: process.env.NODE_ENV !== 'development' ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/invoicecenter/` : 'http://f.mp-t.mallcoo.cn:8080/a/invoicecenter/'
      })
      .end();

    
    config.when(true, (config) => {
      config.plugin('html').tap((options) => {
        options[0].cVersion = Date.now()
        options[0].pPath = process.env.VUE_APP_PUBLIC_PATH
        options[0].rPath = process.env.VUE_APP_RESOURCE_PATH
        options[0].icoFavicon = `${process.env.VUE_APP_PIC_ROOT}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
        return options
      })
    })
  },
}
