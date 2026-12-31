const path = require('path')

const resolve = (dir) => path.join(__dirname, dir)

module.exports = {
  lintOnSave: false,
  productionSourceMap: false,
  publicPath: '/a/marketing/',
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    port: '8001',
    https: true,
    inline: true,
    hot: true,
    headers: {
      'Access-Control-Allow-Origin': '*', // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      '^/api/marketing': {
        target: process.env.VUE_APP_LOCAL,
        pathRewrite: process.env.VUE_APP_ISH == 'true' ? { '^/api/marketing': '' } : {},
        changeOrigin: true,
      },
      //获取活动详情页的商品列表
      '^/api/TuanApi': {
        target: 'https://tuan.mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
      //权限、菜单、用户api
      '^/authapi': {
        target: 'https://mp-t.mallcoo.cn/',
        pathRewrite: { '^/authapi': '/api' },
        changeOrigin: true,
      },
      //自动退出登录、选择商品弹框里的分类和商品列表
      '^/api': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
    },
    after: require('./mock/mock-server.js'),
    disableHostCheck: true,
  },
  configureWebpack: {
    module: {
      rules: [
        {
          test: /\.mjs$/,
          include: /node_modules/,
          type: 'javascript/auto',
        },
      ],
    },
    output: {
      library: 'MarketingApp', // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: 'umd', // 输出格式为 UMD
      jsonpFunction: 'webpackJsonp_MarketingApp', // 避免与其他应用冲突
    },
  },
  chainWebpack(config) {
    config.module.rule('svg').exclude.add(resolve('src/icons')).end()
    config.plugin('html').tap((options) => {
      options[0].icoFavicon = `${process.env.VUE_APP_PIC_ROOT}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
      options[0].cVersion = Date.now()
      options[0].rPath = process.env.VUE_APP_RESOURCE_PATH
      return options
    })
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
        publicPath:
          process.env.NODE_ENV !== 'development' ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/marketing/` : 'https://f.mp-t.mallcoo.cn:8001/a/marketing/',
      })
      .end()

    config.module
      .rule('images')
      .test(/\.(png|jpe?g|gif|webp)(\?.*)?$/)
      .use('url-loader')
      .loader('url-loader')
      .options({
        limit: 10000,
        name: 'img/[name].[hash:7].[ext]',
        // 在 qiankun 环境中使用绝对路径
        ppublicPath:
          process.env.NODE_ENV !== 'development' ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/marketing/` : 'https://f.mp-t.mallcoo.cn:8001/a/marketing/',
      })
      .end()
    config.module
      .rule('vue')
      .use('vue-loader')
      .tap((options) => {
        options.compilerOptions = {
          ...options.compilerOptions,
          isCustomElement: (tag) => {
            return tag.startsWith('mp-')
          },
        }
        return options
      })
  },
  transpileDependencies: ['mp.menu'],
}
