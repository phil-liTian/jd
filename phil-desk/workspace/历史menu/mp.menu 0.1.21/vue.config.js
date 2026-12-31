const path = require('path')
const resolve = (dir) => path.join(__dirname, dir)

module.exports = {
  lintOnSave: false,
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    port: '8001',
    inline: true,
    hot: true,
    proxy: {
      //权限、菜单、用户api
      '^/api': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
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
  productionSourceMap: false,
  publicPath: '/',
}
