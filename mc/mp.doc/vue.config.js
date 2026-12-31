const path = require('path')
const resolve = (dir) => path.join(__dirname, dir)

module.exports = {
  lintOnSave: false,
  devServer: {
    host: 'f.mp-t.mallcoo.cn',
    port: '8001',
    inline: true,
    hot: true,
    headers: {
      'Access-Control-Allow-Origin': '*' // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      // '^/api/docs': {
      //     target: 'http://localhost:8001/',
      //   changeOrigin: true,
      //   pathRewrite: {
      //     '^/api/docs': '',
      //   },
      // },
      //权限、菜单、用户api
      '^/api': {
        target: 'https://mp-t.mallcoo.cn/',
        changeOrigin: true,
      },
    },
  },
  configureWebpack: {
    output: {
      library: 'DocsApp', // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: 'umd', // 输出格式为 UMD
      jsonpFunction: 'webpackJsonp_DocsApp' // 避免与其他应用冲突
    }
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
        publicPath: process.env.NODE_ENV !== 'development' ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/mdocs/` : 'http://f.mp-t.mallcoo.cn:8001/a/mdocs/'
      })
		.end();

    // 图片资源处理
    config.module
      .rule('images')
      .test(/\.(png|jpe?g|gif|webp)(\?.*)?$/)
      .use('url-loader')
      .loader('url-loader')
      .options({
        limit: 10000,
        name: 'img/[name].[hash:7].[ext]',
        // 在 qiankun 环境中使用绝对路径
        publicPath: process.env.NODE_ENV !== 'development' ? 
          `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/mdocs/` : 
          'https://f.mp-t.mallcoo.cn:8001/a/mdocs/'
      })
      .end();

    config.when(true, (config) => {
      config.plugin('html').tap((options) => {
        options[0].cVersion = Date.now()
        options[0].rPath = process.env.VUE_APP_RESOURCE_PATH;
        return options
      })
    })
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
  productionSourceMap: false,
  publicPath: '/a/mdocs/',
}
