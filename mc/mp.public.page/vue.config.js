const path = require('path')
const resolve = (dir) => path.join(__dirname, dir)

module.exports = {
  publicPath: '/a/publicpage/',
  outputDir: 'dist',
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    port: '443',
    https: true,
    inline: true,
    hot: true,
    proxy: {
      '^/api/msg2/': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
      '^/api/docs/': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
      '^/AIGC': {
        target: 'https://gift.mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
    },
    // after: require("./mock/mock-server.js"),
    disableHostCheck: true,
  },
  configureWebpack: {
    name: 'PublicPage',
    devtool: '#source-map',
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
}
