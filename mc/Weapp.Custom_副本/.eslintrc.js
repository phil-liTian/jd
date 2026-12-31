module.exports = {
  // 用于预定义全局变量
  env: {
    es6: true, // 启动es6全局变量
    browser: true, // 浏览器全局变量window, document等
    node: true, // 启用node全局变量global等
  },
  parserOptions: {
    // 解析器选项
    parser: '@typescript-eslint/parser',
    /**
     * 指定你想要支持的 JavaScript 语言选项、可以使用 6、7、8、9 或 10 来指定你想要使用的 ECMAScript 版本
     * 你也可以用使用年份命名的版本号指定为 2015（同 6），2016（同 7），或 2017（同 8）或 2018（同 9）或 2019 (same as 10)
     */
    ecmaVersion: 2020,
    // 设置为 "script" (默认) 或 "module"（如果你的代码是 ECMAScript 模块)。
    sourceType: 'module',
    /**
     * EcmaFeatures是个对象，表示你想使用的额外的语言特性
     *  globalReturn - 允许在全局作用域下使用 return 语句
     *  impliedStrict - 启用全局 strict mode (如果 ecmaVersion 是 5 或更高)
     *  jsx - 启用 JSX
     */
    ecmaFeatures: {
    },
  },
  plugins: ['babel'], // 引入第三方规则，可以省略包名的前缀 eslint-plugin-
  extends: ['plugin:@typescript-eslint/recommended'], // 引入最佳规则设置，// 可以省略包名的前缀 eslint-config-
  // 默认情况下，ESLint 使用 Espree，但因为我们使用了 babel，我们还需要使用 Babel-ESLint
  globals: {
    wx: null,
    App: null,
    Page: null,
    getApp: null,
    Component: null,
    getCurrentPages: null,
    Behavior: null,
    requirePlugin: null,
  },
  // 更改或覆盖添加的规则 off warn error
  rules: {
    indent: ['warn', 2],
    camelcase: [
      'error',
      { 'properties': 'always', allow: ['ua_page'] },
    ],
    // 'spaced-comment': [
    //   'error',
    //   'always',
    //   {
    //     block: {
    //       exceptions: ['*'],
    //       balanced: true,
    //     },
    //   },
    // ],
    'comma-dangle': ['error', {
      'arrays': 'always-multiline',
      'objects': 'always-multiline',
      'imports': 'never',
      'exports': 'never',
      'functions': 'never',
    }], // 最后一个元素增加,
    'quotes': ['error', 'single'], // js单引号
    'semi': ['error', 'never', { 'beforeStatementContinuationChars': 'always' }],
    'prefer-template': 1, // 使用模版字符串
    'template-curly-spacing': 2, // 要求或禁止模板字符串中的嵌入表达式周围空格的使用
    /** *********  符号规约（3条）  ****************/
    'space-before-function-paren': 'error', // 强制在 function的左括号之前使用一致的空格，级别：Warning
    'space-infix-ops': 'error', // 要求操作符周围有空格，级别：Error
    'space-unary-ops': 'error', // 要求或禁止在一元操作符之前或之后存在空格，级别：Error


    /** ****  变量声明 （4条） *********/
    'no-delete-var': 'error', // 禁止删除变量，级别：Critical
    'no-shadow-restricted-names': 'error', // 禁止将标识符定义为受限的名字， 级别：Major
    'no-unused-vars': 'off', // 禁用特定的全局变量（在ts中使用为off）， 级别：Warning
    'no-undef': 'error', // 禁用未声明的变量，级别：Major


    /** ****  逻辑错误（18条） *********/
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
    'eqeqeq': 'error', // 必须使用 === 或 !==，禁止使用 == 或 !=， 级别：级别：Major
    'no-alert': 'error', // 禁止使用 alert， 级别：Warning
    'default-case': 'error', // switch 语句必须有 default， 级别：Major
    'require-await': 'error', // async 函数中必须存在 await 语句， 级别：Warning

    /** ****  ES6（7条）  *********/
    'constructor-super': 'error', // 要求在构造函数中有 super() 的调用， 级别：Blocker
    'no-class-assign': 'error', // 禁止修改类声明的变量， 级别：Major
    'no-const-assign': 'error', // 禁止修改const声明的变量， 级别：Blocker
    'no-dupe-class-members': 'error', // 禁止类成员中出现重复的名称， 级别：Major
    'no-new-symbol': 'error', // 禁止 Symbolnew 操作符和 new 一起使用， 级别：Blocker
    'no-this-before-super': 'error', // 禁止在构造函数中，在调用super()之前使用this或super， 级别：Critical
    'no-duplicate-imports': 'error', // 禁止重复导入模块， 级别：Warning

    /** ****   Typescript (8条) *********/
    '@typescript-eslint/ban-types': 'error', // 不允许使用某些类型， 级别：Major
    '@typescript-eslint/no-empty-interface': 'error', // 不允许声明空接口， 级别：Major
    '@typescript-eslint/no-extra-non-null-assertion': 'error',  // 禁止额外的非空断言，级别：Major
    '@typescript-eslint/no-misused-new': 'error', // 强制有效的使用new和constructor, 级别：Major
    '@typescript-eslint/no-non-null-asserted-optional-chain': 'error',  // 不允许在可选链表达式后使用非空断言, 级别：Critical
    '@typescript-eslint/no-non-null-assertion': 'warn', // !禁止使用后缀运算符进行非空断言, 级别：Major
    '@typescript-eslint/no-unnecessary-type-constraint': 'error', // 禁止对泛型类型进行不必要的约束, 级别：Major
    '@typescript-eslint/no-unused-vars': 'error', // 禁止未使用的变量，级别：Major
    '@typescript-eslint/no-var-requires': 'off', // 禁止使用require
  },
  overrides: [
    // 为特定类型的文件指定环境
    {
      files: [
        '**/__tests__/*.{j,t}s?(x)',
        '**/tests/unit/**/*.spec.{j,t}s?(x)',
      ],
      env: {
        jest: true, // Jest 全局变量。
      },
    },
    {
      // 若要禁用一组文件的配置文件中的规则，请使用 overrides 和 files。例如:
      files: ['*-test.js', '*.spec.js'],
      rules: {},
    },
    {
      // 禁用对.wxs文件的所有ESLint规则
      files: ['*.wxs'],
      rules: {
        'prefer-template': 0, // 使用模版字符串
      },
    },
  ],
}
