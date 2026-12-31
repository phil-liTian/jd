module.exports = {
  root: true,
  env: {
    node: true
  },
  extends: [
    'plugin:vue/vue3-essential',
    '@vue/standard'
  ],
  parserOptions: {
    parser: '@babel/eslint-parser',
      // 禁用 Babel 配置文件检查
    requireConfigFile: false,
    // 其他必要配置（如 ECMAScript 版本）
    ecmaVersion: 2020,
    sourceType: 'module'
  },
  rules: {
    'no-console': process.env.NODE_ENV === 'production' ? 'warn' : 'off',
    'no-debugger': process.env.NODE_ENV === 'production' ? 'warn' : 'off',
    "vue/multi-word-component-names": "off",
    "space-before-function-paren": "off",
    "no-trailing-spaces": "off"
  },
  // parser: '@babel/eslint-parser',
  // parserOptions: {
  //   // 禁用 Babel 配置文件检查
  //   requireConfigFile: false,
  //   // 其他必要配置（如 ECMAScript 版本）
  //   ecmaVersion: 2020,
  //   sourceType: 'module'
  // },
}
