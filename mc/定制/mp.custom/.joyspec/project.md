# 项目概览

## 项目名称
mp.custom - 运营平台定制化管理系统

## 项目目标
为各商业地产项目（商场、购物中心等）提供定制化的运营管理平台，支持多项目、多租户的业务需求，实现商户管理、会员管理、积分管理、营销活动、数据报表等核心功能。

## 项目描述
这是一个基于 Vue 2 的单页应用（SPA），作为商业地产运营平台的前端管理系统。系统采用模块化设计，支持不同项目（如武岳、金地、IFC、太古里等）的定制化功能，通过路由模块和权限控制实现多项目统一管理。

## 技术栈

### 前端框架
- **Vue.js** 2.6.11 - 核心框架
- **Vue Router** 3.1.6 - 路由管理
- **Vuex** 3.1.3 - 状态管理
- **Vue CLI** 4.5.13 - 构建工具

### UI 框架
- **Element UI** 2.15.12 - 主要 UI 组件库
- **Normalize.css** 8.0.1 - CSS 重置
- **mp.layout** 1.0.47-custom - 自定义布局组件
- **mp.sys** 1.0.3 - 系统组件

### 核心依赖
- **Axios** 0.19.2 - HTTP 客户端
- **Lodash** 4.17.15 - 工具函数库
- **Moment.js** 2.29.1 - 时间处理
- **ECharts** 5.4.2 - 数据可视化
- **js-cookie** 2.2.1 - Cookie 管理

### 功能组件
- **Quill** 1.3.7 / **vue-quill-editor** 3.0.6 - 富文本编辑器
- **Vue Cropper** 0.5.6 / **mc_cropper_v2/v3** - 图片裁剪
- **vuedraggable** 2.24.3 - 拖拽功能
- **vuescroll** 4.15.1 - 自定义滚动条
- **XLSX** 0.18.5 - Excel 处理
- **vue-code-diff** 1.2.0 - 代码对比
- **vue-baidu-map** 0.21.22 - 百度地图
- **vue-canvas-poster** 1.2.1 - 海报生成

### 开发工具
- **Node.js** 14.16.0 - 运行环境
- **ESLint** 6.7.2 - 代码检查
- **Prettier** 1.19.1 - 代码格式化
- **Babel** - JavaScript 编译
- **Sass** 1.26.3 - CSS 预处理器
- **Less** 3.5.0 - CSS 预处理器

## 项目规范

### 代码风格
- **格式化工具**: Prettier
  - 最大行长: 80 字符
  - 引号: 单引号
  - 分号: 无分号
  - 缩进: 2 空格
  - 尾随逗号: 不使用
  
- **代码检查**: ESLint
  - 扩展: plugin:vue/essential, eslint:recommended, @vue/prettier
  - 解析器: babel-eslint
  - 环境: browser, node, es6
  
- **开发环境规则**:
  - 允许 console 和 debugger
  - 生产环境警告 console 和 debugger

### 架构模式
- **设计模式**: MVVM（Model-View-ViewModel）
- **路由模式**: History 模式
- **状态管理**: Vuex 集中式状态管理
- **组件通信**: Props / Events / Vuex / Provide-Inject
- **模块化**: 按项目/业务模块划分路由和视图

### 目录结构
```
src/
├── api/           # API 接口层
├── assets/        # 静态资源
├── components/    # 公共组件
├── directive/     # 自定义指令
├── icons/         # SVG 图标
├── layout/        # 布局组件
├── mixins/        # 混入
├── router/        # 路由配置
│   └── modules/   # 各项目路由模块
├── store/         # Vuex 状态管理
├── styles/        # 全局样式
├── utils/         # 工具函数
└── views/         # 页面组件
    ├── auth/      # 认证相关
    ├── home/      # 首页
    └── custom/    # 各项目定制页面
        ├── wuyue/      # 武岳项目
        ├── jindi/      # 金地项目
        ├── ifc/        # IFC 项目
        ├── taikoo/     # 太古项目
        ├── henglong/   # 恒隆项目
        └── ...         # 其他项目
```

### 路由策略
- **多项目路由**: 每个项目独立的路由模块
- **权限控制**: 基于 meta 字段的权限管理
- **路由守卫**: permission.js 统一权限控制
- **懒加载**: 使用动态 import 优化加载性能

### 构建配置
- **开发环境**:
  - HTTPS: 是
  - Host: c.mp-t.mallcoo.cn
  - Port: 8084
  - 代理: 多个后端服务代理配置
  
- **生产环境**:
  - 部署路径: /a/custom/
  - 源码映射: 关闭
  - 代码分割: vendor、elementUI、commons 分离
  
- **代码优化**:
  - SVG Sprite 图标优化
  - Vue 模板空白符保留
  - 运行时代码内联
  - Tree Shaking

### 测试策略
- **规则**: 除非主动说明，否则不主动生成测试用例
- **说明**: 开发过程中不主动创建测试用例，除非用户明确要求
- **适用范围**: 所有项目

### Git 工作流
- **仓库**: ssh://git@git.mallcoo.cn:33890/H5/mp.custom.git
- **版本**: 1.0.1
- **分支策略**: 遵循 Git Flow 或团队约定
- **提交规范**: 建议使用约定式提交（Conventional Commits）

## 领域上下文

### 业务领域
商业地产运营管理，主要服务对象包括：
- 商业地产运营商（商场、购物中心）
- 商户/租户
- 会员/消费者
- 运营人员

### 核心业务模块
1. **商户管理**: 商户信息、合同管理、费用管理
2. **会员管理**: 会员注册、积分、等级、权益
3. **营销活动**: 优惠券、活动策划、抽奖、NFT
4. **数据报表**: 运营数据、BI 分析、数据可视化
5. **权限管理**: 角色权限、菜单权限、数据权限
6. **系统配置**: 项目配置、参数设置、日志管理

### 项目定制化
系统支持多个商业地产项目的定制化需求，包括：
- **武岳 (wuyue)**: 商场运营管理
- **金地 (jindi)**: 商业地产综合管理
- **IFC (ifc)**: 高端商场管理
- **太古 (taikoo)**: 复合型商业体管理
- **恒隆 (henglong)**: 高端购物中心
- **华贸 (huamao)**: 商业综合体管理
- **大悦城 (dlsdgc)**: 商业地产运营
- **太古里 (sltTaikoo)**: 开放式商业街区
- **宝安华强 (baoanhuaqiang)**: 区域商业管理
- **航天科技 (hangtiankej)**: 科技园区商业管理
- 等 30+ 定制化项目

## 重要约束

### 技术约束
- **Vue 版本**: 必须使用 Vue 2.x，不能升级到 Vue 3
- **浏览器兼容**: 支持现代浏览器（Chrome、Firefox、Safari、Edge）
- **HTTPS**: 开发和生产环境均使用 HTTPS
- **构建工具**: 使用 Vue CLI 4.x，暂不升级到 Vite
- **Node 版本**: 严格使用 14.16.0（通过 Volta 管理）

### 业务约束
- **多租户隔离**: 不同项目的数据和权限必须严格隔离
- **权限控制**: 所有操作必须经过权限验证
- **数据安全**: 敏感数据必须加密传输和存储
- **性能要求**: 首屏加载时间 < 3s，页面响应时间 < 1s

### 开发约束
- **代码规范**: 必须通过 ESLint 检查和 Prettier 格式化
- **提交规范**: 遵循全局开发规约，不主动生成测试用例
- **分支管理**: 不能强制推送，不能跳过 hooks（除非明确要求）
- **文档规范**: 代码注释使用中文，关键逻辑必须注释

## 外部依赖

### 核心服务
- **后端 API**: 
  - Hetang: https://mp-t.mallcoo.cn/api/hetang
  - Custom v3: /api/customv3
  - Taikooli: /api/taikooli
  - Custom: /api/custom
  - Sys: /api (系统跳转组件)

### 第三方服务
- **百度地图**: 地图展示和定位服务
- **YApi**: API 文档管理（通过 MCP 集成）
- **埋点系统**: 用户行为追踪和数据分析

### 内部依赖
- **mp.layout**: MallCoo 标准布局组件库
- **mp.sys**: MallCoo 系统组件库

## 环境配置

### 开发环境
- **命令**: npm run dev
- **URL**: https://c.mp-t.mallcoo.cn:8084/a/custom/
- **代理**: 本地开发代理到测试环境

### 生产环境
- **命令**: npm run build:product
- **模式**: production
- **部署路径**: /a/custom/

### 其他环境
- **测试环境**: npm run build:test (staging)
- **模拟环境**: npm run build:simulation (simulation)

## 特殊配置

### MCP 集成
项目集成了多个 MCP 服务器：
- **shell-mcp**: 埋点管理（添加埋点、查询埋点列表、项目查询）
- **yapi-mcp**: YApi 接口文档查询（搜索项目、获取接口详情）
- **Deco MCP**: Relay 设计稿代码生成

### 全局技能
- **author-skill**: 确保文件创建时包含作者信息
- **joyspec**: 基于 JoySpec 的规约驱动开发
- **verification-before-completion**: 完成前必须验证

## 关键文件说明

- **permission.js**: 路由权限控制守卫
- **track.js**: 埋点追踪配置
- **settings.js**: 系统设置配置
- **vue.config.js**: Vue CLI 构建配置
- **.eslintrc.js**: ESLint 代码检查配置
- **.prettierrc.js**: Prettier 格式化配置

## 开发注意事项

1. **路由模块**: 新增项目路由需在 router/modules/ 下创建独立模块
2. **API 层**: API 接口统一放在 api/ 目录，按业务模块分类
3. **样式隔离**: 项目定制化样式建议使用 scoped 或独立样式文件
4. **图标管理**: 使用 SVG Sprite，图标文件放在 icons/ 目录
5. **组件复用**: 公共组件放在 components/ 目录，项目特定组件放在 views/custom/对应项目目录下
6. **状态管理**: 全局状态使用 Vuex，局部状态使用组件 data 或 provide-inject
7. **环境变量**: 使用 .env 文件管理不同环境的配置

## 团队协作

- **代码审查**: 使用 requesting-code-review 和 receiving-code-review 技能
- **问题调试**: 使用 systematic-debugging 技能进行系统性调试
- **任务分解**: 复杂任务使用 writing-plans 或 executing-plans 技能
- **功能规划**: 使用 brainstorming 技能进行需求分析和设计思考