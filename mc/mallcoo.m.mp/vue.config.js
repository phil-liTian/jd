"use strict"
const path = require("path")
const defaultSettings = require("./src/settings.js")

function resolve(dir) {
  return path.join(__dirname, dir)
}

const name = defaultSettings.title || "运营平台" // page title

// If your port is set to 80,
// use administrator privileges to execute the command line.
// For example, Mac: sudo npm run
// You can change the port by the following method:
// port = 9527 npm run dev OR npm run dev --port = 9527

// All configuration item explanations can be find in https://cli.vuejs.org/config/
module.exports = {
  /**
   * You will need to set publicPath if you plan to deploy your site under a sub path,
   * for example GitHub Pages. If you plan to deploy your site to https://foo.github.io/bar/,
   * then publicPath should be set to "/bar/".
   * In most cases please use '/' !!!
   * Detail: https://cli.vuejs.org/config/#publicpath
   */
  publicPath: "/m",
  outputDir: "dist",
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    https: true,
    host: "f.mp-t.mallcoo.cn",
    port: "8083",
    proxy: {
      "^/api2": {
        target: "https://mp-t.mallcoo.cn/",
        changeOrigin: true,
        pathRewrite: { "^/api2": "" },
      },
      "^/api": {
        target: process.env.VUE_APP_LOCAL,
        changeOrigin: true,
      },
      "^/mApi": {
        target: "https://m-t.mallcoo.cn/",
        changeOrigin: true,
        pathRewrite: { "^/mApi": "" },
      },
      "^/m2Api": {
        target: "https://m2.mp-t.mallcoo.cn/",
        changeOrigin: true,
        pathRewrite: { "^/m2Api": "" },
      },
      "^/mpApi": {
        target: "https://mp-t.mallcoo.cn/",
        changeOrigin: true,
        pathRewrite: { "^/mpApi": "" },
      },
    },
    disableHostCheck: true,
  },
  css: {
    loaderOptions: {
      // 设置全局 Sass 变量
      sass: {
        prependData: `@import "@/assets/advertisement/css/_variables.scss";`,
      },
    },
  },
  configureWebpack: config => {
    // provide the app's title in webpack's name field, so that
    // it can be accessed in index.html to inject the correct title.
    if (process.env.ENV === "production") {
      // 生产环境
      config.resolve.alias["Proto"] = resolve("/src/views/assistant/wfc/proto/proto_pro.min.js")
    } else if (process.env.ENV === "productionHk") {
      // 香港环境
      config.resolve.alias["Proto"] = resolve("/src/views/assistant/wfc/proto/proto_prohk.min.js")
    } else {
      // 其他环境
      config.resolve.alias["Proto"] = resolve("/src/views/assistant/wfc/proto/proto_dev.min.js")
    }
    config.resolve.alias["@"] = resolve("src")
    config.name = name

    // source-map
    config.devtool = process.env.ENV !== "production" ? "source-map" : "hidden-source-map"
    // name: name,
    // resolve: {
    //   alias: {
    //     "@": resolve("src"),
    //   },
    // },
  },
  chainWebpack(config) {
    config.plugins.delete("preload") // TODO: need test
    config.plugins.delete("prefetch") // TODO: need test

    // set svg-sprite-loader
    config.module
      .rule("svg")
      .exclude.add(resolve("src/icons"))
      .end()
    config.module
      .rule("icons")
      .test(/\.svg$/)
      .include.add(resolve("src/icons"))
      .end()
      .use("svg-sprite-loader")
      .loader("svg-sprite-loader")
      .options({
        symbolId: "icon-[name]",
      })
      .end()

    // set preserveWhitespace
    config.module
      .rule("vue")
      .use("vue-loader")
      .loader("vue-loader")
      .tap(options => {
        options.compilerOptions.preserveWhitespace = true
        return options
      })
      .end()

    config.when(process.env.NODE_ENV !== "development", config => {
      config
        .plugin("ScriptExtHtmlWebpackPlugin")
        .after("html")
        .use("script-ext-html-webpack-plugin", [
          {
            // `runtime` must same as runtimeChunk name. default is `runtime`
            inline: /runtime\..*\.js$/,
          },
        ])
        .end()
      config.optimization.splitChunks({
        chunks: "all",
        cacheGroups: {
          libs: {
            name: "chunk-libs",
            test: /[\\/]node_modules[\\/]/,
            priority: 10,
            chunks: "initial", // only package third parties that are initially dependent
          },
          elementUI: {
            name: "chunk-elementUI", // split elementUI into a single package
            priority: 20, // the weight needs to be larger than libs and app or it will be packaged into libs or app
            test: /[\\/]node_modules[\\/]_?element-ui(.*)/, // in order to adapt to cnpm
          },
          commons: {
            name: "chunk-commons",
            test: resolve("src/components"), // can customize your rules
            minChunks: 3, //  minimum common number
            priority: 5,
            reuseExistingChunk: true,
          },
        },
      })
      config.optimization.runtimeChunk("single")
    })
  },
}
