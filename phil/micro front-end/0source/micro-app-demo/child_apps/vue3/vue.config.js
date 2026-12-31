module.exports = {
  outputDir: 'vue3',
  publicPath: '/child/vue3/',
  productionSourceMap: false,
  devServer: {
    hot: false,
    disableHostCheck: true,
    port: 4009,
    open: false,
    overlay: {
      warnings: false,
      errors: true,
    },
    headers: {
      'Access-Control-Allow-Origin': '*',
    },
  },
  lintOnSave: false,
  // 自定义webpack配置
  configureWebpack: {
    module: {
      rules: [
        {
          test: /\.js$/,
          include: [
            // 处理node_modules中需要转译的包
            /node_modules[\\/]aieditor/,
            /node_modules[\\/]mc_editor_v3/,
          ],
          use: {
            loader: 'babel-loader',
            options: {
              presets: ['@babel/preset-env'],
              plugins: [
                // 使用现有的babel配置，这些插件通常已经包含在@babel/preset-env中
              ]
            }
          }
        }
      ]
    }
  },
}
