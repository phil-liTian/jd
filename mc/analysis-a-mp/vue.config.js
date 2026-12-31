const path = require('path')
const CKEditorWebpackPlugin = require('@ckeditor/ckeditor5-dev-webpack-plugin')
const { styles } = require('@ckeditor/ckeditor5-dev-utils')

const isproduct = process.env.VUE_APP_BASE_MAP === 'false' ? false : true

function resolve(dir) {
  return path.join(__dirname, dir)
}

module.exports = {
  lintOnSave: false,
  devServer: {
    host: 'f.mp-cdp-t.mallcoo.cn',
    port: '8005',
    inline: true,
    hot: true,
    headers: {
      'Access-Control-Allow-Origin': '*',
    },
    proxy: {
      // start 消息中心插件
      '^/baseapi': {
        target: 'http://mp-cdp-t.mallcoo.cn/',
        pathRewrite: { '^/baseapi': ' ' },
        changeOrigin: true,
      },
      //系统跳转组件
      '^/sysapi': {
        target: 'http://mp-cdp-t.mallcoo.cn/',
        pathRewrite: { '^/sysapi': '/api' },
        changeOrigin: true,
      },
      //获取短链接
      '^/systemapi': {
        target: 'http://mp-cdp-t.mallcoo.cn/',
        pathRewrite: { '^/systemapi': '' },
        changeOrigin: true,
      },
      //业务api
      '^/messageapi': {
        target: 'http://mp-cdp-t.mallcoo.cn/',
        pathRewrite: { '^/messageapi': '' },
        changeOrigin: true,
      },
      '^/api/msg2/': {
        target: 'http://mp-cdp-t.mallcoo.cn/',
        changeOrigin: true,
      },
      // end 消息中心插件
      '/api_bim': {
        target: 'http://mp-cdp-t.mallcoo.cn/api/bim',
        changeOrigin: true,
        pathRewrite: {
          '^/api_bim': '',
        },
      },
      '/api/aiapi': {
        target: 'http://aigcstream-t.mallcoo.cn/mp/api',
        changeOrigin: true,
        pathRewrite: {
          '^/api/aiapi': '',
        },
      },
      '/biapi': {
        target: 'http://mp-cdp-t.mallcoo.cn/api/bi/api',
        changeOrigin: true,
        pathRewrite: {
          '^/biapi': '',
        },
      },
      '/ap1': {
        target: 'http://mp-cdp-t.mallcoo.cn/api/bi/api',
        changeOrigin: true,
        pathRewrite: {
          '^/ap1': '',
        },
      },
    },
    disableHostCheck: true,
  },
  css: {
    loaderOptions: {
      sass: {
        prependData: `
          @import "@/assets/style/_theme.scss";
        `,
      },
    },
  },
  productionSourceMap: isproduct,
  publicPath: '/a/analysis/',
  configureWebpack: {
    devtool: process.env.NODE_ENV === 'development' ? '#eval-source-map' : undefined,
    plugins: [
      // CKEditor needs its own plugin to be built using webpack.
      new CKEditorWebpackPlugin({
        // See https://ckeditor.com/docs/ckeditor5/latest/features/ui-language.html
        language: 'zh-cn',

        // Append translations to the file matching the `app` name.
        translationsOutputFile: /app/,
      }),
    ],
    resolve: {
      alias: {
        '@': path.join(__dirname, 'src'),
      },
    },
  },
  chainWebpack(config) {
    config.module
      .rule('svg')
      .exclude.add(path.join(__dirname, 'node_modules', '@ckeditor'))
      .end()

    config.module
      .rule('cke-svg')
      .test(/ckeditor5-[^/\\]+[/\\]theme[/\\]icons[/\\][^/\\]+\.svg$/)
      .use('raw-loader')
      .loader('raw-loader')

    config.module
      .rule('cke-css')
      .test(/ckeditor5-[^/\\]+[/\\].+\.css$/)
      .use('postcss-loader')
      .loader('postcss-loader')
      .tap(() => {
        return {
          postcssOptions: styles.getPostCssConfig({
            themeImporter: {
              themePath: require.resolve('@ckeditor/ckeditor5-theme-lark'),
            },
            minify: true,
          }),
        }
      })
    config.when(process.env.NODE_ENV !== 'development', config => {
      config.plugin('html').tap(options => {
        options[0].cVersion = Date.now()
        return options
      })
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
        // minSize: 3000, // 最小尺寸，30000
        // minChunks: 1, // 最小 chunk ，默认1
        // maxAsyncRequests: 15, // 最大异步请求数， 默认5
        // maxInitialRequests : 13, // 最大初始化请求书，默认3
        cacheGroups: {
          commons: {
            name: 'chunk-commons',
            test: resolve('src/components'), // can customize your rules
            minChunks: 3, //  minimum common number
            priority: 5,
            reuseExistingChunk: true,
          },
          mallcoo_bi_subscribe: {
            name: 'chunk-mallcoo_bi_subscribe', // split mallcoo_bi_subscribe into a single package
            test: /[\\/]node_modules[\\/]_?mallcoo_bi_subscribe(.*)/, // in order to adapt to cnpm
            priority: 20, // the weight needs to be larger than libs and app or it will be packaged into libs or app
          },
          mpMsg: {
            name: 'chunk-mpMsg', // split mpMsg into a single package
            test: /[\\/]node_modules[\\/]_?mp\.msg(.*)/, // in order to adapt to cnpm
            priority: 20, // the weight needs to be larger than libs and app or it will be packaged into libs or app
          },
          mpMsg2: {
            name: 'chunk-mpMsg2', // split mpMsg into a single package
            test: /[\\/]node_modules[\\/]_?mp\.msg[\\/]src[\\/]views(.*)/, // in order to adapt to cnpm
            priority: 30, // the weight needs to be larger than libs and app or it will be packaged into libs or app
          },
          // mpMsg3: {
          //   name: 'chunk-mpMsg3', // split mpMsg into a single package
          //   test: /[\\/]node_modules[\\/]_?mp\.msg[\\/]src[\\/]components[\\/]EmailTpl.vue/, // in order to adapt to cnpm
          //   priority: 40, // the weight needs to be larger than libs and app or it will be packaged into libs or app
          // },
          elementUI: {
            name: 'chunk-elementUI', // split elementUI into a single package
            test: /[\\/]node_modules[\\/]_?element-ui(.*)/, // in order to adapt to cnpm
            priority: 20, // the weight needs to be larger than libs and app or it will be packaged into libs or app
          },
          libs: {
            name: 'chunk-libs',
            test: /[\\/]node_modules[\\/]/,
            priority: 10,
            chunks: 'initial', // only package third parties that are initially dependent
          },
        },
      })
      config.optimization.runtimeChunk('single')
    })
  },
}
