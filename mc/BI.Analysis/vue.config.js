const path = require('path')
const CKEditorWebpackPlugin = require('@ckeditor/ckeditor5-dev-webpack-plugin')
const { styles } = require('@ckeditor/ckeditor5-dev-utils')

const isproduct = process.env.VUE_APP_BASE_MAP === 'false' ? false : true
module.exports = {
  lintOnSave: false,
  devServer: {
    host: 'dev.analysis.mp-t.mallcoo.cn',
    port: '80',
    proxy: {
      // start 消息中心插件
      '^/baseapi': {
        target: 'https://mp-t.mallcoo.cn/',
        pathRewrite: { '^/baseapi': ' ' },
        changeOrigin: true,
      },
      //系统跳转组件
      '^/sysapi': {
        target: 'https://mp-t.mallcoo.cn/',
        pathRewrite: { '^/sysapi': '/api' },
        changeOrigin: true,
      },
      //获取短链接
      '^/systemapi': {
        target: 'https://mp-t.mallcoo.cn/',
        pathRewrite: { '^/systemapi': '' },
        changeOrigin: true,
      },
      //业务api
      '^/messageapi': {
        target: 'https://mp-t.mallcoo.cn/',
        pathRewrite: { '^/messageapi': '' },
        changeOrigin: true,
      },
      '^/api/msg2/': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
      // end 消息中心插件
      '/api/aiapi': {
        target: 'https://aigcstream-t.mallcoo.cn/mp/biapi/api',
        changeOrigin: true,
        pathRewrite: {
          '^/api/aiapi': '',
        },
      },
      '/api': {
        target: 'https://bi.mp-t.mallcoo.cn/biapi/',
        changeOrigin: true,
      },
      '/ap1': {
        target: 'http://bi.mp-t.mallcoo.cn',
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
  publicPath: '/v2/analysis/',
  configureWebpack: {
    devtool: '#eval-source-map' ,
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
        return options
      })
    })
    config.when(true, config => {
      config.plugin('html').tap(options => {
        options[0].cVersion = Date.now()
        options[0].pPath = process.env.VUE_APP_MPRES_PATH
        return options
      })
    })
  },
}
