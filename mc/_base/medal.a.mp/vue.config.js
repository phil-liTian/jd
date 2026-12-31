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
  publicPath: "/a/medal/",
  outputDir: "dist",
  lintOnSave: false,
  productionSourceMap: false,
  devServer: {
    host: "f.mp-t.mallcoo.cn",
    port: "8085",
    https: true,
    open: true,
    proxy: {
      "^/authapi": {
        target: process.env.VUE_APP_LOCAL,
        pathRewrite: { "^/authapi": "/api" },
        changeOrigin: true
      },
      "^/sysapi": {
        target: process.env.VUE_APP_LOCAL,
        pathRewrite: { "^/sysapi": "/api" },
        changeOrigin: true
      },
      "^/medalapi": {
        target: process.env.VUE_APP_MEDALLOCAL,
        pathRewrite: { "^/medalapi": "" },
        changeOrigin: true
      },
      "^/baseapi": {
        target: process.env.VUE_APP_LOCAL,
        pathRewrite: { "^/baseapi": "" },
        changeOrigin: true
      },
      //自动退出
      "^/api": {
        target: process.env.VUE_APP_LOCAL,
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
        search: /\/@sources_i1/g,
        replace: process.env.VUE_APP_PIC_ROOT,
      })
    ]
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
    config.when(true, config => {
      config.plugin("html").tap(options => {
        options[0].cVersion = Date.now();
        options[0].pPath = process.env.VUE_APP_MPRES_PATH;
        options[0].rPath = process.env.VUE_APP_MPRES_PATH;
        return options;
      });
    });
    config.when(process.env.NODE_ENV !== "development", config => {
      config.plugin("html").tap(options => {
        options[0].icoFavicon = `${process.env.VUE_APP_PIC_ROOT}/sp_mall/7cv65ed4-e783-4b41-8ee7-90138e2d513b.ico`
        return options;
      });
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
