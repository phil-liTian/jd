const path = require('path')
const TerserPlugin = require('terser-webpack-plugin')
const CKEditorWebpackPlugin = require('@ckeditor/ckeditor5-dev-webpack-plugin')
const { styles } = require('@ckeditor/ckeditor5-dev-utils')
const webpackBundleAnalyzer = require('webpack-bundle-analyzer')

const resolve = (dir) => path.join(__dirname, dir)

module.exports = {
  lintOnSave: false,
  productionSourceMap: false,
  publicPath: '/a/console/', // 引入静态资源路径
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    port: '9999',
    https: true,
    inline: true,
    hot: true,
    proxy: {
      '^/api': {
        target: process.env.VUE_APP_LOCAL,
        changeOrigin: true,
      },
      //权限、菜单、用户api
      // '^/api': {
      //   target: process.env.VUE_APP_LOCAL,
      //   changeOrigin: true,
      // },
      //权限、菜单、用户api
      // '^/authapi': {
      //   target: 'https://mp-t.mallcoo.cn/',
      //   pathRewrite: { '^/authapi': '/api' },
      //   changeOrigin: true,
      // },
      //自动退出登录、选择商品弹框里的分类和商品列表
      //'^/api': {
      //  target: 'https://mp-t.mallcoo.cn/',
      //changeOrigin: true,
      //},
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
    module: {
      rules: [
        {
          test: /\.mjs$/,
          include: /node_modules/,
          type: 'javascript/auto',
        },
      ],
    },
  },
  chainWebpack(config) {
    config.module.rule('svg').exclude.add(resolve('src/icons')).end()
    config.module.rule('svg').exclude.add(path.join(__dirname, 'node_modules', '@ckeditor')).end()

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

    config.when(process.env.NODE_ENV !== 'development', (config) => {
      config.plugin('html').tap((options) => {
        options[0].cVersion = Date.now()
        return options
      })
    })

    // config.when(process.env.NODE_ENV === 'development', (config) => {
    //   config.plugin('webpack-bundle-analyzer').use(webpackBundleAnalyzer.BundleAnalyzerPlugin)
    // })

    config.module
      .rule('vue')
      .use('vue-loader')
      .tap((options) => {
        options.compilerOptions = {
          ...(options.compilerOptions || {}),
          isCustomElement: (tag) => /^micro-app/.test(tag),
        }
        return options
      })
  },
}
