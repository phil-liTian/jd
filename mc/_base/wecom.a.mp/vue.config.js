const path = require('path')
const TerserPlugin = require('terser-webpack-plugin')
const resolve = (dir) => path.join(__dirname, dir)

class ReplaceTextPlugin {
  constructor(options) {
    this.options = options
  }

  apply(compiler) {
    compiler.hooks.emit.tapAsync('ReplaceTextPlugin', (compilation, callback) => {
      // 遍历所有编译过的资源文件
      Object.keys(compilation.assets).forEach(filename => {
        // 获取原始的源内容
        let source = compilation.assets[filename].source()
        // 如果是字符串，进行替换操作
        if (typeof source === 'string' && Array.isArray(this.options.replaceArray)) {
          // 循环替换多个替换规则
          this.options.replaceArray.forEach(item => {
            source = source.replace(item.search, item.replace)
          })
          // 更新资源内容
          compilation.assets[filename] = {
            source: () => source,
            size: () => source.length,
          }
        }
      })

      callback()
    })
  }
}

module.exports = {
  lintOnSave: false,
  productionSourceMap: false,
  publicPath: '/a/wecom/',
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    port: '8001',
    https: true,
    inline: true,
    hot: true,
    proxy: {
      //自动退出
      '^/api': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
      '^/(sysfunction|Sysfunction)': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
    },
    after: require('./mock/mock-server.js'),
    disableHostCheck: true,
  },
  configureWebpack: {
    devtool: 'source-map',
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
    plugins: [
      new ReplaceTextPlugin({
        // 需要的替换规则数组
        replaceArray: [
          // 替换规则1
          {
            test: /\.(vue|js|scss|css)$/, // 需要处理的文件
            search: /\/@pic/g, // 占位域名（占位域名以/开头）
            replace: process.env.VUE_APP_PIC_ROOT, // 配置文件中目标域名
          },
          // 替换规则2
        ],
      }),
    ],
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
    config.module
      .rule('file-loader')
      .test(/\.(pdf|docx|xlsx|mp4)$/)
      .use('file-loader?name=[path][name].[ext]')
      .loader('file-loader')
      .end()
    config.when(true, (config) => {
      config.plugin('html').tap((options) => {
        options[0].cVersion = Date.now()
        options[0].pPath = process.env.VUE_APP_MPRES_PATH
        options[0].rPath = process.env.VUE_APP_RESOURCE_PATH
        options[0].ico = `${process.env.VUE_APP_PIC_ROOT}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
        return options
      })
    })
  },
}
