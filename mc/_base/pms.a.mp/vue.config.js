"use strict";
const path = require("path");
const defaultSettings = require("./src/settings.js");

function resolve(dir) {
  return path.join(__dirname, dir);
}

// 从 VUE_APP_LOCAL_BASE 派生 mpHost，避免依赖 VUE_APP_COOKIE_DOMAIN（已从 env 文件删除）
const localEnv = process.env.VUE_APP_LOCAL_BASE || ''
const mpBase = localEnv.endsWith('/') ? localEnv.slice(0, -1) : localEnv
const mpHost = mpBase.replace(/^https?:\/\//, '')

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
  publicPath: "/a/pms/",
  outputDir: "dist",
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    host: "f.mp-t.mallcoo.cn",
    https: true,
    headers: {
      'Access-Control-Allow-Origin': '*' // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      //权限、菜单、用户api
      "^/authapi": {
        target: `${mpBase}/api/pmsn`,
        pathRewrite: { "^/authapi": "" },
        changeOrigin: true
      },
      //业务api
      "^/pmsapi": {
        target: `${mpBase}/api/pms`,
        pathRewrite: { "^/pmsapi": "" },
        changeOrigin: true
      },
      //自动退出
      "^/api": {
        target: process.env.VUE_APP_ROOT,
        changeOrigin: true
      }
    },
    disableHostCheck: true
  },
  configureWebpack: {
    // provide the app's title in webpack's name field, so that
    // it can be accessed in index.html to inject the correct title.
    name: name,
    devtool: "#source-map",
    resolve: {
      alias: {
        "@": resolve("src")
      }
    },
    output: {
      library: 'PmsApp', // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: 'umd', // 输出格式为 UMD
      jsonpFunction: 'webpackJsonp_PmsApp' // 避免与其他应用冲突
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
    
    config.module
      .rule('fonts')
      .test(/\.(woff2?|eot|ttf|otf)(\?.*)?$/)
      .use('url-loader')
      .loader('url-loader')
      .options({
        limit: 10000,
        name: 'fonts/[name].[hash:7].[ext]',
        // 在 qiankun 环境中使用绝对路径
        publicPath: process.env.NODE_ENV !== 'development' ? `https://${mpHost}/a/pms/` : 'https://f.mp-t.mallcoo.cn:8080/a/pms/'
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
        publicPath: process.env.NODE_ENV !== 'development' ?
          `https://${mpHost}/a/pms/` :
          'https://f.mp-t.mallcoo.cn:8099/a/pms/'
      })
      .end();

    config.when(true, config => {
      config.plugin("html").tap(options => {
        options[0].cVersion = Date.now();
        options[0].pPath = process.env.VUE_APP_RESOURCE_PATH + '/mp/js/status.js';
        options[0].rPath = process.env.VUE_APP_RESOURCE_PATH;
        options[0].icoFavicon = `${process.env.VUE_APP_PIC_ROOT}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`;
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
