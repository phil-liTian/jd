# MC Frontend Skills

MC前端技能集合 - 为现代前端开发提供专业指导和工具集成方案

## 项目概述

本项目是一个前端技能集合仓库，包含了多个专业的技能模块，为不同的前端开发场景提供完整的解决方案。每个技能模块都是独立的，可以单独使用，也可以组合使用来满足复杂的业务需求。

## 技能模块

### 1. 模块联邦技能 (mf-skill)
**路径**: [`mf-skill/`](mf-skill/)

专注于前端微服务架构中的模块联邦实现，提供：
- Webpack/Vite模块联邦配置指导
- 主机应用和远程应用的架构设计
- 共享依赖管理和版本控制策略
- 组件暴露和消费的最佳实践
- 性能优化和部署策略

**核心组件**:
- [`JDHttp`](mf-skill/reference/JDHttp.md) - HTTP请求工具
- [`JDTable`](mf-skill/reference/JDTable.md) - 表格组件
- [`JDForm`](mf-skill/reference/JDForm.md) - 表单组件
- [`JDProjectSelector`](mf-skill/reference/JDProjectSelector.md) - 项目选择组件

### 2. 布局系统技能 (layout-skill)
**路径**: [`layout-skill/`](layout-skill/)

提供快速接入统一布局系统的完整解决方案：
- Vue.js (CLI和Vite)项目集成
- .NET项目集成支持
- mp-layout组件的完整配置指南
- 路由集成和菜单管理
- 事件处理和状态管理

**核心特性**:
- 多技术栈支持
- 工程化配置方案
- 自动路由跳转处理
- Vuex状态管理集成
- 基于appId的权限控制

### 3. 技能创建指导 (skill-creator)
**路径**: [`skill-creator/`](skill-creator/)

为创建有效的技能提供专业指导：
- 技能设计原则和最佳实践
- 渐进式披露设计模式
- 技能结构和组织方式
- 可重用内容的规划方法
- 技能创建和打包流程

## 快速开始

### 环境要求
- Node.js 16.x 或更高版本
- Git

### 克隆项目
```bash
git clone git@coding.jd.com:MC.FE/mc-front-skill.git
cd mc-front-skill
```

### 使用技能模块

根据您的需求选择相应的技能模块：

1. **模块联邦开发**: 参考 [`mf-skill/SKILL.md`](mf-skill/SKILL.md)
2. **布局系统集成**: 参考 [`layout-skill/SKILL.md`](layout-skill/SKILL.md)
3. **创建新技能**: 参考 [`skill-creator/SKILL.md`](skill-creator/SKILL.md)

## 项目结构

```
mc-front-skill/
├── mf-skill/                    # 模块联邦技能
│   ├── SKILL.md                # 技能说明文档
│   ├── .joycode/               # JoyCode配置
│   └── reference/              # 参考文档
│       ├── JDHttp.md          # HTTP工具文档
│       ├── JDTable.md         # 表格组件文档
│       ├── JDForm.md          # 表单组件文档
│       └── JDProjectSelector.md # 项目选择组件文档
├── layout-skill/               # 布局系统技能
│   ├── SKILL.md               # 技能说明文档
│   └── .joycode/              # JoyCode配置
├── skill-creator/              # 技能创建指导
│   ├── SKILL.md               # 技能说明文档
│   └── .joycode/              # JoyCode配置
├── .joycode/                   # 项目级JoyCode配置
└── README.md                  # 项目说明文档
```

## 技术栈

- **前端框架**: Vue.js 3.x
- **构建工具**: Vite, Webpack
- **UI组件库**: Element Plus
- **状态管理**: Vuex
- **路由**: Vue Router
- **开发语言**: TypeScript/JavaScript

## 最佳实践

### 1. 模块化开发
- 每个技能模块保持独立性和完整性
- 遵循单一职责原则
- 提供清晰的接口和文档

### 2. 渐进式采用
- 支持渐进式集成，不强制全量采用
- 提供多种配置选项和自定义能力
- 保持向后兼容性

### 3. 性能优化
- 实施代码分割和懒加载
- 优化共享依赖管理
- 提供性能监控和调试工具

### 4. 开发体验
- 提供完整的开发环境配置
- 支持热模块替换和实时调试
- 提供详细的错误提示和调试信息

## 贡献指南

1.  Fork 项目到您的个人仓库
2.  创建功能分支 (`git checkout -b feature/amazing-feature`)
3.  提交您的更改 (`git commit -m 'Add some amazing feature'`)
4.  推送到分支 (`git push origin feature/amazing-feature`)
5.  打开一个 Pull Request

## 版本管理

项目遵循语义化版本控制规范（Semantic Versioning）：
- 主版本号：不兼容的API修改
- 次版本号：向下兼容的功能性新增
- 修订号：向下兼容的问题修正

## 许可证

详见各技能模块中的 LICENSE 文件

## 支持与反馈

如有问题或建议，请通过以下方式联系：
- 提交 Issue
- 发送邮件到项目维护者
- 参与项目讨论

## 更新日志

查看项目的 [Git提交历史](https://coding.jd.com/MC.FE/mc-front-skill/commits) 了解最新的更新内容。

---

**最后更新**: 2026年1月28日
**维护团队**: MC前端团队