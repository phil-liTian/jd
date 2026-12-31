# Razor 到 Nunjucks 转换提示词说明

## 概述

本目录包含将 .NET Razor (.cshtml) 模板转换为 Nunjucks (.njk) 模板的完整规则和指南。

## 文件说明

### 1. base.md（主转换规则）
**作用**：核心转换规则文档，包含所有主要的转换规则和流程。

**适用场景**：
- 首次使用转换工具
- 需要了解整体转换流程
- 需要检查转换结果

**主要内容**：
- 目录与文件映射规则
- 删除类规则
- 布局与区块注入规则（重点）
- @{} 代码块变量转换
- 动态njk script渲染模式（重点）
- 权限检查转换
- API 调用规则（重点）
- Enum 枚举使用规则（重点）
- 脚本与样式处理
- 转换检查清单
- 常见错误与解决方案

---

### 2. syntax-examples.md（语法转换对照表）
**作用**：详细的 Razor 语法到 Nunjucks 语法的转换对照表。

**适用场景**：
- 查找特定语法的转换方法
- 理解各种语法转换的细节
- 快速定位转换问题

**主要内容**（12 个章节）：
1. 变量与表达式转换
2. 控制结构转换
3. 布局与区块转换
4. URL 与路径转换
5. 属性条件转换
6. 三元运算符转换
7. 逻辑运算符转换
8. 代码块转换
9. 特殊场景转换
10. 权限检查转换
11. API 调用转换
12. 常见错误示例
13. 快速查找索引

**使用方法**：
- 遇到不确定的语法转换时，查阅对应章节
- 使用快速查找索引快速定位问题类型

---

### 3. layout.md（布局模板规则）
**作用**：专门针对 Views/Shared/_Layout.cshtml 的转换规则。

**适用场景**：
- 转换布局模板
- 配置全局脚本和样式
- 配置权限系统

**主要内容**：
- 布局文件映射规则
- 布局继承和区块使用
- WebConfig 变量处理
- 全局脚本引入（nunjucks.min.js、mc_Pager.js、permission.js）
- 权限系统初始化

---

### 4. permission.js（权限检查函数）
**作用**：提供权限检查的 JavaScript 函数。

**适用场景**：
- 需要实现权限控制
- 需要检查用户是否有特定权限
- 需要根据权限显示/隐藏 DOM 元素

**主要内容**：
- `checkPermission(requiredPermissions, element)` - 检查权限并控制 DOM 显示
- `fetchUserPermissions()` - 从 API 获取用户权限数据
- `initPermissionSystem()` - 初始化权限系统

---

## 本次优化内容（v2.0）

### 1. 语法转换示例独立化
**问题**：原 base.md 中语法转换规则散乱，不便于查阅。

**解决方案**：
- 创建了独立的 `syntax-examples.md` 文件
- 包含 12 个章节的详细转换示例
- 添加了快速查找索引
- 每个转换示例都包含转换前后的完整代码

**优势**：
- 查阅更加便捷
- 示例更加清晰
- 覆盖更加全面

---

### 2. 布局 Block 注入规则明确化
**问题**：布局区块的顺序、位置、转换方式不够明确。

**解决方案**：
- 在 base.md 中新增"第 3 章：布局与区块注入规则"
- 明确了 5 个区块的严格顺序：
  1. `{% extends %}` - 第一行
  2. `{% block title %}` - 第二行
  3. `{% block css %}` - 第三部分
  4. `{% block content %}` - 第四部分
  5. `{% block scripts %}` - 最后部分
- 每个区块都有详细的转换示例和位置规则

**优势**：
- 结构更加清晰
- 避免顺序错误
- 减少遗漏

---

### 3. 动态njk script模式强化
**问题**：遇到动态变量时，应该使用动态njk script模式，但执行不到位。

**解决方案**：
- 在 base.md 中新增"第 5 章：动态njk script渲染模式（重点）"
- 明确了 4 个必须使用的场景：
  1. URL 需要运行时动态拼接参数
  2. onclick 事件中包含动态变量
  3. WebConfig.UserHostAddress + ViewBag 拼接
  4. 权限控制显示/隐藏
- 提供了标准的转换模式结构
- 给出了 3 个具体的转换示例
- 列出了 6 个注意事项

**标准转换模式**：
```njk
<!-- 1. 为需要动态渲染的区域添加容器 id -->
<div class="row" id="xxx-container">
    <!-- 2. 将需要动态渲染的内容用 script type="text/template" 包裹 -->
    <script type="text/template" id="xxx-template">
        {% raw %}
        <!-- 3. 保留原有的 njk 语法 -->
        <div class="col-md-12">
            <a href="{{ dynamicUrl }}" class="btn">新增</a>
        </div>
        {% endraw %}
    </script>
</div>

<!-- 4. 在 {% block scripts %} 中添加动态渲染脚本 -->
{% block scripts %}
    <script type="text/javascript">
        (function() {
            var container = document.getElementById('xxx-container');
            var template = document.getElementById('xxx-template').innerHTML;
            var data = {
                // 5. 提供运行时动态数据
                dynamicUrl: '/InviteActivity/Add?mallID=' + Menu.mallID + '&groupID=' + Menu.groupID()
            };
            container.innerHTML = nunjucks.renderString(template, data);
        })();
    </script>
{% endblock %}
```

**优势**：
- 执行更加准确
- Razor 语法与 njk 语法接近，人工 check 时比较清晰
- 动态数据在运行时获取，更加灵活

---

### 4. API 调用规则明确化
**问题**：原 Razor 视图中直接调用后端服务，需要转换为前端 API 调用。

**解决方案**：
- 在 base.md 中新增"第 7 章：API 调用规则（重点）"
- 明确了 API 调用位置：**src/api 目录下**
- 明确了使用标准的 fetch 或 axios 调用
- 提供了 API 调用示例
- 列出了 5 个 API 调用原则

**调用示例**：
```javascript
// src/api/MallApi.js
import { request } from '../utils/request';

export const getMallList = async (params) => {
    return request.get('/api/mall/list', { params });
};

export const getMallDetail = async (mallId) => {
    return request.get(`/api/mall/${mallId}`);
};

export const createMall = async (data) => {
    return request.post('/api/mall', data);
};
```

**使用示例**：
```njk
{% block scripts %}
    <script type="text/javascript">
        import { getMallList } from '/src/api/MallApi.js';
        
        async function loadMallData() {
            const result = await getMallList({ page: 1, size: 10 });
            console.log(result);
        }
    </script>
{% endblock %}
```

**调用原则**：
1. 所有 API 调用统一放在 src/api 目录下
2. 使用统一的 request 封装（支持拦截器、错误处理）
3. API 命名要有语义（getxxx、postxxx、putxxx、deletexxx）
4. 使用 async/await 处理异步请求
5. 统一错误处理和响应数据格式

**优势**：
- API 集中管理，便于维护
- 统一的错误处理和拦截机制
- 便于进行接口文档生成和测试
- 支持接口的版本控制和环境切换

---

### 5. Enum 枚举使用规则明确化
**问题**：原 Razor 视图中使用常量字符串，需要转换为前端枚举类型。

**解决方案**：
- 在 base.md 中新增"第 8 章：Enum 枚举使用规则（重点）"
- 明确了枚举定义位置：**src/enum 目录下**
- 明确了使用 TypeScript 类型定义
- 提供了枚举定义和使用示例
- 列出了 4 个枚举使用原则

**定义示例**：
```typescript
// src/enum/ReleaseState.ts
export enum ReleaseState {
    Unreleased = 0,
    Released = 1,
    Deprecated = 2
}

// src/enum/ReleaseType.ts
export enum ReleaseType {
    Standard = 1,
    Custom = 2
}
```

**使用示例**：
```njk
{% block scripts %}
    <script type="text/javascript">
        import { ReleaseState, ReleaseType } from '/src/enum/index.js';
        
        const currentState = ReleaseState.Released;
        const releaseType = ReleaseType.Custom;
        
        if (currentState === ReleaseState.Released) {
            console.log('已发布');
        }
    </script>
{% endblock %}
```

**使用原则**：
1. 所有枚举定义统一放在 src/enum 目录下
2. 使用 TypeScript 类型定义，支持类型检查
3. 每个枚举文件应该只包含一个枚举类型
4. 在 src/enum/index.js 中统一导出所有枚举

**优势**：
- 类型安全，减少拼写错误
- 代码可读性更好
- 便于维护和修改
- 支持 IDE 自动补全和重构

---

## 使用建议

### 转换前的准备

1. **阅读 base.md**
   - 了解整体转换流程
   - 理解核心原则
   - 查看目录映射规则

2. **查阅 syntax-examples.md**
   - 熟悉各种语法转换
   - 了解常见错误

3. **准备转换环境**
   - 确保 layout.njk 已正确配置
   - 确认 permission.js 已引入
   - 确认全局脚本已加载

### 转换过程中的指导

1. **遇到不确定的语法转换**
   - 查阅 `syntax-examples.md` 的对应章节
   - 参考转换示例

2. **遇到布局相关的问题**
   - 查看 base.md 的"第 3 章：布局与区块注入规则"
   - 严格遵守区块顺序

3. **遇到动态变量**
   - 查阅 base.md 的"第 5 章：动态njk script渲染模式"
   - 判断是否需要使用动态njk script模式
   - 参考标准转换模式

4. **遇到 Mock 数据**
   - 查阅 base.md 的"第 7 章：API 调用规则"
   - 在 src/api 目录下创建 API 文件
   - 使用标准的 fetch 或 axios 调用

4. **遇到枚举常量**
   - 查阅 base.md 的"第 8 章：Enum 枚举使用规则"
   - 在 src/enum 目录下定义枚举
   - 在模板中导入和使用枚举

5. **遇到权限检查**
   - 查看 base.md 的"第 6 章：权限检查转换"
   - 使用 permission.js 提供的函数

### 转换后的检查

使用 base.md 的"第 10 章：转换检查清单"，逐项检查：
- 删除类检查
- 语法转换检查
- 动态njk script模式检查
- 布局区块检查
- API 调用检查
- Enum 枚举使用检查
- 权限检查检查
- 结构检查

### 遇到问题

1. **查看常见错误**
   - base.md 的"第 11 章：常见错误与解决方案"

2. **查阅对应章节**
   - 语法问题：syntax-examples.md
   - 布局问题：base.md 第 3 章
   - 动态变量：base.md 第 5 章
   - API 调用：base.md 第 7 章
   - Enum 枚举：base.md 第 8 章
   - 权限检查：base.md 第 6 章

---

## 文档结构关系

```
prompts/
├── readme.md (本文件)
│
├── base.md (主规则文档)
│   ├── 第 1-2 章：基础规则
│   ├── 第 3 章：布局与区块注入规则 ← 重点
│   ├── 第 4 章：@{} 代码块变量转换
│   ├── 第 5 章：动态njk script渲染模式 ← 重点
│   ├── 第 6 章：权限检查转换
│   ├── 第 7 章：API 调用规则 ← 重点
│   ├── 第 8 章：Enum 枚举使用规则 ← 重点
│   ├── 第 9-10 章：其他规则
│   └── 第 11-12 章：检查清单和常见错误
│
├── syntax-examples.md (语法转换对照表)
│   ├── 第 1-8 章：各种语法转换
│   ├── 第 9 章：特殊场景转换
│   ├── 第 10 章：权限检查转换
│   ├── 第 11 章：API 调用转换
│   ├── 第 12 章：常见错误示例
│   └── 第 13 章：快速查找索引
│
├── layout.md (布局模板规则)
│
└── permission.js (权限检查函数)
```

---

## 快速导航

| 需求 | 查看文档 | 章节 |
|-----|---------|------|
| 了解整体转换流程 | base.md | 全文 |
| 查找特定语法转换 | syntax-examples.md | 对应章节 |
| 布局区块顺序和位置 | base.md | 第 3 章 |
| 动态njk script模式使用 | base.md | 第 5 章 |
| API 调用规则 | base.md | 第 7 章 |
| Enum 枚举使用 | base.md | 第 8 章 |
| 权限检查转换 | base.md | 第 6 章 |
| 检查转换结果 | base.md | 第 11 章 |
| 解决常见错误 | base.md | 第 12 章 |
| 快速查找问题 | syntax-examples.md | 第 13 章 |

---

## 版本历史

### v2.1 (当前版本)
- 语法转换示例独立化（创建 syntax-examples.md）
- 布局 Block 注入规则明确化
- 动态njk script模式强化
- API 调用规则明确化
- Enum 枚举使用规则明确化

### v2.0
- 语法转换示例独立化（创建 syntax-examples.md）
- 布局 Block 注入规则明确化
- 动态njk script模式强化
- Mock 数据生成规则明确化

### v1.0 (初始版本)
- 基础转换规则
- 布局模板转换
- 权限检查函数

---

## 反馈与改进

如果在使用过程中遇到问题或有改进建议，请：
1. 记录具体的转换场景
2. 详细的错误描述
3. 期望的转换结果

这将帮助不断完善转换规则和文档。