<!--
 * @Author: phil
 * @Date: 2025-07-23 17:05:46
-->

## mp 模板项目

### 当前接入步骤

1. 当前需要跑起crm.base项目(由于MF站点 没有发到线上, 当前只能本地启动, 后续有线上版本后 可忽略)

```js
ssh://git@git.mallcoo.cn:33890/H5/crm.base.git
```

2. 修改constant常量 MenuIdentify 例如权限管理系统 /a/template/ -> /a/permission/

```text
template-mp/src/constant/index.ts
```

3. 修改 menu_data 中默认的appId

```text
template-mp/src/router/routes/guard/permission.ts;
```

### husky & commitlint 代码提交规范

### 默认接入MF

### ai rules 配置 包括团队规范、css规范、html规范、js规范

### 默认使用elemnet-plus

### 默认配置好了router和pinia

### 默认在开发环境引入mock库

### prettier配置

```json
{
  "semi": true,
  "singleQuote": true,
  "tabWidth": 2,
  "trailingComma": "es5",
  "printWidth": 100,
  "bracketSpacing": true,
  "arrowParens": "avoid",
  "endOfLine": "lf"
}
```

### eslint配置

```js
export default defineConfig(
  {
    ignores: ['**/*.cjs', 'src/assets/**', '.history/**', 'views/aichat/**', 'lib/**'],
  },
  [
    {
      files: ['**/*.{js,mjs,cjs,ts,mts,cts,vue}'],
      plugins: { js },
      extends: ['js/recommended'],
      languageOptions: { globals: globals.browser },
    },
    tseslint.configs.recommended,
    pluginVue.configs['flat/essential'],
    { files: ['**/*.vue'], languageOptions: { parserOptions: { parser: tseslint.parser } } },
    {
      rules: {
        '@typescript-eslint/no-explicit-any': 'off',
        'no-unused-expressions': 'off',
        '@typescript-eslint/no-unsafe-function-type': 'off',
        '@typescript-eslint/ban-ts-comment': 'off',
        '@typescript-eslint/no-empty-object-type': 'off',
        '@typescript-eslint/no-unused-expressions': 'off',
        'no-case-declarations': 'off',
        'no-undef': 'off',
        'no-used': 'off',
      },
    },
  ]
);
```
