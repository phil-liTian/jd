# Quality Standards — 风控中心

## 1 Code Style

项目遵循 `.joycode/rules/` 下的 5 份团队编码规范，优先级高于 ESLint/Prettier 默认配置：

| File | Coverage |
|------|----------|
| `团队规范.mdc` | 命名、HTML、CSS、取值、错误捕获、Vue/React、JS、提交、注释、逻辑、性能 |
| `Vue规范.mdc` | 组件、Props、Data、Events、模板、样式、生命周期、路由、状态管理、性能 |
| `JS规范.mdc` | 变量、箭头函数、模板字符串、函数、异步、数组/对象、错误处理、模块化、性能 |
| `CSS规范.mdc` | 格式、命名、选择器、属性顺序、简写、组织、响应式、性能 |
| `HTML规范.mdc` | 结构、格式、注释、语义化、属性、可访问性 |

> Sources: `.joycode/rules/团队规范.mdc`, `.joycode/rules/Vue规范.mdc`, `.joycode/rules/JS规范.mdc`, `.joycode/rules/CSS规范.mdc`, `.joycode/rules/HTML规范.mdc`

## 2 ESLint

ESLint v9 Flat config，规则偏宽松：

```typescript
// eslint.config.ts
export default [
  eslint:recommended,
  tseslint recommended,
  plugin:vue/vue-essential  // 仅 essential，非 vue3-recommended
]
```

**已关闭的严格规则**：`no-explicit-any`、`no-unsafe-function-type`、`ban-ts-comment`、`no-empty-object-type`、`no-undef`、`no-case-declarations`。

> Sources: [`eslint.config.ts`](eslint.config.ts)

## 3 Prettier

```json
{
  "semi": true,
  "singleQuote": true,
  "tabWidth": 2,
  "trailingComma": "es5",
  "printWidth": 100,
  "endOfLine": "lf",
  "arrowParens": "avoid",
  "vueIndentScriptAndStyle": true
}
```

> Sources: [`.prettierrc`](.prettierrc)

## 4 Commit Convention

- 遵循 **Conventional Commits**（commitlint 强制校验）
- 中文提交格式：`【项目】端+页面+功能说明`
- 英文提交格式：`type(scope): subject`（`pa git-commit -l=en-us`）
- Pre-commit 钩子：`npm run format && npm run lint`

> Sources: [`commitlint.config.js`](commitlint.config.js), [`.husky/pre-commit`](.husky/pre-commit), [`.husky/commit-msg`](.husky/commit-msg)

## 5 TypeScript

- 严格模式启用，但 `noImplicitAny` 关闭
- `noUnusedLocals: true`、`noUnusedParameters: true`
- `erasableSyntaxOnly: true`（只允许可擦除的类型语法）
- 路径别名与 Vite 保持一致

> Sources: [`tsconfig.app.json`](tsconfig.app.json), [`tsconfig.node.json`](tsconfig.node.json)

## 6 Key Conventions

### 6.1 API 命名

- 查询类: `getXxxApi(params)` / `getXxxListApi(data)`
- 操作类: `doXxxApi(data)`（create/update/enable/disable/delete）
- 文件位置: `src/apis/{module}/index.ts`

> Sources: [`src/apis/risk/index.ts`](src/apis/risk/index.ts)

### 6.2 View 结构

每个页面模块包含：
- `index.vue` — 页面组件（`<script setup>` + Composition API）
- `page.ts` — 路由元数据（`{ title, appId, permission }`）
- `components/` — 模块专用子组件（可选）

> Sources: [`src/router/routes/modules/rules.ts:7-37`](src/router/routes/modules/rules.ts)

### 6.3 Error Handling

- 所有列表页使用 `try/catch/finally` + loading flag
- 写操作检查 `res.bizCode === 1`（或 CRM 风格 `m === 1 && d.bizCode === 1`）
- 失败时使用 `ElMessage.error()` 提示用户

## 7 Enforcement

```bash
npm run format         # Prettier 格式化
npm run lint           # ESLint 检查
npm run format:check   # Prettier 仅检查（CI 用）
```

自动执行：每次 `git commit` 触发 pre-commit 钩子，运行 format + lint。