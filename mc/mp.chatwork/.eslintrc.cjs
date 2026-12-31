/* eslint-env node */
require('@rushstack/eslint-patch/modern-module-resolution')
/**
 * @describe: 京东集团-Web（JS/TS）代码规范 V1.0.0 https://joyspace.jd.com/pages/rfw1VSROp1lw0oCo04cL  http://xingyun.jd.com/codingRoot/jdfe-web/common_eslint_standard/
 * @user: holmes
 * @date: 2025/05/20 16:45:05
 * @params:
 * @return:
 */

module.exports = {
  root: true,
  parser: 'vue-eslint-parser',
  ignorePatterns: ['node_modules/**'],
  parserOptions: {
    parser: '@typescript-eslint/parser',
    ecmaVersion: 'latest',
    sourceType: 'module',
    ecmaFeatures: {
      jsx: true,
    },
  },
  env: {
    // 指定环境
    node: true, // Node.js 全局变量和 Node.js 作用域
    browser: true, // 浏览器环境中的全局变量,
    es6: true, //
  },
  globals: {
    // 在一个源文件里使用全局变量，按照项目需求自定义
    document: 'readonly',
    navigator: 'readonly',
    window: 'readonly',
    onMounted: 'readonly',
    ref: 'readonly',
    reactive: 'readonly',
    watch: 'readonly',
    computed: 'readonly',
  },
  plugins: ['vue', '@typescript-eslint'],
  extends: ['eslint:recommended', 'plugin:vue/vue3-recommended', 'plugin:@typescript-eslint/recommended'],
  rules: {
    camelcase: [
      'error',
      {
        allow: ['^UNSAFE_'],
        properties: 'never',
        ignoreGlobals: true,
      },
    ],
    'vue/no-static-inline-styles': 'error', // 禁止静态行内style
    'vue/multi-word-component-names': 'off', // 允许index.vue

    /** 注释规约 */
    // 注释的斜线或 * 后必须有空格， 级别：Warning
    'spaced-comment': [
      'error',
      'always',
      {
        block: {
          exceptions: ['*'],
          balanced: true,
        },
      },
    ],

    /** 符号规约（1条） */
    'space-before-function-paren': 'error', // 强制在 function的左括号之前使用一致的空格，级别：Warning

    /** 变量声明 （4条） */
    'no-delete-var': 'error', // 禁止删除变量，级别：Critical
    'no-shadow-restricted-names': 'error', // 禁止将标识符定义为受限的名字， 级别：Major
    'no-unused-vars': 'off', // 禁用特定的全局变量（在ts中使用为off）， 级别：Warning
    'no-undef': 'error', // 禁用未声明的变量，级别：Major

    /** 逻辑错误（18条） */
    'for-direction': 'error', // 强制 “for” 循环中更新子句的计数器朝着正确的方向移动， 级别：Critical
    'no-compare-neg-zero': 'error', // 禁止与 -0 进行比较， 级别：Major
    'no-cond-assign': 'error', // 禁止条件表达式中出现赋值操作符， 级别：Critical
    'no-constant-condition': 'error', // 禁止在条件中使用常量表达式， 级别：Major
    'no-dupe-args': 'error', // 禁止 function 定义中出现重名参数， 级别：Critical
    'no-dupe-keys': 'error', // 禁止对象字面量中出现重复的 key，级别：Critical
    'no-duplicate-case': 'error', // 禁止出现重复的 case 标签，级别：Critical
    'no-invalid-regexp': 'error', // 禁止 RegExp 构造函数中存在无效的正则表达式字符串， 级别：Blocker
    'no-obj-calls': 'error', // 禁止把全局对象作为函数调用， 级别：Blocker
    'no-unsafe-negation': 'error', // 禁止对关系运算符的左操作数使用否定操作符， 级别：Critical
    'use-isnan': 'error', // 要求使用 isNaN() 检查 NaN，级别：Blocker
    'no-fallthrough': 'error', // 禁止 case 语句落空， 级别：Critical
    'no-global-assign': 'error', // 禁止对原生对象或只读的全局对象进行赋值， 级别：级别：Blocker
    'no-with': 'error', // 禁用 with 语句， 级别：Warning
    eqeqeq: 'error', // 必须使用 === 或 !==，禁止使用 == 或 !=， 级别：级别：Major
    'no-alert': 'error', // 禁止使用 alert， 级别：Warning
    'default-case': 'error', // switch 语句必须有 default， 级别：Major
    'require-await': 'error', // async 函数中必须存在 await 语句， 级别：Warning

    /** ES6（7条） */
    'constructor-super': 'error', // 要求在构造函数中有 super() 的调用， 级别：Blocker
    'no-class-assign': 'error', // 禁止修改类声明的变量， 级别：Major
    'no-const-assign': 'error', // 禁止修改const声明的变量， 级别：Blocker
    'no-dupe-class-members': 'error', // 禁止类成员中出现重复的名称， 级别：Major
    'no-new-symbol': 'error', // 禁止 Symbolnew 操作符和 new 一起使用， 级别：Blocker
    'no-this-before-super': 'error', // 禁止在构造函数中，在调用super()之前使用this或super， 级别：Critical
    'no-duplicate-imports': 'error', // 禁止重复导入模块， 级别：Warning

    /** Typescript (9条) */
    '@typescript-eslint/ban-types': 'error', // 不允许使用某些类型， 级别：Major
    '@typescript-eslint/no-empty-interface': 'error', // 不允许声明空接口， 级别：Major
    '@typescript-eslint/no-extra-non-null-assertion': 'error', // 禁止额外的非空断言，级别：Major
    '@typescript-eslint/no-misused-new': 'error', // 强制有效的使用new和constructor, 级别：Major
    '@typescript-eslint/no-non-null-asserted-optional-chain': 'error', // 不允许在可选链表达式后使用非空断言, 级别：Critical
    '@typescript-eslint/no-non-null-assertion': 'warn', // !禁止使用后缀运算符进行非空断言, 级别：Major
    '@typescript-eslint/no-unnecessary-type-constraint': 'error', // 禁止对泛型类型进行不必要的约束, 级别：Major
    '@typescript-eslint/no-unused-vars': 'error', // 禁止未使用的变量，级别：Major
    '@typescript-eslint/no-explicit-any': 'error', // 禁止使用any类型，级别：Major
  },
  overrides: [
    // 为特定类型的文件指定环境
    {
      files: ['**/__tests__/*.{j,t}s?(x)', '**/tests/unit/**/*.spec.{j,t}s?(x)'],
      env: {
        jest: true, // Jest 全局变量。
      },
    },
    {
      // 若要禁用一组文件的配置文件中的规则，请使用 overrides 和 files。例如:
      files: ['*-test.js', '*.spec.js'],
      rules: {},
    },
  ],
}
