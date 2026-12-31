const path = require('path')
const TerserPlugin = require('terser-webpack-plugin')
const CKEditorWebpackPlugin = require('@ckeditor/ckeditor5-dev-webpack-plugin')
const { styles } = require('@ckeditor/ckeditor5-dev-utils')

const resolve = (dir) => path.join(__dirname, dir)

// 从 VUE_APP_LOCAL 派生 mpHost，避免依赖 VUE_APP_COOKIE_DOMAIN（已从 env 文件删除）
const localEnv = process.env.VUE_APP_LOCAL || ''
const mpBase = localEnv.endsWith('/') ? localEnv.slice(0, -1) : localEnv
const mpHost = mpBase.replace(/^https?:\/\//, '')

module.exports = {
  lintOnSave: false,
  productionSourceMap: false,
  publicPath: '/a/opapp/', // 引入静态资源路径
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    port: '443',
    https: true,
    inline: true,
    hot: true,
    headers: {
      'Access-Control-Allow-Origin': '*' // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      '^/api/opapp': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
      // // 本地调试api
      // '^/api/opapp': {
      //   target: 'http://localhost:8080/',
      //   changeOrigin: true,
      //   pathRewrite: { '^/api/opapp': '' },
      // },
      //权限、菜单、用户api
      '^/api': {
        target: 'https://mp-t.mallcoo.cn/',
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
    module: {
      rules: [
        {
          test: /\.mjs$/,
          include: /node_modules/,
          type: 'javascript/auto',
        },
      ],
    },
    output: {
      library: 'OpApp', // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: 'umd', // 输出格式为 UMD
      jsonpFunction: 'webpackJsonp_OpApp' // 避免与其他应用冲突
    }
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
			publicPath: process.env.NODE_ENV !== 'development' ? `https://${mpHost}/a/opapp/` : 'https://f.mp-t.mallcoo.cn:1024/a/opapp/'
		})
		.end();
  
  config.module
		.rule('images')
		.test(/\.(png|jpe?g|gif|webp)(\?.*)?$/)
		.use('url-loader')
		.loader('url-loader')
		.options({
			limit: 10000,
			name: 'img/[name].[hash:7].[ext]',
			// 在 qiankun 环境中使用绝对路径
			publicPath: process.env.NODE_ENV !== 'development' ? `https://${mpHost}/a/opapp/` : 'https://f.mp-t.mallcoo.cn:1024/a/opapp/'
		})
		.end();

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

    config.when(true, (config) => {
      config.plugin('html').tap((options) => {
        options[0].cVersion = Date.now()
        options[0].pPath = process.env.VUE_APP_MPRES_PATH
        options[0].iconPath = process.env.VUE_APP_PIC_ROOT + '/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico'
        return options
      })
    })
  },
}
