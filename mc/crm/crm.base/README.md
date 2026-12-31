# CRM 系统远程模块 (crm.base)

## 项目概述

CRM 系统远程模块是一个基于 Vue 3 + TypeScript + Element Plus 构建的前端微服务模块，主要用于 CRM 系统的公共逻辑处理。该项目采用 Module Federation 技术实现远程模块共享，提供可复用的组件、工具函数和业务逻辑。

## 技术栈

- **框架**: Vue 3 (Composition API)
- **语言**: TypeScript
- **UI 组件库**: Element Plus
- **构建工具**: Vite
- **模块共享**: Module Federation (@phil/vite-plugin-federation)
- **样式**: SCSS/Sass
- **HTTP 请求**: Axios
- **路由**: Vue Router 4
- **代码规范**: ESLint + Prettier

## 项目结构

```
crm.base/
├── src/
│   ├── api/                    # API 接口定义
│   │   ├── crm/               # CRM 相关接口
│   │   └── mp/                # 小程序相关接口
│   ├── assets/                # 静态资源
│   ├── components/            # 公共组件
│   │   └── jd-business/      # 业务组件
│   │       └── jd-project-selector/  # 项目选择器组件
│   ├── views/                 # 页面视图
│   ├── router/                # 路由配置
│   └── utils/                 # 工具函数
├── mock/                      # 模拟数据
├── public/                    # 公共资源
└── .joycode/                  # 开发规范配置
```

## 核心组件

### jd-project-selector 项目选择器组件

一个功能强大的项目选择器组件，支持多种选择模式和数据源。

#### 功能特性

- **多模式选择**: 支持单选、多选模式
- **多种数据源**: 支持项目、项目组、组织架构选择
- **实时搜索**: 支持项目名称实时搜索过滤
- **可视化交互**: 左右分栏设计，已选项目实时展示
- **类型切换**: 支持项目/项目组/组织架构类型切换
- **图标区分**: 不同类型项目使用不同图标标识

#### 使用示例

```vue
<template>
  <jd-project-selector
    v-model="selectedProjectId"
    v-model:modelValueList="selectedProjectIds"
    :visible="dialogVisible"
    selector-type="projectGroup"
    :select-mode="selectMode"
    @confirm="handleProjectConfirm"
    @cancel="handleProjectCancel"
  />
</template>

<script setup lang="ts">
import { ref } from 'vue'
import JdProjectSelector from '@/components/jd-business/jd-project-selector/jd-project-selector.vue'

const selectedProjectId = ref<number>(0)
const selectedProjectIds = ref<number[]>([])
const dialogVisible = ref<boolean>(false)
const selectMode = ref<'single' | 'multiple'>('single')

const handleProjectConfirm = (selected: any) => {
  console.log('选择的项目:', selected)
  dialogVisible.value = false
}

const handleProjectCancel = () => {
  dialogVisible.value = false
}
</script>
```

#### Props 属性

| 属性名 | 类型 | 默认值 | 说明 |
|--------|------|--------|------|
| visible | Boolean | false | 控制弹窗显示状态 |
| modelValue | Number | 0 | 单选模式选中的项目ID |
| modelValueList | Array | [] | 多选模式选中的项目ID列表 |
| selectorType | String | 'projectGroup' | 选择器类型：'project'、'projectGroup'、'organization' |
| selectMode | String | 'single' | 选择模式：'single'、'multiple' |
| showTypeSelector | Boolean | true | 是否显示类型选择器 |

#### Events 事件

| 事件名 | 参数 | 说明 |
|--------|------|------|
| confirm | selected | 确认选择事件，返回选中的项目数据 |
| cancel | - | 取消选择事件 |
| update:modelValue | value | 更新单选值 |
| update:modelValueList | value | 更新多选值列表 |
| update:visible | value | 更新显示状态 |

## 开发指南

### 环境要求

- Node.js 18.16.0+
- pnpm 包管理器

### 安装依赖

```bash
pnpm install
```

### 开发模式

```bash
# 启动开发服务器
npm run dev

# 或者
pnpm dev
```

### 构建模式

```bash
# 构建生产环境
npm run build

# 构建并预览
npm start

# 构建测试环境
npm run build:test

# 构建预发布环境  
npm run build:product
```

### 远程模块使用

作为远程模块使用时，必须使用 `npm start` 命令，该命令会自动打包并生成对应的 exposes JS 文件，主应用可以直接当作组件使用。

主应用使用示例请参考：[crm.template 项目](http://git.mallcoo.cn/H5/crm.template.git)

## 代码规范

项目遵循严格的代码规范，配置文件位于 `.joycode/rules/` 目录：

- **团队规范**: 命名规范、文件结构、提交规范
- **HTML规范**: 语义化标签、代码格式、可访问性
- **CSS规范**: 选择器规范、属性顺序、响应式设计
- **JavaScript规范**: ES6+特性、函数规范、错误处理

### 命名规范

- **变量**: 驼峰命名法 `userName`
- **常量**: 全大写下划线 `MAX_COUNT`
- **函数**: 动词短语 `getUserInfo()`
- **组件**: 大驼峰命名法 `UserProfile`
- **文件**: 小写中划线 `user-profile.vue`

### ESLint 配置

项目已配置 ESLint，确保代码风格一致性：

```bash
# 检查代码规范
pnpm lint

# 自动修复规范问题
pnpm lint --fix
```

## API 接口

### CRM 相关接口

- 组织架构管理
- 项目组管理
- 商户管理
- 权限管理

### 小程序相关接口

- 小程序配置
- 用户管理
- 数据统计

## 组件库

### Element Plus 组件

项目基于 Element Plus 组件库，常用组件包括：

- `el-dialog`: 弹窗组件
- `el-input`: 输入框组件
- `el-button`: 按钮组件
- `el-select`: 选择器组件
- `el-table`: 表格组件

### 自定义图标

使用 `@element-plus/icons-vue` 提供的图标库：

```vue
<template>
  <el-icon><Search /></el-icon>
  <el-icon><CircleClose /></el-icon>
  <el-icon><ArrowRight /></el-icon>
</template>

<script setup>
import { Search, CircleClose, ArrowRight } from '@element-plus/icons-vue'
</script>
```

## 性能优化

- **组件懒加载**: 使用 Vue 3 的异步组件特性
- **代码分割**: Vite 自动进行代码分割
- **Tree Shaking**: 移除未使用的代码
- **图片优化**: 使用合适尺寸和格式
- **CSS 优化**: 避免深层嵌套选择器

## 错误处理

- **全局错误处理**: Vue 配置全局错误处理器
- **API 错误处理**: 统一的 API 错误处理机制
- **类型安全**: TypeScript 严格类型检查
- **边界情况**: 完善的输入验证和边界处理

## 浏览器兼容性

- Chrome 80+
- Firefox 75+
- Safari 13+
- Edge 80+

## 贡献指南

1. 遵循项目代码规范
2. 编写清晰的提交信息
3. 添加必要的注释和文档
4. 确保通过 ESLint 检查
5. 进行充分的测试

## 许可证

MIT License

## 联系方式

- 项目地址: [http://git.mallcoo.cn/H5/crm.base.git](http://git.mallcoo.cn/H5/crm.base.git)
- 相关项目: [crm.template](http://git.mallcoo.cn/H5/crm.template.git)

---
  
最后更新: 2026-01-27



TODO:
checkPermission
router -> 权限配置
