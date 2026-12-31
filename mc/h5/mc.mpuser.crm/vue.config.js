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
class ReplaceTextPlugin {
  constructor(options) {
    this.options = options;
  }

  apply(compiler) {
    compiler.hooks.emit.tapAsync("ReplaceTextPlugin", (compilation, callback) => {
      // 遍历所有编译过的资源文件
      Object.keys(compilation.assets).forEach(filename => {
        // 获取原始的源内容
        let source = compilation.assets[filename].source();
        // 如果是字符串，进行替换操作
        if (typeof source === "string" && Array.isArray(this.options.replaceArray)) {
          // 循环替换多个替换规则
          this.options.replaceArray.forEach(item => {
            source = source.replace(item.search, item.replace);
          });
          // 更新资源内容
          compilation.assets[filename] = {
            source: () => source,
            size: () => source.length
          };
        }
      });

      callback();
    });
  }
}

module.exports = {
  /**
   * You will need to set publicPath if you plan to deploy your site under a sub path,
   * for example GitHub Pages. If you plan to deploy your site to https://foo.github.io/bar/,
   * then publicPath should be set to "/bar/".
   * In most cases please use '/' !!!
   * Detail: https://cli.vuejs.org/config/#publicpath
   */
  publicPath: process.env.VUE_APP_PUBLIC_PATH,
  outputDir: "dist",
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    host: "f.mp-t.mallcoo.cn",
    port: 8099,
    open: true,
    https: true,
    headers: {
      "Access-Control-Allow-Origin": "*" // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      "^/pmsnapi": {
        target: process.env.VUE_APP_PMSN_LOCAL,
        changeOrigin: true,
        pathRewrite: { "^/pmsnapi": "" }
      },
      "^/crmapi": {
        target: process.env.VUE_APP_LOCAL,
        changeOrigin: true,
        pathRewrite: { "^/crmapi": "" }
      },
      "^/authapi": {
        target: "https://mp-t.mallcoo.cn/",
        pathRewrite: { "^/authapi": "/api" },
        changeOrigin: true
      },
      "^/api": {
        target: "https://mp-t.mallcoo.cn/",
        changeOrigin: true
      }
    },
    // after: require("./mock/mock-server.js"),
    disableHostCheck: true
  },
  configureWebpack: {
    // provide the app's title in webpack's name field, so that
    // it can be accessed in index.html to inject the correct title.
    name: name,
    devtool: process.env.ENV !== "production" ? "source-map" : "hidden-source-map",
    resolve: {
      alias: {
        "@": resolve("src")
      }
    },
    output: {
      library: "Crm3App", // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: "umd", // 输出格式为 UMD
      jsonpFunction: "webpackJsonp_Crm3App" // 避免与其他应用冲突
    },
    plugins: [
      new ReplaceTextPlugin({
        // 需要的替换规则数组
        replaceArray: [
          // 替换规则1
          {
            test: /\.(vue|js|scss|css)$/, // 需要处理的文件
            search: /\/@sources_i1/g, // 占位域名（占位域名以/开头）
            replace: process.env.VUE_APP_PIC_ROOT // 配置文件中目标域名
          }
          // 替换规则2
        ]
      })
    ]
  },
  chainWebpack(config) {
    config.plugins.delete("preload"); // TODO: need test
    config.plugins.delete("prefetch"); // TODO: need test

    // set svg-sprite-loader
    config.module.rule("svg").exclude.add(resolve("src/icons")).end();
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
      .rule("fonts")
      .test(/\.(woff2?|eot|ttf|otf)(\?.*)?$/)
      .use("url-loader")
      .loader("url-loader")
      .options({
        limit: 10000,
        name: "fonts/[name].[hash:7].[ext]",
        // 在 qiankun 环境中使用绝对路径
        publicPath:
          process.env.NODE_ENV !== "development"
            ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/crm3/`
            : "https://f.mp-t.mallcoo.cn:8099/a/crm3/"
      })
      .end();

    // 修复 qiankun 环境中图片资源路径问题
    config.module
      .rule("images")
      .test(/\.(png|jpe?g|gif|webp)(\?.*)?$/)
      .use("url-loader")
      .loader("url-loader")
      .options({
        limit: 10000,
        name: "img/[name].[hash:7].[ext]",
        // 在 qiankun 环境中使用绝对路径
        publicPath:
          process.env.NODE_ENV !== "development"
            ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/crm3/`
            : "https://f.mp-t.mallcoo.cn:8099/a/crm3/"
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
        options[0].pPath = process.env.VUE_APP_PUBLIC_PATH;
        options[0].rPath = process.env.VUE_APP_MPRES_PATH;
        options[0].imagePath = process.env.VUE_APP_PIC_ROOT;
        return options;
      });
    });

    config.when(true, config => {
      config.plugin("html").tap(options => {
        options[0].cVersion = Date.now();
        options[0].pmsPath = process.env.VUE_APP_MPRES_PATH;
        options[0].imagePath = process.env.VUE_APP_PIC_ROOT;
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
