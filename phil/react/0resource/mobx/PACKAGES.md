# MobX Packages 概览

本文档介绍 `/packages` 目录下各个文件夹的作用和用途。

---

## 1. `mobx` - 核心状态管理库

**描述**: Simple, scalable state management.

这是 MobX 的核心库，提供了响应式状态管理的基础功能：

- `observable` - 创建可观察状态
- `computed` - 计算属性
- `action` - 修改状态的方法
- `autorun` / `reaction` - 响应式执行副作用
- `when` - 条件响应式
- `flow` - 异步操作处理
- `intercept` / `observe` - 拦截和观察变化

---

## 2. `mobx-react` - React 组件绑定

**描述**: React bindings for MobX. Create fully reactive components.

提供 React 与 MobX 的集成能力：

- `observer` HOC - 使 React 组件成为可观察的
- `Provider` / `inject` - 依赖注入模式
- 支持 Class Component 和 Function Component
- 支持 React Native
- 可选的 `react-dom` 和 `react-native` 支持

> **注意**: `mobx-react` 依赖 `mobx-react-lite`，并在其基础上增加了更多功能（如 inject）。

---

## 3. `mobx-react-lite` - 轻量级 React Hooks 绑定

**描述**: Lightweight React bindings for MobX based on React 16.8+ and Hooks.

基于 React Hooks 的轻量级绑定，适合 modern React 开发：

- `observer` - Hook 形式的 observer
- `useLocalObservable` - 创建本地 observable 状态
- `useObserver` - 在非组件位置使用响应式
- `useAsObservableSource` / `useStaticRendering` - SSR 支持

> 推荐在新项目中使用此包，它依赖 `use-sync-external-store` 确保与 React 18 的良好兼容性。

---

## 4. `eslint-plugin-mobx` - ESLint 规则集

**描述**: ESLint rules for MobX.

提供 MobX 代码质量检查规则：

- `missing-make-observable` - 检查未标记为 makeObservable 的类方法
- `missing-observer` - 检查未使用 observer 包装的组件
- `no-anonymous-observer` - 禁止匿名 observer
- `unconditional-make-observable` - 检查不必要的 makeObservable
- `exhaustive-make-observable` - 检查装饰器完整性

---

## 5. `mobx-undecorate` - 迁移工具

**描述**: Migrate MobX 4/5 to MobX 6.

命令行工具，帮助从 MobX 4/5 迁移到 MobX 6：

- 使用 jscodeshift 进行代码转换
- 自动将装饰器语法转换为 `makeObservable`
- 处理 `@observable`、`@action`、`@computed` 等装饰器
- 支持批量转换整个项目

---

## 包依赖关系

```
mobx (核心库)
├── mobx-react-lite (轻量级 React 绑定)
│   └── mobx-react (完整 React 绑定)
│       └── mobx-react-lite (依赖)
└── eslint-plugin-mobx (独立工具)
mobx-undecorate (独立工具，无依赖)
```

---

## 使用建议

| 场景 | 推荐包 |
|------|--------|
| 纯状态管理（非 React） | `mobx` |
| 新 React 项目 | `mobx-react-lite` |
| 需要 inject/Provider | `mobx-react` |
| 代码质量检查 | `eslint-plugin-mobx` |
| 从 MobX 4/5 升级 | `mobx-undecorate` |