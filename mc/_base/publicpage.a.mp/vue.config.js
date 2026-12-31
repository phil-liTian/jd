const path = require('path')
const resolve = (dir) => path.join(__dirname, dir)
class ReplaceTextPlugin {
  constructor(options) {
    this.options = options;
  }

  apply (compiler) {
    compiler.hooks.emit.tapAsync('ReplaceTextPlugin', (compilation, callback) => {
      // 遍历所有编译过的资源文件
      Object.keys(compilation.assets).forEach((filename) => {
        // 获取原始的源内容
        let source = compilation.assets[filename].source();
        // 如果是字符串，进行替换操作
        if (typeof source === 'string' && Array.isArray(this.options.replaceArray)) {
          // 循环替换多个替换规则
          this.options.replaceArray.forEach((item) => {
            source = source.replace(item.search, item.replace);
          });
          // 更新资源内容
          compilation.assets[filename] = {
            source: () => source,
            size: () => source.length
          };
        }
      });
      callback();
    });
  }
}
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
    plugins: [
      new ReplaceTextPlugin({
        replaceArray: [
          // 替换规则1
          {
            test: /\.(vue|js|scss|css)$/,
            search: /\/@source_i1/g,
            replace: process.env.VUE_APP_pic,
          },
        ]
      })
    ]
  },
  chainWebpack (config) {
    config.module.rule('svg').exclude.add(resolve('src/icons')).end()
    config.plugin("html").tap(options => {
      options[0].icoFavicon = `${process.env.VUE_APP_pic}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
      return options;
    });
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
