"use strict";
const path = require("path");
const defaultSettings = require("./src/settings.js");

function resolve (dir) {
  return path.join(__dirname, dir);
}

const name = defaultSettings.title || "运营平台"; // page title
const ReplaceTextPlugin = require('./ReplaceTextPlugin');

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
  publicPath: "/a/home/",
  outputDir: "dist",
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    host: "f.mp-base.mallcoo.net",
    port: "8088",
    headers: {
      'Access-Control-Allow-Origin': '*' // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      //权限、菜单、用户api
      "^/authapi": {
        target: `${process.env.VUE_APP_ROOT}api/pmsn/`,
        pathRewrite: { "^/authapi": "" },
        changeOrigin: true
      },
      //业务api
      "^/mpapi": {
        target: `${process.env.VUE_APP_ROOT}api/home/`,
        pathRewrite: { "^/mpapi": "" },
        changeOrigin: true
      },
      //组织架构api
      "^/pmsnapi": {
        target: `${process.env.VUE_APP_ROOT}api/pmsn/`,
        pathRewrite: { "^/pmsnapi": "" },
        changeOrigin: true
      },
      //pms api
      "^/pmsapi": {
        target: `${process.env.VUE_APP_ROOT}api/pms/`,
        pathRewrite: { "^/pmsapi": "" },
        changeOrigin: true
      },
      //自动退出
      "^/api": {
        target: process.env.VUE_APP_ROOT,
        changeOrigin: true
      },
      "^/sampleapi": {
        target: process.env.VUE_APP_ROOT,
        pathRewrite: { "^/sampleapi": "" },
        changeOrigin: true
      }
    },
    after: require("./mock/mock-server.js"),
    disableHostCheck: true
  },
  configureWebpack: config => {
    // 配置 qiankun 微前端 output
    config.output = Object.assign(config.output, {
      library: 'HomeApp', // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: 'umd', // 输出格式为 UMD
      jsonpFunction: 'webpackJsonp_HomeApp' // 避免与其他应用冲突
    });
    
    config.plugins.push(new ReplaceTextPlugin({
      test: /\.(vue|js|scss|css|html)$/,
      replaceArray: [
        {
          search: /\/@sources_i1/g,
          replace: process.env.VUE_APP_PIC_ROOT,
        },
        {
          search: /\/@sources_res/g,
          replace: process.env.VUE_APP_RES,
        }
      ]
    }))
  },
  chainWebpack (config) {
    config.plugins.delete("preload");
    config.plugins.delete("prefetch");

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
        publicPath: process.env.NODE_ENV !== 'development' ? `${process.env.VUE_APP_ROOT}a/home/` : 'http://f.mp-t.mallcoo.cn:8088/a/home/'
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
          `${process.env.VUE_APP_ROOT}a/home/` :
          'https://f.mp-t.mallcoo.cn:8088/a/home/'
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
        options[0].rPath = process.env.VUE_APP_RES;
        const resBase = (process.env.VUE_APP_RES || '').replace(/\/+$/, '');
        options[0].pPath = `${resBase}/mp/js/status.js`;
        options[0].icoFavicon = `${process.env.VUE_APP_PIC_ROOT}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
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
