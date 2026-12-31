/* eslint-disable no-console */
const path = require('path')
const TransformPages = require('uni-read-pages')
const { webpack } = new TransformPages()
const CopyWebpackPlugin = require('copy-webpack-plugin')
const vueInsetLoader = path.resolve(__dirname, './loader/vue-inset-loader/index')
class ReplaceTextPlugin {
  constructor(options) {
    this.options = options;
  }

  apply (compiler) {
    compiler.hooks.emit.tapAsync('ReplaceTextPlugin', (compilation, callback) => {
      // 遍历所有编译过的资源文件
      Object.keys(compilation.assets).forEach((filename) => {
        // 获取原始的源内容
        let source = compilation.assets[filename].source();
        // 如果是字符串，进行替换操作
        if (typeof source === 'string' && Array.isArray(this.options.replaceArray)) {
          // 循环替换多个替换规则
          this.options.replaceArray.forEach((item) => {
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
function dev () {
  if (process.env.UNI_PLATFORM !== 'mp-alipay') {
    return []
  }
  return [
    new CopyWebpackPlugin([
      {
        from: path.join(__dirname, './src/ext_alipay.json'),
        to: path.join(__dirname, 'dist', process.env.NODE_ENV === 'production' ? 'build' : 'dev', process.env.UNI_PLATFORM, 'ext.json'),
      },
    ]),
  ]
}
module.exports = {
  chainWebpack: (config) => {
    config.module
      .rule('vue')
      .test(/\.vue$/)
      .use(vueInsetLoader)
      .loader(vueInsetLoader)
      .options({
        insetPath: path.resolve(__dirname, './src/inset.json'),
        pagesPath: path.resolve(__dirname, './src/pages.json'),
      })
      .end()
  },
  configureWebpack: {
    cache: {
      type: 'filesystem',
      buildDependencies: {
        config: [__filename]
      }
    },
    plugins: [
      new webpack.DefinePlugin({
        ROUTES: webpack.DefinePlugin.runtimeValue(() => {
          const tfPages = new TransformPages({
            includes: ['path', 'name', 'aliasPath', 'animation', 'meta', 'rule'],
          })
          return JSON.stringify(tfPages.routes)
        }, true),
      }),
      ...dev(),
      new webpack.ProgressPlugin((percentage) => {
        percentage === 1 ? console.log('编译完成：100.00%') : console.log(`编译进度：${(percentage * 100).toFixed(2)}%`)
      }),
      new ReplaceTextPlugin({
        replaceArray: [
          // 替换规则1
          {
            test: /\.(vue|js|scss|css)$/,
            search: /\/@sources_i1/g,
            replace: process.env.VUE_APP_IMG_DOMAIN, 
          },
          // 替换规则2
          {
            test: /\.(vue|js|scss|css)$/,
            search: /\/@sources_res/g,
            replace:process.env.VUE_APP_MPRES,
          }
        ]
      })
    ],
  },
}
