//var webpack = require('webpack')
module.exports = {
  publicPath:'',
  lintOnSave: false,
  productionSourceMap: false,
  // plugins: [
  //   new webpack.ProvidePlugin({
  //     $: 'jquery',
  //     jQuery: 'jquery',

  //   })
  // ]
  // devServer: {
  //   proxy: {
  //     "/API": {
  //       target: "http://config.mp-t.mallcoo.cn/",
  //       changeOrigin: true
  //     }
  //   }
  // }
  // chainWebpack: config => {
  //   config.module
  //     .rule('jquerymousewheel')
  //     .test(/jquery-mousewheel/)
  //     .use('imports-loader?define=>false&this=>window')
  //       .loader('imports-loader?define=>false&this=>window')
  //       .end()
  // }
  // module: {
  //   rules: [
  //     {test: /jquery-mousewheel/, loader: "imports-loader?define=>false&this=>window"},
  //   ]
  // },
  // plugins: [
  //   new webpack.ProvidePlugin({
  //     $: 'jquery',
  //     jQuery: 'jquery',
  //   })
  // ],
}
