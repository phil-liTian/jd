'use strict'
const path = require('path')
const defaultSettings = require('./src/settings.js')

function resolve(dir) {
  return path.join(__dirname, dir)
}

const name = defaultSettings.title || '运营平台'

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
  publicPath: '/a/mallcoopay/',
  outputDir: 'dist',
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    headers: {
      'Access-Control-Allow-Origin': '*',
    },
    host: 'f.mp-t.mallcoo.cn',
    port: '8084',
    https: true,
    proxy: {
      '^/api': {
        target: 'https://mp-t.mallcoo.cn',
        changeOrigin: true,
      },
    },
    disableHostCheck: true,
  },
  configureWebpack: {
    name: name,
    devtool: '#source-map',
    resolve: {
      alias: {
        '@': resolve('src'),
      },
    },
    plugins: [
      new ReplaceTextPlugin({
        // 需要的替换规则数组
        replaceArray: [
          // 替换规则1
          {
            test: /\.(vue|js|scss|css)$/, // 需要处理的文件
            search: /\/@pic/g, // 占位域名（占位域名以/开头）
            replace: process.env.VUE_APP_pic, // 配置文件中目标域名
          },
          // 替换规则2
        ],
      }),
    ],
  },
  chainWebpack(config) {
    config.plugins.delete('preload') // TODO: need test
    config.plugins.delete('prefetch') // TODO: need test

    // set svg-sprite-loader
    config.module
      .rule('svg')
      .exclude.add(resolve('src/icons'))
      .end()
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

    // 👇 在这里添加新的 Rule
    config.module
      .rule('excel') // 给规则起个名字
      .test(/\.xlsx?$/) // 匹配 .xls 或 .xlsx 文件
      .use('file-loader') // 使用 file-loader
      .loader('file-loader')
      .options({
        name: 'static/file/[name].[hash:8].[ext]', // 指定输出路径和文件名
      })
      .end() // 结束链式调用

    // set preserveWhitespace
    config.module
      .rule('vue')
      .use('vue-loader')
      .loader('vue-loader')
      .tap(options => {
        options.compilerOptions.preserveWhitespace = true
        return options
      })
      .end()

    config.when(true, config => {
      config.plugin('html').tap(options => {
        options[0].cVersion = Date.now()
        options[0].pPath = process.env.VUE_APP_MPRES_PATH
        options[0].rPath = process.env.VUE_APP_RESOURCE_PATH
        options[0].ico = `${process.env.VUE_APP_pic}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
        return options
      })
    })

    config.when(process.env.NODE_ENV !== 'development', config => {
      config
        .plugin('ScriptExtHtmlWebpackPlugin')
        .after('html')
        .use('script-ext-html-webpack-plugin', [
          {
            // `runtime` must same as runtimeChunk name. default is `runtime`
            inline: /runtime\..*\.js$/,
          },
        ])
        .end()
      config.optimization.splitChunks({
        chunks: 'all',
        cacheGroups: {
          libs: {
            name: 'chunk-libs',
            test: /[\\/]node_modules[\\/]/,
            priority: 10,
            chunks: 'initial', // only package third parties that are initially dependent
          },
          elementUI: {
            name: 'chunk-elementUI', // split elementUI into a single package
            priority: 20, // the weight needs to be larger than libs and app or it will be packaged into libs or app
            test: /[\\/]node_modules[\\/]_?element-ui(.*)/, // in order to adapt to cnpm
          },
          commons: {
            name: 'chunk-commons',
            test: resolve('src/components'), // can customize your rules
            minChunks: 3, //  minimum common number
            priority: 5,
            reuseExistingChunk: true,
          },
        },
      })
      config.optimization.runtimeChunk('single')
    })
  },
}
