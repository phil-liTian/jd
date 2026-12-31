# React Wiki

本目录集中维护项目中的 React 原理、源码学习和面试资料。

## 学习路线与能力模型

- [React 理论精通：30 天学习计划](./react-one-month-mastery-plan.md)：面向有经验前端的每日源码主题、验证实验、产出物与验收标准。
- [精通 React 需要具备哪些能力](./mastering-react-capability-map.md)：从基础、编程模型、状态、原理、性能、工程和架构等维度建立完整能力模型与自查清单。

## 核心原理

- [React 核心概念运行手册](./REACT_ARCHITECTURE.md)：从 Element、Fiber、Hooks、Lane 一直讲到 Hydration 和流式 SSR，包含代码示例与可交互流程图。
- [FiberNode 与 FiberRootNode 字段全解](./fiber-and-fiber-root-fields.md)：逐字段解释节点数据结构、Root 全局状态以及二者的职责和引用关系。
- [前端架构师必备 React 原理体系](./react-guide.md)：从声明层、协调层、调度层等角度建立完整知识体系。
- [React 核心功能全览](./react19-features.md)：集中梳理 React 核心能力及 React 18/19 特性。
- [workLoop.ts 工作循环机制详解](./workLoop.md)：聚焦简化实现中的 Fiber 工作循环。

## 源码学习

- [React 源码由浅入深学习路线](./react-source-learning-guide.md)：源码阅读顺序与阶段目标。
- [React 源码深度面试题](./react-source-interview.md)：结合源码实现理解常见深度问题。

## 面试资料

- [React 框架原理岗位：高频面试题与参考答案](./react-internals-high-frequency-interview.md)：聚焦 Fiber、Hooks、Lane、调度、Commit、Suspense 与 Hydration 等核心主线。
- [React 19.2 核心原理与面试高频考点](./react19-core-interview.md)
- [React 面试题总结（分初中高级）](./react-interview-questions.md)

## 交互式架构图

在项目根目录执行：

```bash
npm run architecture
```

然后访问 `http://127.0.0.1:4173/REACT_ARCHITECTURE_VIEWER.html`。阅读器支持点击大图、全屏、缩放和拖拽。
