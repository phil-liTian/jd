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
        if (typeof source === 'string' && Array.isArray(this.options.replaceArray)) {
          // 替换文件内容
          this.options.replaceArray.forEach(item => {
            source = source.replace(item.search, item.replace);
            // 更新资源内容
            compilation.assets[filename] = {
              source: () => source = (isBuffer ? Buffer.from(source, 'utf-8') : source),
              size: () => source.length
            };
          })
        }
      });
      callback();
    });
  }
}

module.exports = ReplaceTextPlugin;