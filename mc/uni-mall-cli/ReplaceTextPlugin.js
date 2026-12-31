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

module.exports = ReplaceTextPlugin;