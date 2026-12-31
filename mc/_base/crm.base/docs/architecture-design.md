# 前端分层架构设计文档

## 概述

本文档描述了一个分层的前端架构方案,旨在通过统一的基础设施、规范约束和组件共享机制,提升多业务项目的开发效率与可维护性。该架构将前端工作划分为三个主要层次:**应用层**、**组件层**和**基础层**,并通过脚手架 CLI 工具串联,实现业务项目的标准化创建与持续治理。

---

## 架构全景图

```mermaid
graph TB
    subgraph AppLayer["应用层(后端开发)"]
        A1[业务项目A<br/>vue3+vite]
        A2[业务项目B<br/>vue3+vite]
        A3[业务项目C<br/>vue3+vite]
    end

    subgraph CLI["脚手架 CLI Tool<br/>create-pmc"]
        CLI1[一键创建]
        CLI2[规范约束]
    end

    subgraph CompLayer["组件层(前端维护)"]
        subgraph Share["组件共享方案(多策略混合)"]
            C1[基础组件<br/>npm包]
            C2[业务组件<br/>MF/iframe]
            C3[页面模板<br/>模板仓库]
        end
    end

    subgraph BaseLayer["基础层(DevOps/规范)"]
        B1[代码规范]
        B2[提交规范]
        B3[CI/CD]
        B4[文档站点]
        B5[AI提示词工程]
    end

    A1 --> CLI
    A2 --> CLI
    A3 --> CLI
    CLI --> AppLayer
    AppLayer --> Share
    CompLayer --> BaseLayer
    CLI -.约束.-> BaseLayer
```

---

## 一、应用层(后端开发)

应用层是业务的实际承载者,由后端开发人员主导维护。每个业务项目都是一个独立可运行的 Vue 3 + Vite 应用。

### 职责

- 业务逻辑实现与页面开发
- 接口对接与数据处理
- 项目级状态管理与路由配置
- 业务功能测试与发布

### 特点

| 维度 | 说明 |
|------|------|
| 技术栈 | Vue 3 + Vite + TypeScript |
| 项目形态 | 独立仓库、独立部署 |
| 维护方 | 后端开发人员 |
| 复用策略 | 通过组件层按需引入 |

### 典型项目

- **业务项目 A**:用户管理、权限系统
- **业务项目 B**:订单中心、交易流程
- **业务项目 C**:数据分析、报表展示

---

## 二、组件层(前端维护)

组件层由前端团队统一维护,提供多策略混合的复用方案,覆盖从原子组件到页面模板的全粒度复用需求。

### 2.1 组件共享方案

```mermaid
graph LR
    subgraph Share["组件共享方案"]
        D1[基础组件<br/>npm包]
        D2[业务组件<br/>MF/iframe]
        D3[页面模板<br/>模板仓库]
    end

    D1 -->|发布到npm| P1[业务项目按需安装]
    D2 -->|运行时加载| P2[Module Federation集成]
    D3 -->|克隆模板| P3[快速初始化新项目]
```

### 2.2 三种共享策略对比

| 策略 | 形式 | 适用场景 | 优势 |
|------|------|----------|------|
| **基础组件** | npm 包 | Button、Form、Table 等通用 UI | 版本化管理、Tree-shaking、按需引入 |
| **业务组件** | MF / iframe | 跨项目的复杂业务模块 | 运行时共享、独立部署、技术栈解耦 |
| **页面模板** | 模板仓库 | 标准化列表页、详情页、表单页 | 一键复制、降低重复开发 |

### 2.3 选型建议

- **基础 UI 组件** → 优先 npm 包方案,享受包管理与类型提示
- **跨项目业务模块** → MF 优先,iframe 作为降级方案
- **完整页面骨架** → 模板仓库,通过脚手架一键生成

---

## 三、基础层(DevOps / 规范)

基础层为整个架构提供基座支撑,涵盖开发规范、流程自动化与知识沉淀。

### 3.1 五大支柱

```mermaid
graph TB
    Base[基础层]
    Base --> S1[代码规范]
    Base --> S2[提交规范]
    Base --> S3[CI/CD]
    Base --> S4[文档站点]
    Base --> S5[AI提示词工程]
```

| 模块 | 内容 | 工具示例 |
|------|------|----------|
| **代码规范** | ESLint、Prettier、EditorConfig、TypeScript 严格模式 | eslint、prettier、husky |
| **提交规范** | Conventional Commits、commitlint、commitizen | commitlint、cz-cli |
| **CI/CD** | 自动化构建、测试、部署流水线 | GitHub Actions、Jenkins |
| **文档站点** | 组件库文档、架构手册、最佳实践 | VitePress、Docusaurus |
| **AI 提示词工程** | 沉淀开发场景的 Prompt 模板 | 内部 Prompt 库、Cursor Rules |

### 3.2 与脚手架的联动

基础层的规范会通过 **create-pmc** CLI 工具内置到每个新创建的项目中,实现"开箱即合规"。

---

## 四、核心工具:create-pmc CLI

脚手架是整个方案的关键枢纽,承担**一键创建**与**规范约束**双重职责。

### 4.1 一键创建

```bash
# 创建标准业务项目
npx create-pmc my-project

# 选择技术栈与模板
? 选择技术栈: Vue 3 + Vite
? 选择页面模板: 列表页模板
? 启用 TypeScript: Yes
? 集成组件库: jd-business
```

### 4.2 规范约束

CLI 在创建项目时自动注入:

- ✅ ESLint + Prettier 配置
- ✅ Husky + lint-staged Git 钩子
- ✅ commitlint 提交校验
- ✅ CI/CD 流水线模板
- ✅ 基础组件包默认安装
- ✅ Cursor Rules / AI 提示词预设

---

## 五、协作流程

```mermaid
sequenceDiagram
    participant Dev as 后端开发
    participant CLI as create-pmc
    participant Comp as 组件层
    participant Base as 基础层

    Dev->>CLI: 运行一键创建命令
    CLI->>Base: 拉取最新规范配置
    CLI->>Comp: 注入默认组件依赖
    CLI-->>Dev: 生成标准化项目
    Dev->>Comp: 按需引入业务组件
    Dev->>Base: 遵循代码/提交规范
    Comp->>Base: 通过规范保障组件质量
```

---

## 六、架构优势

### 6.1 对后端开发

- **零配置上手**:CLI 工具生成的项目已包含所有规范与依赖
- **按需引入**:组件库按需加载,避免冗余
- **模板复用**:标准化页面模板减少重复开发

### 6.2 对前端团队

- **集中维护**:组件集中在组件层统一演进
- **多策略共存**:根据场景选择最合适的共享方式
- **规范落地**:通过 CLI 强制约束,避免规范走形

### 6.3 对项目整体

- **一致性**:多业务项目保持一致的代码风格与架构形态
- **可演进**:基础层规范可持续迭代,自动同步到所有项目
- **AI 友好**:统一的 Prompt 工程让 AI 辅助开发更高效

---

## 七、演进路线

| 阶段 | 目标 | 关键产出 |
|------|------|----------|
| **P0 基础建设** | 搭建三层架构骨架 | create-pmc CLI、基础组件库 |
| **P1 规范落地** | 全量项目接入规范 | ESLint/Prettier、CI/CD 流水线 |
| **P2 共享深化** | 推进业务组件 MF 化 | MF 业务模块、页面模板仓库 |
| **P3 智能化** | AI 辅助开发全面铺开 | Prompt 库、Cursor Rules、自动化生成 |

---

## 八、总结

本架构通过 **应用层 / 组件层 / 基础层** 的清晰分层,加上 **create-pmc CLI** 的强约束与一键创建能力,实现了:

1. **降低门槛**——后端开发可独立完成业务项目搭建
2. **提升效率**——组件多策略共享,避免重复造轮子
3. **保障质量**——基础层规范贯穿整个开发生命周期
4. **拥抱 AI**——为 AI 辅助开发预留规范化的 Prompt 工程基座

> 推荐阅读:`MF使用指南.md`、`README.md`、`docs/enums.md`