const path = require('path')
const CKEditorWebpackPlugin = require('@ckeditor/ckeditor5-dev-webpack-plugin')
const { styles } = require('@ckeditor/ckeditor5-dev-utils')
module.exports = {
  lintOnSave: false,
  devServer: {
    host: 'f.mp-cdp-t.mallcoo.cn',
    port: '80',
    proxy: {
      '^/baseapi': {
        target: 'mp-cdp-t.mallcoo.cn/',
        pathRewrite: { '^/baseapi': '' },
        changeOrigin: true,
      },
      '^/api/autotrack': {
        target: 'http://mp-cdp-t.mallcoo.cn',
        changeOrigin: true,
      },
      '/api_bim': {
        target: 'http://mp-cdp-t.mallcoo.cn/api/bim', //'http://localhost:8004/' https://mp-midend-t.mallcoo.net/api/bim
        changeOrigin: true,
        pathRewrite: {
          '^/api_bim': '/api',
        },
      },
      '/api': {
        target: 'http://mp-cdp-t.mallcoo.cn/', //'http://localhost:8004/' https://mp-midend-t.mallcoo.net/api/bim
        changeOrigin: true,
      },
    },
    headers: {
      'Access-Control-Allow-Origin': '*',
    },
    disableHostCheck: true,
  },
  productionSourceMap: false,
  publicPath: '/a/bim/',
  configureWebpack: {
    performance: {
      hints: false,
    },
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
    config.when(true, config => {
      config.plugin('html').tap(options => {
        options[0].cVersion = Date.now()
        return options
      })
    })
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

    config.when(true, config => {
      config.plugin('html').tap(options => {
        options[0].cVersion = Date.now()
        options[0].i1Path = process.env.VUE_APP_config_picroot
        return options
      })
    })
  },
}
