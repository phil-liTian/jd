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
    host: 'dev.dashboard.mp-cdp-t.mallcoo.cn',
    port: '80',
    headers: {
      'Access-Control-Allow-Origin': '*',
    },
    proxy: {
      // start 消息中心插件
      '^/baseapi': {
        target: 'http://mp-cdp-t.mallcoo.cn',
        pathRewrite: { '^/baseapi': '' },
        changeOrigin: true,
      },
      //系统跳转组件
      '^/sysapi': {
        target: 'http://mp-cdp-t.mallcoo.cn',
        pathRewrite: { '^/sysapi': '/api' },
        changeOrigin: true,
      },
      //获取短链接
      '^/systemapi': {
        target: 'http://mp-cdp-t.mallcoo.cn',
        pathRewrite: { '^/systemapi': '' },
        changeOrigin: true,
      },
      //业务api
      '^/messageapi': {
        target: 'http://mp-cdp-t.mallcoo.cn',
        pathRewrite: { '^/messageapi': '' },
        changeOrigin: true,
      },
      '^/api/msg2/': {
        target: 'http://mp-cdp-t.mallcoo.cn',
        changeOrigin: true,
      },
      // end 消息中心插件

      '/api/aiapi': {
        target: 'https://mp-cdp-t.mallcoo.cn/api/bi/api',
        changeOrigin: true,
        pathRewrite: {
          '^/api/aiapi': '',
        },
      },

      '^/apiv1': {
        target: 'http://mp-cdp-t.mallcoo.cn/api/bi/api', //对应自己的接口
        changeOrigin: true,
        ws: true,
        pathRewrite: {
          '^/apiv1': '',
        },
      },
      '^/apiv2': {
        target: 'http://mp-cdp-t.mallcoo.cn/api/bi/api', //对应自己的接口 https://bi.mp-t.mallcoo.cnbiapi/ http://localhost:8003/
        changeOrigin: true,
        ws: true,
        pathRewrite: {
          '^/apiv2': '',
        },
      },
      '^/api_bim': {
        target: 'http://mp-cdp-t.mallcoo.cn/api/bim', //对应自己的接口
        changeOrigin: true,
        ws: true,
        pathRewrite: {
          '^/api_bim': '',
        },
      },
      '^/mpapi': {
        target: 'http://mp-cdp-t.mallcoo.cn',
        pathRewrite: { '^/mpapi': '' },
        changeOrigin: true,
      },
    },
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
  // runtimeCompiler: true
  publicPath: '/a/dashboard/',
  configureWebpack: {
    plugins: [
      // CKEditor needs its own plugin to be built using webpack.
      new CKEditorWebpackPlugin({
        // See https://ckeditor.com/docs/ckeditor5/latest/features/ui-language.html
        language: 'zh-cn',

        // Append translations to the file matching the `app` name.
        translationsOutputFile: /app/,
      }),
    ],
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
        options[0].i1Path = process.env.VUE_APP_config_picroot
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
