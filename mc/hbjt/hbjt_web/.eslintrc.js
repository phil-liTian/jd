module.exports = {
  root: true,
  env: {
    node: true,
  },
  extends: [
    'plugin:vue/vue3-essential',
    '@vue/airbnb',
    '@vue/typescript/recommended',
  ],
  parserOptions: {
    ecmaVersion: 2020,
  },
  rules: {
    'no-console': 'off',
    'no-debugger': 'off',
    'no-undef': 'off',
    camelcase: 'off',
    'no-return-assign': 'off',
    'guard-for-in': 'off',
    'consistent-return': 'off',
    'no-restricted-syntax': 'off',
    'no-unused-expressions': 'off',
    '@typescript-eslint/ban-ts-comment': 'off',
    '@typescript-eslint/no-var-requires': 'off',
    '@typescript-eslint/no-unused-vars': 'off',
    '@typescript-eslint/no-explicit-any': 'off',
    '@typescript-eslint/explicit-module-boundary-types': 'off',
    'import/no-named-as-default-member': 'off',
    'import/no-named-as-default': 'off',
    'vue/max-len': 'off',
    'import/extensions': 'off',
    'class-methods-use-this': 'off',
    'linebreak-style': ['off', 'windows'],
    'no-param-reassign': 'off',
    'vue/no-mutating-props': 'off',
    'import/order': 'off',
    'import/no-unresolved': 'off',
    'import/prefer-default-export': 'off',
    'no-underscore-dangle': 'off',
    'object-curly-newline': 'off',
    'global-require': 'off',
    '@typescript-eslint/no-non-null-assertion': 'off',
    'no-nested-ternary': 0,
    'vuejs-accessibility/click-events-have-key-events': 0,
    'vuejs-accessibility/tabindex-no-positive': 'off',
    'vue/no-setup-props-destructure': 'off',
    'vuejs-accessibility/form-control-has-label': 'off',
    'prefer-promise-reject-errors': 'off',
    'vue/multi-word-component-names': 0,
    'vue/html-button-has-type': 0,
    'no-useless-escape': 0,
    'no-misleading-character-class': 0,
    'vuejs-accessibility/anchor-has-content': 0,
    'vue/no-use-v-if-with-v-for': 'off',
    'import/no-extraneous-dependencies': 'off',
  },
  overrides: [
    {
      files: [
        // '**/__tests__/*.{j,t}s?(x)',
        // '**/tests/unit/**/*.spec.{j,t}s?(x)',
        '**/**/*.spec.(ts|tsx)',
      ],
      env: {
        jest: true,
      },
    },
  ],

  settings: {
    'import/resolver': {
      alias: {
        map: [
          ['@', './src'],
        ],
      },
      node: {
        paths: ['src'],
        extensions: ['.js', '.ts', '.tsx', 'jsx', '.vue'],
      },
    },
  },
};
