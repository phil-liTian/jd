module.exports = {
  lintOnSave: false,
  devServer: {
    host: 'dev.skynet.mp-t.mallcoo.cn',
    port: '80',
    https: true,
    headers: {
      'Access-Control-Allow-Origin': '*',
    },
    proxy: {
      '/skynetapi': {
        target: 'http://skynet.mp-t.mallcoo.cn/',
        changeOrigin: true,
        pathRewrite: {
          '^/skynetapi': '/api',
        },
      },
    },
  },
  chainWebpack(config) {
    config.when(true, (config) => {
      config.plugin('html').tap((options) => {
        options[0].cVersion = Date.now()
        options[0].pPath = process.env.VUE_APP_MPRES_PATH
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
  publicPath: '/a/skynet/',

  configureWebpack: {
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
}
