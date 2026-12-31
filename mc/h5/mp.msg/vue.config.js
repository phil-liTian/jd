"use strict";
const path = require("path");
const CKEditorWebpackPlugin = require("@ckeditor/ckeditor5-dev-webpack-plugin");
const { styles } = require("@ckeditor/ckeditor5-dev-utils");
const defaultSettings = require("./src/settings.js");

function resolve (dir) {
  return path.join(__dirname, dir);
}
class ReplaceTextPlugin {
  constructor(options) {
    this.options = options;
  }

  apply (compiler) {
    compiler.hooks.emit.tapAsync('ReplaceTextPlugin', (compilation, callback) => {
      // 遍历所有编译过的资源文件
      Object.keys(compilation.assets).forEach((filename) => {
        // 获取原始的源内容
        let isBuffer = false
        let source = compilation.assets[filename].source();
        //判断是否是文件类型
        if (this.options.test.test(filename) && Buffer.isBuffer(source)) {
          source = source.toString('utf-8');
          isBuffer = true
        }
        // 如果是字符串，进行替换操作
        if (typeof source === 'string') {
          // 替换文件内容
          source = source.replace(this.options.search, this.options.replace);
          // 更新资源内容
          compilation.assets[filename] = {
            source: () => source = (isBuffer ? Buffer.from(source, 'utf-8') : source),
            size: () => source.length
          };
        }
      });
      callback();
    });
  }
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
  publicPath: "/a/msg2/",
  outputDir: "dist",
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    host: "fun1.mp-t.mallcoo.cn",
    port: "8085",
    https: true,
    open: true,
    headers: {
      'Access-Control-Allow-Origin': '*' // 允许跨域（关键，否则基座无法加载子应用资源）
    },
    proxy: {
      // start 消息中心插件
      "^/baseapi": {
        target: "https://mp-t.mallcoo.cn/",
        pathRewrite: { "^/baseapi": " " },
        changeOrigin: true
      },
      "^/msgbaseapi": {
        target: "https://msg.mp-t.mallcoo.cn/",
        pathRewrite: { "^/msgbaseapi": " " },
        changeOrigin: true
      },
      //权限、菜单、用户api
      "^/api": {
        target: "https://mp-t.mallcoo.cn/",
        changeOrigin: true
      },
      //系统跳转组件
      "^/sysapi": {
        target: "https://mp-t.mallcoo.cn/",
        pathRewrite: { "^/sysapi": "/api" },
        changeOrigin: true
      },
      //获取短链接
      "^/systemapi": {
        target: "https://mp-t.mallcoo.cn/",
        pathRewrite: { "^/systemapi": "" },
        changeOrigin: true
      },
      //业务api
      "^/messageapi": {
        target: process.env.VUE_APP_local,
        pathRewrite: { "^/messageapi": "" },
        changeOrigin: true
      },
      "^/api/msg2/": {
        target: "https://mp-t.mallcoo.cn/",
        changeOrigin: true
      }
    },
    disableHostCheck: true
  },
  configureWebpack: {
    // provide the app's title in webpack's name field, so that
    // it can be accessed in index.html to inject the correct title.
    name: name,
    devtool: "#eval-source-map",
    resolve: {
      alias: {
        "@": resolve("src")
      }
    },
    plugins: [
      // CKEditor needs its own plugin to be built using webpack.
      new CKEditorWebpackPlugin({
        // See https://ckeditor.com/docs/ckeditor5/latest/features/ui-language.html
        language: "zh-cn",

        // Append translations to the file matching the `app` name.
        translationsOutputFile: /app/
      }),
      new ReplaceTextPlugin({
        test: /\.(vue|js|scss|css|html)$/,
        search: /\/@pic/g,
        replace: process.env.VUE_APP_pic,
      })
    ],
    output: {
      library: 'MsgApp', // 子应用名称（需与主应用注册的 name 一致）
      libraryTarget: 'umd', // 输出格式为 UMD
      jsonpFunction: 'webpackJsonp_MsgApp' // 避免与其他应用冲突
    }
  },
  chainWebpack (config) {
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

    config.module
      .rule("svg")
      .exclude.add(path.join(__dirname, "node_modules", "@ckeditor"))
      .end();

    config.module
      .rule("cke-svg")
      .test(/ckeditor5-[^/\\]+[/\\]theme[/\\]icons[/\\][^/\\]+\.svg$/)
      .use("raw-loader")
      .loader("raw-loader");

    config.module
      .rule("cke-css")
      .test(/ckeditor5-[^/\\]+[/\\].+\.css$/)
      .use("postcss-loader")
      .loader("postcss-loader")
      .tap(() => {
        return {
          postcssOptions: styles.getPostCssConfig({
            themeImporter: {
              themePath: require.resolve("@ckeditor/ckeditor5-theme-lark")
            },
            minify: true
          })
        };
      });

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
        publicPath: process.env.NODE_ENV !== 'development' ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/msg2/` : 'https://fun1.mp-t.mallcoo.cn:8085/a/msg2/'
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
        publicPath: process.env.NODE_ENV !== 'development' ? `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/msg2/` : 'https://fun1.mp-t.mallcoo.cn:8086/a/msg2/'
      })
      .end();

    config.when(true, config => {
      config.plugin("html").tap(options => {
        options[0].cVersion = Date.now();
        options[0].pPath = process.env.VUE_APP_PUBLIC_PATH;
        options[0].rPath = process.env.VUE_APP_RESOURCE_PATH;
        options[0].icoFavicon = `${process.env.VUE_APP_pic}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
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
  },
  transpileDependencies: ["mp.layout"]
};
