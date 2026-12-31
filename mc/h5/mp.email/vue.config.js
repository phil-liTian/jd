const path = require('path')
const TerserPlugin = require('terser-webpack-plugin')
const CKEditorWebpackPlugin = require('@ckeditor/ckeditor5-dev-webpack-plugin')
const { styles } = require('@ckeditor/ckeditor5-dev-utils')

const resolve = (dir) => path.join(__dirname, dir)

const isH = process.env.VUE_APP_ISH == 'true'

module.exports = {
  lintOnSave: false,
  productionSourceMap: false,
  publicPath: '/a/email/',
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    port: '8001',
    https: true,
    inline: true,
    hot: true,
    headers: {
      'Access-Control-Allow-Origin': '*' // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      '^/api/email': {
        target: isH ? process.VUE_APP_PAGELOCAL : process.env.VUE_APP_LOCAL,
        pathRewrite: isH ? { '^/api/email': '' } : {},
        changeOrigin: true,
      },
      //权限、菜单、用户api
      '^/authapi': {
        target: process.env.VUE_APP_LOCAL,
        pathRewrite: { '^/authapi': '/api' },
        changeOrigin: true,
      },
      //自动退出
      '^/api': {
        target: process.env.VUE_APP_LOCAL,
        changeOrigin: true,
      },
    },
    after: require('./mock/mock-server.js'),
    disableHostCheck: true,
  },
  configureWebpack: {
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
    output: {
      library: 'EmailApp', // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: 'umd', // 输出格式为 UMD
      jsonpFunction: 'webpackJsonp_EmailApp' // 避免与其他应用冲突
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
  chainWebpack (config) {
    config.module.rule('svg').exclude.add(resolve('src/icons')).end()

    config.module.rule('svg').exclude.add(path.join(__dirname, 'node_modules', '@ckeditor')).end()
    config.when(true, (config) => {
      config.plugin("html").tap((options) => {
        options[0].icoFavicon = `${process.env.VUE_APP_PIC_ROOT}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
        return options;
      });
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

    config.module
      .rule('cke-svg')
      .test(/ckeditor5-[^/\\]+[/\\]theme[/\\]icons[/\\][^/\\]+\.svg$/)
      .use('raw-loader')
      .loader('raw-loader')
    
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
        publicPath: process.env.NODE_ENV !== 'development' ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/email/` : 'https://fun1.mp-t.mallcoo.cn:8082/a/email/'
      })
      .end();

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
      config.when(true, (config) => {
      config.plugin('html').tap((options) => {
        options[0].cVersion = Date.now()
        options[0].rPath = process.env.VUE_APP_RESOURCE_PATH || ''
        return options
      })
    })
    config.module
      .rule('vue')
      .use('vue-loader')
      .tap((options) => {
        options.compilerOptions = {
          ...options.compilerOptions,
          isCustomElement: (tag) => {
            return tag.startsWith('mp-')
          },
        }
        return options
      })
  },
}
