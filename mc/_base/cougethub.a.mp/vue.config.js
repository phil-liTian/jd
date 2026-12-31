'use strict'
const path = require('path')
const defaultSettings = require('./src/settings.js')

function resolve(dir) {
  return path.join(__dirname, dir)
}

const local = process.env.VUE_APP_local || ''
const cookieDomain = local.replace(/^https?:\/\//, '').replace(/\/$/, '')

const name = defaultSettings.title || '运营平台'
module.exports = {
  publicPath: '/a/cougethub/',
  outputDir: 'dist',
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    host: 'cougethub.mp-t.mallcoo.cn',
    port: '8085',
    https: true,
    open: true,
    headers: {
      'Access-Control-Allow-Origin': '*', // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      '^/api2': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
        pathRewrite: { '^/api2': '/api' },
      },
      '^/api': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
      '^/request': {
        target: 'https://mp-base.mallcoo.net/api/cougethub',
        changeOrigin: true,
        pathRewrite: { '^/request': '' },
      },
    },
    disableHostCheck: true,
  },
  configureWebpack: {
    name: name,
    resolve: {
      alias: {
        '@': resolve('src'),
      },
    },
    output: {
      library: 'CougethubApp', // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: 'umd', // 输出格式为 UMD
      jsonpFunction: 'webpackJsonp_CougethubApp', // 避免与其他应用冲突
    },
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
			publicPath: process.env.NODE_ENV !== 'development' ? `https://${cookieDomain}/a/cougethub/` : 'https://cougethub.mp-t.mallcoo.cn:8082/a/cougethub/'
		})
		.end();

    // 个别项目图片资源就是放到项目内的，在基座中加载子应用相对路径的图片资源 会出现加载不到的问题
    // 修复 qiankun 环境中图片资源路径问题 选择性添加
    config.module
      .rule('images')
      .test(/\.(png|jpe?g|gif|webp)(\?.*)?$/)
      .use('url-loader')
      .loader('url-loader')
      .options({
        limit: 10000,
        name: 'img/[name].[hash:7].[ext]',
        // 在 qiankun 环境中使用绝对路径
        publicPath: process.env.NODE_ENV !== 'development' ? `https://${cookieDomain}/a/cougethub/` : 'https://cougethub.mp-t.mallcoo.cn:8082/a/cougethub/'
      })
      .end();
    
    config.when(true, (config) => {
      config.plugin('html').tap((options) => {
        options[0].cVersion = Date.now()
        options[0].pPath = process.env.VUE_APP_MPRES_PATH
        options[0].icoFavicon = `${process.env.VUE_APP_pic}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
        return options
      })
    })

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
