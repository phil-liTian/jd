const path = require('path')

module.exports = {

    devServer: {
        host: 'test.m-t.mallcoo.cn',
        // host: '192.168.0.17', 
        port: 9000,
        open: false,
        proxy: {
            "/api": {
                target: "https://m-t.mallcoo.cn",
                // pathRewrite: {"^/api" : ""}
            }
        }
    },
    publicPath: process.env.NODE_ENV === 'development' ? '/a/game' : './',
    outputDir: 'dist',
    assetsDir: 'static',
    configureWebpack: config => {
        config.entry.app = ['babel-polyfill', './src/main.js']
        config.resolve.alias = {
            '@': path.join(__dirname, 'src'),
            '@css': path.join(__dirname, 'src/assets/scss')
        }
        config.performance = {
            maxEntrypointSize: 10000000,
            maxAssetSize: 10000000
        }
    },
    chainWebpack(config) {
        config
            .when(process.env.NODE_ENV === 'development', config => config.devtool('cheap-source-map'))

        config.module
            .rule('')

        config.output.filename('static/js/[name].[hash].js').chunkFilename('static/js/[name].[hash].js').end()

        config.plugins.delete('preload') 
        config.plugins.delete('prefetch') 

    } 
}