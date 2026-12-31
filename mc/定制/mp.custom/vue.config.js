"use strict";
const path = require("path");
const defaultSettings = require("./src/settings.js");

function resolve(dir) {
  return path.join(__dirname, dir);
}

const name = defaultSettings.title || "运营平台"; // page title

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
  publicPath: "/a/custom/",
  outputDir: "dist",
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    https: true,
    host: "f.mp-t.mallcoo.cn",
    port: "8084",
    proxy: {
      "^/api/hetang": {
        target: "https://mp-t.mallcoo.cn"
        //target: "http://localhost:8081",
        //pathRewrite: { "/api/hetang": "" }
      },
      "^/api/customv3": {
        target: "http://localhost:8081",
        pathRewrite: { "^/api/customv3": "" },
        changeOrigin: true
      },
      "^/api/taikooli": {
        target: "https://mp-t.mallcoo.cn/",
        // target: "http://localhost:8080",
        // pathRewrite: { "/api/taikooli": "" },
        changeOrigin: true
      },
      "^/api/custom": {
        //target: process.env.VUE_APP_MPHost,
        target: "https://mp-t.mallcoo.cn/",
        //target: "http://custom1.mpapi-t.mallcoo.cn/",
        //pathRewrite: { "^/api/custom": "/" },
        changeOrigin: true
      },
      //系统跳转组件
      "^/sysapi": {
        target: "https://mp-t.mallcoo.cn/",
        pathRewrite: { "^/sysapi": "/api" },
        changeOrigin: true
      },
      "^/api": {
        target: process.env.VUE_APP_MPHost,
        changeOrigin: true
      },
      "^/Sysfunction": {
        target: process.env.VUE_APP_MPHost,
        changeOrigin: true
      },
      "^/PageV2": {
        target: process.env.VUE_APP_MPHost,
        changeOrigin: true
      },
      "^/PageCustomized": {
        target: process.env.VUE_APP_MPHost,
        changeOrigin: true
      },
      // 活动分类 / 优惠分类接口
      "^/a/hui": {
        target: process.env.VUE_APP_MPHost,
        changeOrigin: true
      },
      // 文章分类接口（content 子域名）
      "^/content-api": {
        target: "https://content.mp-t.mallcoo.cn",
        pathRewrite: { "^/content-api": "" },
        changeOrigin: true
      }
    },
    disableHostCheck: true
  },
  configureWebpack: {
    // provide the app's title in webpack's name field, so that
    // it can be accessed in index.html to inject the correct title.
    name: name,
    resolve: {
      alias: {
        "@": resolve("src")
      }
    }
  },
  chainWebpack(config) {
    config.plugins.delete("preload"); // TODO: need test
    config.plugins.delete("prefetch"); // TODO: need test

    // set svg-sprite-loader
    config.module
      .rule("svg")
      .exclude.add(resolve("src/icons"))
      .end();
    config.module
      .rule("icons")
      .test(/\.svg$/)
      .include.add(resolve("src/icons"))
      .end()
      .use("svg-sprite-loader")
      .loader("svg-sprite-loader")
      .options({
        symbolId: "icon-[name]"
      })
      .end();

    // set preserveWhitespace
    config.module
      .rule("vue")
      .use("vue-loader")
      .loader("vue-loader")
      .tap(options => {
        options.compilerOptions.preserveWhitespace = true;
        return options;
      })
      .end();

    config.when(true, config => {
      config.plugin("html").tap(options => {
        options[0].cVersion = Date.now();
        options[0].pPath = process.env.VUE_APP_MPRES_PATH;
        return options;
      });
    });

    config.when(process.env.NODE_ENV !== "development", config => {
      config
        .plugin("ScriptExtHtmlWebpackPlugin")
        .after("html")
        .use("script-ext-html-webpack-plugin", [
          {
            // `runtime` must same as runtimeChunk name. default is `runtime`
            inline: /runtime\..*\.js$/
          }
        ])
        .end();
      config.optimization.splitChunks({
        chunks: "all",
        cacheGroups: {
          libs: {
            name: "chunk-libs",
            test: /[\\/]node_modules[\\/]/,
            priority: 10,
            chunks: "initial" // only package third parties that are initially dependent
          },
          elementUI: {
            name: "chunk-elementUI", // split elementUI into a single package
            priority: 20, // the weight needs to be larger than libs and app or it will be packaged into libs or app
            test: /[\\/]node_modules[\\/]_?element-ui(.*)/ // in order to adapt to cnpm
          },
          commons: {
            name: "chunk-commons",
            test: resolve("src/components"), // can customize your rules
            minChunks: 3, //  minimum common number
            priority: 5,
            reuseExistingChunk: true
          }
        }
      });
      config.optimization.runtimeChunk("single");
    });
  }
};
