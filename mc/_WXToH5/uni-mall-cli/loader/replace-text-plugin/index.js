class ReplaceTextPlugin {
  constructor(options) {
    this.options = options
  }

  apply(compiler) {
    compiler.hooks.emit.tapAsync('ReplaceTextPlugin', (compilation, callback) => {
      Object.keys(compilation.assets).forEach((filename) => {
        let source = compilation.assets[filename].source()
        if (typeof source === 'string' && Array.isArray(this.options.replaceArray)) {
          this.options.replaceArray.forEach((item) => {
            source = source.replace(item.search, item.replace)
          })
          compilation.assets[filename] = {
            source: () => source,
            size: () => source.length,
          }
        }
      })

      callback()
    })
  }
}

module.exports = ReplaceTextPlugin
