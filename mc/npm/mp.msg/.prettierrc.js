module.exports = {
  // 行末分号
  semi: true,
  trailingComma: "none", //对象最后一个属性加逗号
  singleQuote: false, //是否必须单引号
  printWidth: 100,

  // JSX双引号
  jsxSingleQuote: false, // 尽可能使用尾随逗号(包括函数参数)
  bracketSpacing: true, // > 标签放在最后一行的末尾，而不是单独放在下一行
  jsxBracketSameLine: false, // 箭头圆括号
  arrowParens: "avoid", // 在文件顶部插入一个特殊的 @format 标记，指定文件格式需要被格式化。
  insertPragma: false, // 缩进
  //tabWidth: 2, // 使用tab还是空格
  useTabs: false // 行尾换行格式
  //endOfLine: "auto",
  //HTMLWhitespaceSensitivity: "ignore"
};
