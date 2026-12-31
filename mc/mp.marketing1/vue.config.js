const path = require('path')

const resolve = (dir) => path.join(__dirname, dir)

module.exports = {
  lintOnSave: false,
  productionSourceMap: false,
  publicPath: '/a/marketing/',
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    port: '8001',
    // https: true,
    inline: true,
    hot: true,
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
  },
  transpileDependencies: ['mp.menu'],
}
