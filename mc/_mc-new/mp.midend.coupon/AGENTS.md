<!-- teamstudio:start -->
<!-- 此区块由 ctx sync 自动维护，请勿手动修改；内容由 TeamStudio 上下文包注入 -->
<!-- teamstudio:environment id="env_6fc7549db88cb66df7d28855" name="local" type="development" -->

## 核心约束

<!-- 以下规则由已安装的上下文包注入，Agent 在生成或修改任何代码前必须先校验输出是否符合，评审/分析任务必须引用相应规则 -->

### 前端模板规范仓库，包括mf中提供组件的skill, 前端代码规范以及整体布局的软约束（上下文包：`company/mc-front-template`）

# AI生成代码规范 (305)

## 规则来源

本规范的主源在 `@../docs/architecture/ai-code-conventions.md`，此处仅为 joycode 规则入口。
若 `@` 引用未生效，请直接读取项目根 `docs/architecture/ai-code-conventions.md` 文件内容。

## 适用范围

- AI 生成 `views/<domain>/*.vue` 中的列表页、表单页、详情页
- AI 生成 `components/business/*` 中的表格/表单封装

## 核心约束速查

### 表格

- 分页器右对齐（`justify-content: flex-end`），layout 含 `total, sizes, jumper`
- 操作列 `fixed="right"`，列名「操作」，`align="center"`
- 操作列宽度三档：按钮 ≤2 用 `120px`，=3 用 `160px`，≥4 用 `180px`
- 按钮数 ≥ 4 时折叠为「前 2 平铺 + el-dropdown 更多」
- 折叠阈值用常量 `ACTION_COLLAPSE_THRESHOLD = 3`，放 `src/config/constants.ts`
- 危险操作按下拉项 `divided` 分隔

### 表单

- `label-width="110px"` 写在 `<el-form>` 上
- 长 label 单项扩展到 `140px`，不改整表默认值
- 文本输入框带 `maxlength`（默认 `200`）+ `show-word-limit`
- 必填项 `rules` 配 `required: true`，trigger 用 `blur`（select 用 `change`）
- placeholder：必填「请输入+字段名」，可选项「请输入+字段名（选填）」
- 重置用 `formRef.value?.resetFields()`，不手动 assign

完整规则、代码模板与 AI 自检 checklist 见主源文件。

# CSS最佳实践规范 (302)

## 规则概述

本规范定义了CSS的编码规范和最佳实践，旨在提高样式代码的可读性、可维护性和性能。

## 基本规范

### 1.1 代码格式

- 缩进使用2个空格（一个tab）
- 每个属性声明末尾都要加分号
- 选择器和声明块之间使用一个空格
- 每个属性单独一行

```css
/* 推荐 */
.selector {
  property1: value1;
  property2: value2;
}

/* 不推荐 */
.selector{property1:value1;property2:value2;}
```

### 1.2 命名规范

- 类名使用有意义的命名，反映元素用途而非外观
- 使用连字符（-）作为类名中单词的分隔符
- 避免使用下划线（_）和驼峰式命名
- ID和类名小写

```css
/* 推荐 */
.nav-item {
  margin-right: 10px;
}

/* 不推荐 */
.navItem {
  margin-right: 10px;
}

/* 不推荐 - 基于表现而非用途 */
.blue-button {
  background-color: blue;
}

/* 推荐 - 基于用途 */
.btn-primary {
  background-color: blue;
}
```

## 选择器规范

### 2.1 选择器性能

- 避免使用通配符选择器（*）
- 避免使用标签名作为选择器
- 使用直接子选择器优化性能
- 选择器嵌套层级不超过3层

```css
/* 不推荐 - 标签选择器 */
div a span {
  color: red;
}

/* 推荐 - 使用类选择器 */
.menu .menu-link .icon {
  color: red;
}

/* 更好 - 使用直接子选择器减少层级 */
.menu > .menu-link > .icon {
  color: red;
}

/* 最佳 - 扁平化选择器 */
.menu-icon {
  color: red;
}
```

### 2.2 避免使用ID选择器

- 尽量使用类选择器，避免使用ID选择器（高特异性会导致样式难以覆盖）

```css
/* 不推荐 */
#header {
  padding: 20px;
}

/* 推荐 */
.header {
  padding: 20px;
}
```

## 属性规范

### 3.1 属性顺序

按照特定的顺序组织属性，提高代码可读性：

1. 布局属性（position, display, float 等）
2. 盒模型属性（width, height, margin, padding 等）
3. 视觉属性（background, border, box-shadow 等）
4. 文字排版（color, font, text-align, text-transform 等）
5. 其他属性

```css
.element {
  /* 布局属性 */
  position: absolute;
  display: block;
  float: left;
  
  /* 盒模型属性 */
  width: 100px;
  height: 100px;
  margin: 10px;
  padding: 10px;
  
  /* 视觉属性 */
  background: #f5f5f5;
  border: 1px solid #e5e5e5;
  border-radius: 3px;
  
  /* 文字排版 */
  color: #333;
  font-size: 16px;
  text-align: center;
  
  /* 其他 */
  cursor: pointer;
}
```

### 3.2 简写属性

- 尽量使用简写属性
- 省略值为0的单位
- 十六进制值使用小写字母，尽可能使用简写

```css
/* 不推荐 */
.element {
  margin-top: 0px;
  margin-right: 10px;
  margin-bottom: 20px;
  margin-left: 10px;
  background-color: #FFFFFF;
}

/* 推荐 */
.element {
  margin: 0 10px 20px;
  background-color: #fff;
}
```

## 组织规范

### 4.1 模块化CSS

- 采用模块化方式组织CSS，每个组件维护自己的样式
- 使用BEM命名约定（Block-Element-Modifier）提高可读性和可维护性

```css
/* Block组件 */
.card {
  background: #fff;
  border-radius: 2px;
}

/* Element子元素 */
.card__title {
  font-size: 18px;
  font-weight: bold;
}

.card__content {
  padding: 20px;
}

/* Modifier修饰符 */
.card--featured {
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
}
```

### 4.2 样式文件组织

- 按照功能或组件对CSS文件进行分组
- 创建基础样式、通用组件、特定页面样式等分类

```
styles/
├── base/
│   ├── reset.css
│   ├── typography.css
│   └── variables.css
├── components/
│   ├── buttons.css
│   ├── forms.css
│   └── navigation.css
├── layout/
│   ├── header.css
│   ├── footer.css
│   └── grid.css
└── pages/
    ├── home.css
    └── about.css
```

## 响应式设计

### 5.1 媒体查询

- 使用移动优先的方法，先为移动设备设计样式，再使用媒体查询适配更大的屏幕
- 在CSS文件底部添加媒体查询，或者放入单独的文件

```css
/* 基础样式（移动设备优先） */
.container {
  padding: 15px;
}

/* 平板设备 */
@media (min-width: 768px) {
  .container {
    padding: 20px;
  }
}

/* 桌面设备 */
@media (min-width: 1024px) {
  .container {
    padding: 30px;
    max-width: 1200px;
    margin: 0 auto;
  }
}
```

### 5.2 使用相对单位

- 优先使用相对单位（如em, rem, vw, vh）而非像素值
- 使用百分比设置宽度，使布局更灵活

```css
/* 不推荐 */
.text {
  font-size: 16px;
  line-height: 24px;
  margin-bottom: 24px;
}

/* 推荐 */
.text {
  font-size: 1rem;
  line-height: 1.5;
  margin-bottom: 1.5rem;
}
```

## 注释规范

### 6.1 区块注释

- 使用区块注释标记主要区块

```css
/* ==========================================================================
   头部区域样式
   ========================================================================== */

.header {
  background-color: #fff;
  border-bottom: 1px solid #eee;
}

/* 导航菜单 */
.header-nav {
  display: flex;
}
```

### 6.2 单行注释

- 在复杂样式属性前使用单行注释说明

```css
.element {
  /* 使用固定宽度确保在各种屏幕上一致的表现 */
  width: 280px;
  
  /* 使用负边距配合绝对定位创建悬浮效果 */
  margin-top: -20px;
}
```

## 性能优化

### 7.1 避免重绘和重排

- 尽量修改会触发重排的CSS属性
- 使用transform和opacity进行动画，而非改变布局属性

```css
/* 不推荐 - 触发重排 */
.element {
  animation: move 1s ease;
}
@keyframes move {
  from { top: 0; left: 0; }
  to { top: 100px; left: 100px; }
}

/* 推荐 - 只触发重绘，性能更好 */
.element {
  animation: move 1s ease;
}
@keyframes move {
  from { transform: translate(0, 0); }
  to { transform: translate(100px, 100px); }
}
```

### 7.2 选择器性能优化

- 避免使用通配符和属性选择器
- 减少选择器的层级和复杂度

```css
/* 不推荐 - 性能差 */
[type="text"] {
  border: 1px solid #ccc;
}

/* 推荐 - 性能更好 */
.input-text {
  border: 1px solid #ccc;
}
```

## 预处理器使用

### 8.1 LESS/SASS规范

- 将公共样式抽离为变量和混合
- 避免嵌套层级超过3层
- 按逻辑组织嵌套结构

```less
// 变量定义
@primary-color: #3498db;
@spacing-unit: 10px;

// 混合定义
.box-shadow(@shadow) {
  -webkit-box-shadow: @shadow;
  -moz-box-shadow: @shadow;
  box-shadow: @shadow;
}

// 组件样式
.card {
  background: white;
  margin-bottom: @spacing-unit * 2;
  .box-shadow(0 2px 5px rgba(0, 0, 0, 0.1));
  
  // 元素
  &__header {
    border-bottom: 1px solid #eee;
    padding: @spacing-unit;
    
    // 避免嵌套过深
    h2 {
      color: @primary-color;
    }
  }
  
  &__content {
    padding: @spacing-unit;
  }
}

# HTML结构规范 (301)

## 规则概述

本规范定义了HTML文档的结构和编码规范，旨在提高代码的可读性、可维护性和语义化。

## 基本规范

### 1.1 文档结构

- 使用 HTML5 文档类型：`<!DOCTYPE html>`
- 使用 UTF-8 字符编码：`<meta charset="UTF-8">`
- 添加适当的视口设置：`<meta name="viewport" content="width=device-width, initial-scale=1.0">`
- 使用语义化标签组织页面结构：`<header>`, `<footer>`, `<main>`, `<section>`, `<article>`, `<nav>`, `<aside>`

```html
<!DOCTYPE html>
<html lang="zh-CN">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>页面标题</title>
</head>
<body>
  <!-- 头部区域 开始 -->
  <header>
    <nav>
      <ul>
        <li><a href="/">首页</a></li>
        <li><a href="/about">关于</a></li>
      </ul>
    </nav>
  </header>
  <!-- 头部区域 结束 -->
  
  <!-- 主要内容 开始 -->
  <main>
    <section>
      <h2>内容区域标题</h2>
      <article>
        <h3>文章标题</h3>
        <p>内容区块</p>
      </article>
    </section>
    <aside>侧边栏</aside>
  </main>
  <!-- 主要内容 结束 -->
  
  <!-- 页脚区域 开始 -->
  <footer>
    <p>版权信息</p>
  </footer>
  <!-- 页脚区域 结束 -->
</body>
</html>
```

### 1.2 代码格式

- 缩进使用 2 个空格（一个 tab）
- 使用双引号 `"` 而非单引号 `'` 标记属性值
- 标签名、属性名全部使用小写

```html
<!-- 推荐 -->
<div class="example" data-type="demo">
  <p>示例文本</p>
</div>

<!-- 不推荐 -->
<DIV CLASS='example' data-Type='demo'>
  <P>示例文本</P>
</DIV>
```

### 1.3 分块注释

在每个组件模块的起始和结束位置添加HTML注释，便于识别模块的范围：

```html
<!-- 用户信息模块 开始 -->
<section class="user-info">
  <h2>用户详情</h2>
  <div class="user-avatar">
    <img src="avatar.jpg" alt="用户头像">
  </div>
  <div class="user-details">
    <!-- 用户基本信息 -->
    <p>姓名：张三</p>
    <p>年龄：30</p>
  </div>
</section>
<!-- 用户信息模块 结束 -->
```

## 语义化规范

### 2.1 使用语义化标签

优先使用语义化标签，而不是简单的 `<div>` 或 `<span>`：

```html
<!-- 推荐 -->
<header>
  <h1>网站标题</h1>
</header>
<nav>
  <ul>
    <li><a href="/">首页</a></li>
    <li><a href="/about">关于</a></li>
  </ul>
</nav>
<main>
  <article>
    <h2>文章标题</h2>
    <p>文章内容...</p>
  </article>
</main>
<footer>
  <p>版权信息</p>
</footer>

<!-- 不推荐 -->
<div class="header">
  <h1>网站标题</h1>
</div>
<div class="nav">
  <ul>
    <li><a href="/">首页</a></li>
    <li><a href="/about">关于</a></li>
  </ul>
</div>
<div class="content">
  <div class="article">
    <h2>文章标题</h2>
    <p>文章内容...</p>
  </div>
</div>
<div class="footer">
  <p>版权信息</p>
</div>
```

### 2.2 标题层级

- 一个页面只有一个 `<h1>` 标签
- 标题标签按层级顺序使用，不要跳过级别

```html
<!-- 推荐 -->
<h1>网站标题</h1>
<section>
  <h2>主要内容标题</h2>
  <article>
    <h3>文章标题</h3>
    <h4>文章子标题</h4>
  </article>
</section>

<!-- 不推荐 -->
<h1>网站标题</h1>
<section>
  <h3>主要内容标题</h3> <!-- 跳过了 h2 -->
  <article>
    <h2>文章标题</h2> <!-- 标题层级混乱 -->
    <h5>文章子标题</h5> <!-- 跳过了 h4 -->
  </article>
</section>
```

## 属性规范

### 3.1 属性顺序

HTML 属性应当按照特定的顺序排列，以提高代码的可读性：

1. `id`
2. `class`
3. `name`
4. `data-*`
5. `src`, `href`, `for`, `type`, `value` 等
6. `title`, `alt` 等
7. `aria-*`, `role`
8. 事件处理函数 `on*`

```html
<a id="unique-id" class="btn btn-primary" data-toggle="modal" href="https://example.com" title="点击查看详情" onclick="handleClick()">详情</a>
```

### 3.2 布尔属性

布尔属性不需要指定属性值，只需添加属性名即可：

```html
<!-- 推荐 -->
<input type="text" disabled>
<input type="checkbox" checked>

<!-- 不推荐 -->
<input type="text" disabled="disabled">
<input type="checkbox" checked="checked">
```

## 可访问性

### 4.1 表单控件

每个表单控件都应有对应的 `<label>` 标签，并使用 `for` 属性关联：

```html
<!-- 推荐 -->
<label for="username">用户名：</label>
<input type="text" id="username" name="username">

<!-- 不推荐 -->
用户名：<input type="text" name="username">
```

### 4.2 替代文本

所有 `<img>` 标签必须包含 `alt` 属性，提供替代文本：

```html
<!-- 推荐 -->
<img src="logo.png" alt="公司标志">

<!-- 对于装饰性图片 -->
<img src="decoration.png" alt="">
```

## 最佳实践

### 5.1 避免过多嵌套

避免不必要的标签嵌套，保持结构简洁：

```html
<!-- 推荐 -->
<ul class="menu">
  <li>菜单项1</li>
  <li>菜单项2</li>
</ul>

<!-- 不推荐 -->
<div class="menu-container">
  <div class="menu-wrapper">
    <ul class="menu">
      <li><span>菜单项1</span></li>
      <li><span>菜单项2</span></li>
    </ul>
  </div>
</div>
```

### 5.2 自闭合标签

对于无内容的标签，使用自闭合格式：

```html
<!-- 推荐 -->
<img src="logo.png" alt="Logo">
<input type="text" name="username">
<br>

<!-- 不推荐 -->
<img src="logo.png" alt="Logo"></img>
<input type="text" name="username"></input>
<br></br>

# JavaScript开发规范 (303)

## 规则概述

本规范定义了JavaScript编码的最佳实践，旨在提高代码质量、可维护性和团队协作效率。

## 1. 基础语法规范

### 1.1 变量声明 ❤️

- 使用 `const` 和 `let` 替代 `var`
- 优先使用 `const`，只有在需要重新赋值时才使用 `let`
- 变量命名使用驼峰命名法

```javascript
// 推荐
const MAX_COUNT = 100;
const userName = '张三';
let currentIndex = 0;

// 不推荐
var maxCount = 100;
var user_name = '张三';
var current_index = 0;
```

### 1.2 箭头函数使用 ❤️

- 优先使用箭头函数，特别是在回调函数和事件处理程序中
- 保持箭头函数的简洁性

```javascript
// 推荐
const numbers = [1, 2, 3];
const doubled = numbers.map(n => n * 2);

// 复杂逻辑使用花括号
const users = data.map(user => {
  return {
    id: user.id,
    name: user.name,
    email: user.email.toLowerCase()
  };
});

// 不推荐
const doubled = numbers.map(function(n) {
  return n * 2;
});
```

### 1.3 模板字符串 ❤️

- 使用模板字符串进行字符串拼接
- 避免使用字符串连接符 `+`

```javascript
// 推荐
const userName = '张三';
const message = `欢迎回来，${userName}！`;
const url = `/api/users/${userId}/profile`;

// 不推荐
const message = '欢迎回来，' + userName + '！';
const url = '/api/users/' + userId + '/profile';
```

## 2. 函数规范

### 2.1 函数命名 ❤️

- 使用动词或动词短语命名函数
- 函数名应该清晰表达其功能

```javascript
// 推荐
function getUserInfo() {}
function calculateTotalPrice() {}
function validateEmail() {}

// 不推荐
function user() {}
function total() {}
function check() {}
```

### 2.2 函数参数 ❤️

- 限制函数参数数量（建议不超过3个）
- 使用对象参数来处理多个参数
- 为参数提供默认值

```javascript
// 推荐
function createUser({ name, email, age = 18 }) {
  // 函数实现
}

// 不推荐
function createUser(name, email, age, gender, phone, address) {
  // 参数过多，难以维护
}
```

### 2.3 函数长度和复杂度

- 保持函数简短，单一职责原则
- 函数长度建议不超过20-30行
- 复杂逻辑应该拆分成多个小函数

```javascript
// 推荐
function getUserData(userId) {
  return fetchUser(userId)
    .then(validateUserData)
    .then(formatUserData)
    .catch(handleUserError);
}

function validateUserData(user) {
  if (!user.name || !user.email) {
    throw new Error('用户数据不完整');
  }
  return user;
}

function formatUserData(user) {
  return {
    id: user.id,
    name: user.name.trim(),
    email: user.email.toLowerCase(),
    avatar: user.avatar || DEFAULT_AVATAR
  };
}

// 不推荐
function getUserData(userId) {
  return fetch(userId).then(response => {
    if (response.ok) {
      return response.json().then(user => {
        if (user.name && user.email) {
          return {
            id: user.id,
            name: user.name.trim(),
            email: user.email.toLowerCase(),
            avatar: user.avatar || DEFAULT_AVATAR
          };
        } else {
          throw new Error('用户数据不完整');
        }
      });
    } else {
      throw new Error('获取用户数据失败');
    }
  }).catch(error => {
    console.error('Error:', error);
    throw error;
  });
}
```

## 3. 异步编程规范

### 3.1 Promise和Async/Await ❤️

- 优先使用 `async/await` 处理异步操作
- 正确处理Promise的错误

```javascript
// 推荐
async function fetchUserData(userId) {
  try {
    const response = await fetch(`/api/users/${userId}`);
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    const userData = await response.json();
    return userData;
  } catch (error) {
    console.error('获取用户数据失败:', error);
    throw error;
  }
}

// 不推荐
function fetchUserData(userId) {
  return fetch(`/api/users/${userId}`)
    .then(response => response.json())
    .catch(error => {
      console.log(error);
    });
}
```

### 3.2 并发异步操作

- 使用 `Promise.all()` 处理多个并发异步操作
- 避免不必要的串行异步操作

```javascript
// 推荐
async function fetchUserAndOrders(userId) {
  const [user, orders] = await Promise.all([
    fetchUser(userId),
    fetchUserOrders(userId)
  ]);
  return { user, orders };
}

// 不推荐
async function fetchUserAndOrders(userId) {
  const user = await fetchUser(userId);
  const orders = await fetchUserOrders(userId);
  return { user, orders };
}
```

## 4. 数组和对象操作

### 4.1 数组方法 ❤️

- 优先使用数组的高阶方法（map, filter, reduce, find等）
- 避免使用传统的for循环进行数组操作

```javascript
// 推荐
const activeUsers = users.filter(user => user.isActive);
const userNames = users.map(user => user.name);
const totalAge = users.reduce((sum, user) => sum + user.age, 0);

// 不推荐
const activeUsers = [];
for (let i = 0; i < users.length; i++) {
  if (users[i].isActive) {
    activeUsers.push(users[i]);
  }
}
```

### 4.2 对象解构和展开 ❤️

- 使用对象解构获取属性
- 使用展开运算符进行对象合并

```javascript
// 推荐
const { name, email, age = 18 } = user;
const newUser = { ...user, age: age + 1 };

// 不推荐
const name = user.name;
const email = user.email;
const age = user.age || 18;
const newUser = Object.assign({}, user, { age: age + 1 });
```

## 5. 错误处理规范

### 5.1 错误类型 ❤️

- 使用适当的错误类型
- 提供有意义的错误信息

```javascript
// 推荐
class ValidationError extends Error {
  constructor(message, field) {
    super(message);
    this.name = 'ValidationError';
    this.field = field;
  }
}

function validateEmail(email) {
  if (!email.includes('@')) {
    throw new ValidationError('邮箱格式不正确', 'email');
  }
}

// 不推荐
function validateEmail(email) {
  if (!email.includes('@')) {
    throw new Error('邮箱格式不正确');
  }
}
```

### 5.2 错误边界

- 在适当的地方捕获和处理错误
- 不要静默捕获错误

```javascript
// 推荐
async function saveUser(userData) {
  try {
    validateUserData(userData);
    const savedUser = await api.saveUser(userData);
    return savedUser;
  } catch (error) {
    if (error instanceof ValidationError) {
      showErrorMessage(`验证失败: ${error.message}`);
    } else {
      showErrorMessage('保存用户失败，请稍后重试');
      console.error('保存用户失败:', error);
    }
    throw error;
  }
}

// 不推荐
async function saveUser(userData) {
  try {
    validateUserData(userData);
    return await api.saveUser(userData);
  } catch (error) {
    // 静默捕获错误，不利于调试
  }
}
```

## 6. 代码组织规范

### 6.1 模块化 ❤️

- 使用ES6模块语法
- 每个模块应该有明确的职责

```javascript
// userService.js - 推荐
export class UserService {
  async getUser(id) {
    // 实现代码
  }
  
  async updateUser(id, data) {
    // 实现代码
  }
}

export const userService = new UserService();

// 使用
import { userService } from '@/services/userService';

// 不推荐
window.getUser = function(id) {
  // 全局函数，难以维护
};
```

### 6.2 代码复用

- 提取公共逻辑到工具函数
- 避免代码重复

```javascript
// 推荐 - 工具函数
export function debounce(func, wait) {
  let timeout;
  return function executedFunction(...args) {
    const later = () => {
      clearTimeout(timeout);
      func(...args);
    };
    clearTimeout(timeout);
    timeout = setTimeout(later, wait);
  };
}

export function throttle(func, limit) {
  let inThrottle;
  return function() {
    const args = arguments;
    const context = this;
    if (!inThrottle) {
      func.apply(context, args);
      inThrottle = true;
      setTimeout(() => inThrottle = false, limit);
    }
  };
}

// 使用
const searchHandler = debounce((query) => {
  performSearch(query);
}, 300);

// 不推荐 - 重复实现
input.addEventListener('input', (e) => {
  clearTimeout(window.searchTimeout);
  window.searchTimeout = setTimeout(() => {
    performSearch(e.target.value);
  }, 300);
});
```

## 7. 性能优化规范

### 7.1 内存管理

- 及时清理事件监听器和定时器
- 避免内存泄漏

```javascript
// 推荐
class TimerManager {
  constructor() {
    this.timers = new Set();
  }
  
  setTimer(callback, delay) {
    const timer = setTimeout(() => {
      this.timers.delete(timer);
      callback();
    }, delay);
    this.timers.add(timer);
    return timer;
  }
  
  clearAll() {
    this.timers.forEach(timer => clearTimeout(timer));
    this.timers.clear();
  }
}

// 使用
const timerManager = new TimerManager();
const timer = timerManager.setTimer(() => {
  console.log('Timer executed');
}, 1000);

// 清理
timerManager.clearAll();

// 不推荐
let timer = setTimeout(() => {
  console.log('Timer executed');
}, 1000);
// 没有清理机制
```

### 7.2 循环优化

- 避免在循环中进行重复计算
- 使用适当的循环方法

```javascript
// 推荐
const items = getItems();
const processedItems = items.map(item => {
  const result = expensiveCalculation(item);
  return transformItem(item, result);
});

// 不推荐
const processedItems = [];
for (let i = 0; i < getItems().length; i++) {
  const item = getItems()[i];
  const result = expensiveCalculation(item);
  processedItems.push(transformItem(item, result));
}
```

## 8. 现代JavaScript特性

### 8.1 可选链和空值合并 ❤️

- 使用可选链操作符 `?.`
- 使用空值合并操作符 `??`

```javascript
// 推荐
const userName = user?.profile?.name ?? '匿名用户';
const settings = user?.settings ?? DEFAULT_SETTINGS;

// 不推荐
const userName = user && user.profile && user.profile.name ? user.profile.name : '匿名用户';
const settings = user.settings != null ? user.settings : DEFAULT_SETTINGS;
```

### 8.2 动态导入

- 使用动态导入实现代码分割
- 按需加载模块

```javascript
// 推荐
async function loadHeavyComponent() {
  const { HeavyComponent } = await import('./HeavyComponent');
  return new HeavyComponent();
}

// 不推荐
import { HeavyComponent } from './HeavyComponent';
// 组件在初始加载时就被引入
```

## 9. 测试规范

### 9.1 可测试性

- 编写可测试的代码
- 避免紧密耦合

```javascript
// 推荐
export function calculateDiscount(price, discountRate) {
  return price * (1 - discountRate);
}

// 容易测试
describe('calculateDiscount', () => {
  it('should calculate correct discount', () => {
    expect(calculateDiscount(100, 0.1)).toBe(90);
    expect(calculateDiscount(200, 0.25)).toBe(150);
  });
});

// 不推荐
function calculateDiscount(order) {
  // 紧密耦合，难以测试
  return order.price * (1 - order.user.membership.discountRate);
}
```

### 9.2 纯函数

- 优先编写纯函数
- 避免副作用

```javascript
// 推荐 - 纯函数
function addItem(items, newItem) {
  return [...items, newItem];
}

// 不推荐 - 有副作用
function addItem(items, newItem) {
  items.push(newItem);
  return items;
}
```

## 10. 代码风格工具配置

### 10.1 ESLint配置建议

```javascript
// .eslintrc.js 推荐配置
module.exports = {
  env: {
    browser: true,
    es2021: true,
    node: true,
  },
  extends: [
    'eslint:recommended',
    '@vue/typescript/recommended',
  ],
  parserOptions: {
    ecmaVersion: 12,
    sourceType: 'module',
  },
  rules: {
    'no-console': process.env.NODE_ENV === 'production' ? 'warn' : 'off',
    'no-debugger': process.env.NODE_ENV === 'production' ? 'warn' : 'off',
    'prefer-const': 'error',
    'no-var': 'error',
    'object-shorthand': 'error',
    'prefer-arrow-callback': 'error',
    'prefer-template': 'error',
    'template-curly-spacing': 'error',
    'arrow-spacing': 'error',
    'no-duplicate-imports': 'error',
    'prefer-destructuring': ['error', {
      'object': true,
      'array': false
    }],
  },
};
```

这个JavaScript规范涵盖了现代JavaScript开发的最佳实践，包括语法、函数、异步编程、性能优化、错误处理等方面，可以帮助团队编写更高质量的JavaScript代码。

# Mock 接口生成规范 (310)

## 响应结构

所有 mock 接口的 `response` 返回值**必须**遵循以下最外层结构：

```ts
{
  e: string;   // 错误信息，成功时为空字符串 ''
  d: unknown;  // 数据内容，业务数据放在此字段中
  m: number;   // 状态标识，1 表示成功（已由 defHttp 拦截，m === 1 视为正常响应）
}
```

### 字段说明

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| `e` | `string` | 是 | 错误描述，成功时传空字符串 `''` |
| `d` | `any` | 是 | 实际业务数据，列表接口通常为 `{ list, total }`，详情接口为对象 |
| `m` | `number` | 是 | 响应状态码，`1` 表示成功，其他值表示异常（由 `defHttp` 统一拦截处理） |

### 正确示例

```ts
// 成功响应
return {
  m: 1,
  e: '',
  d: {
    list: [...],
    total: 100,
  },
};

// 失败响应
return {
  m: 0,
  e: '参数错误',
  d: null,
};
```

### 错误示例（禁止）

```ts
// ❌ 缺少外层结构，直接返回数据
return { list: [...], total: 100 };

// ❌ 字段命名错误
return { code: 200, message: 'ok', data: {...} };

// ❌ m 值缺失
return { e: '', d: {...} };
```

## 文件组织

- 每个业务模块在 `mock/` 下单独建立目录，入口文件为 `index.ts`
- 导出格式为 `MockMethod[]`（使用 `vite-plugin-mock`）
- URL 统一以 `/api/` 开头

## 注意事项

- `m === 1` 是前端 `defHttp` 判断请求成功的唯一依据，mock 数据必须保持一致
- `d` 中放置所有业务数据，不要在最外层添加额外字段
- 模拟异常场景时，设置 `m` 为非 1 值，并在 `e` 中给出错误描述

# Vue开发规范 (304)

## 规则概述

本规范定义了Vue.js开发的编码规范和最佳实践，旨在提高Vue应用的可维护性、可读性和团队协作效率。适用于Vue 2和Vue 3项目。

## 1. 组件规范 ❤️

### 1.1 组件命名

- 组件名必须始终使用大驼峰命名法（PascalCase）
- 组件名应该始终是多个单词组成（≥2个单词），避免与HTML元素冲突
- 文件名使用小写字母加中划线格式（kebab-case）
- 组件的name属性必须与文件名保持一致

```javascript
// 推荐
// UserProfile.vue
export default {
  name: 'UserProfile',
  // ...
}

// 不推荐
// userprofile.vue
export default {
  name: 'userprofile',
  // ...
}
```

### 1.2 组件结构

- 单文件组件必须按照`<template>`、`<script>`、`<style>`的顺序组织
- 使用作用域样式`<style scoped>`，避免全局样式污染
- 组件模板根元素只能有一个

```vue
<template>
  <div class="user-profile">
    <!-- 组件内容 -->
  </div>
</template>

<script>
export default {
  name: 'UserProfile',
  // 组件逻辑
}
</script>

<style scoped>
.user-profile {
  /* 组件样式 */
}
</style>
```

### 1.3 组件复用性

- 保持组件职责单一，避免组件过大
- 提取可复用逻辑为混入（mixins）或组合式函数（composables）
- 复杂组件应该拆分成多个小组件

## 2. Props规范 ❤️

### 2.1 Props定义

- 必须指定props类型
- 必须添加注释说明其用途
- 必须设置required或default，二选一
- 使用camelCase命名，在模板中使用kebab-case

```javascript
// 推荐
props: {
  // 用户级别，用于显示皇冠个数
  userLevel: {
    type: String,
    required: true
  },
  // 用户头像URL
  avatarUrl: {
    type: String,
    default: ''
  }
}

// 不推荐
props: ['userLevel', 'avatarUrl']
```

### 2.2 Props使用原则

- 避免直接修改props，应通过data创建本地副本
- 复杂数据类型使用函数返回默认值

```javascript
// 推荐
props: {
  userConfig: {
    type: Object,
    default: () => ({
      theme: 'light',
      language: 'zh-CN'
    })
  }
}

// 不推荐
props: {
  userConfig: {
    type: Object,
    default: {}
  }
}
```

## 3. 数据规范

### 3.1 组件data

- 组件的data必须是一个函数，返回一个对象
- 避免在data中定义不必要的复杂对象

```javascript
// 推荐
export default {
  data() {
    return {
      userList: [],
      currentPage: 1,
      isLoading: false
    }
  }
}

// 不推荐
export default {
  data: {
    userList: [],
    currentPage: 1
  }
}
```

### 3.2 响应式数据

- 优先使用Vue 3的Composition API（reactive/ref）
- 合理使用计算属性（computed）缓存复杂计算结果
- 避免在模板中编写复杂表达式

```javascript
// 推荐 - Vue 3 Composition API
import { ref, computed } from 'vue'

export default {
  setup() {
    const firstName = ref('')
    const lastName = ref('')
    
    const fullName = computed(() => {
      return `${firstName.value} ${lastName.value}`
    })
    
    return {
      firstName,
      lastName,
      fullName
    }
  }
}
```

## 4. 事件规范

### 4.1 事件命名

- 使用kebab-case命名自定义事件
- 事件名应该清晰表达事件含义
- 避免使用过于通用的事件名

```javascript
// 推荐
this.$emit('user-selected', user)
this.$emit('form-submitted', formData)

// 不推荐
this.$emit('click', user)
this.$emit('submit')
```

### 4.2 事件处理

- 使用v-on指令绑定事件（缩写为@）
- 复杂事件处理函数应该定义在methods中
- 避免在模板中直接编写复杂的事件处理逻辑

```vue
<!-- 推荐 -->
<template>
  <button @click="handleSubmit">提交</button>
</template>

<script>
export default {
  methods: {
    handleSubmit() {
      // 复杂的提交逻辑
      this.validateForm()
      this.submitData()
    }
  }
}
</script>

<!-- 不推荐 -->
<template>
  <button @click="if (form.valid) { submitData(); showSuccess(); }">
    提交
  </button>
</template>
```

## 5. 模板规范 ❤️

### 5.1 模板语法

- 使用双大括号{{ }}进行文本插值
- 避免在模板中使用复杂的JavaScript表达式
- 使用计算属性或方法处理复杂逻辑

```vue
<!-- 推荐 -->
<template>
  <div>
    <p>{{ fullName }}</p>
    <p>{{ formatDate(birthDate) }}</p>
  </div>
</template>

<!-- 不推荐 -->
<template>
  <div>
    <p>{{ firstName + ' ' + lastName }}</p>
    <p>{{ birthDate.getFullYear() + '-' + (birthDate.getMonth() + 1) + '-' + birthDate.getDate() }}</p>
  </div>
</template>
```

### 5.2 条件渲染

- 使用v-if进行条件渲染，v-show用于频繁切换的场景
- 避免在同一元素上同时使用v-if和v-for

```vue
<!-- 推荐 -->
<template>
  <div v-if="userList.length > 0">
    <user-item 
      v-for="user in userList" 
      :key="user.id"
      :user="user"
    />
  </div>
  <div v-else>
    暂无数据
  </div>
</template>

<!-- 不推荐 -->
<template>
  <user-item 
    v-for="user in userList" 
    v-if="user.isActive"
    :key="user.id"
    :user="user"
  />
</template>
```

### 5.3 列表渲染

- 必须为v-for添加key属性
- key值应该是唯一且稳定的标识符
- 不涉及增删的列表可以使用index作为key

```vue
<!-- 推荐 -->
<template>
  <ul>
    <li v-for="item in itemList" :key="item.id">
      {{ item.name }}
    </li>
  </ul>
</template>

<!-- 不推荐 -->
<template>
  <ul>
    <li v-for="item in itemList">
      {{ item.name }}
    </li>
  </ul>
</template>
```

## 6. 样式规范

### 6.1 作用域样式

- 必须使用scoped属性限制样式作用域
- 避免使用全局样式，除非是必要的全局样式

```vue
<!-- 推荐 -->
<style scoped>
.user-profile {
  padding: 20px;
}

.user-avatar {
  width: 80px;
  height: 80px;
  border-radius: 50%;
}
</style>
```

### 6.2 样式命名

- 使用BEM命名规范（Block-Element-Modifier）
- 类名应该反映组件的用途而非外观

```css
/* 推荐 */
.user-profile {}
.user-profile__header {}
.user-profile__avatar {}
.user-profile--large {}

/* 不推荐 */
.red-text {}
.big-avatar {}
.user-profile-wrapper {}
```

## 7. 生命周期规范

### 7.1 生命周期顺序

- 按照生命周期顺序组织代码：created -> mounted -> updated -> destroyed
- Vue 3中按照：setup -> onMounted -> onUpdated -> onUnmounted

```javascript
// 推荐 - Vue 2
export default {
  created() {
    // 初始化数据
  },
  mounted() {
    // DOM操作
  },
  updated() {
    // 数据更新后
  },
  destroyed() {
    // 清理工作
  }
}

// 推荐 - Vue 3
import { onMounted, onUpdated, onUnmounted } from 'vue'

export default {
  setup() {
    // 组合式逻辑
    
    onMounted(() => {
      // DOM操作
    })
    
    onUpdated(() => {
      // 数据更新后
    })
    
    onUnmounted(() => {
      // 清理工作
    })
  }
}
```

### 7.2 异步操作

- 在created或mounted钩子中进行异步数据获取
- 正确处理异步操作的错误

```javascript
// 推荐
export default {
  async created() {
    try {
      await this.fetchUserData()
    } catch (error) {
      console.error('获取用户数据失败:', error)
      this.showErrorMessage('获取用户数据失败')
    }
  },
  
  methods: {
    async fetchUserData() {
      const response = await api.getUserList()
      this.userList = response.data
    }
  }
}
```

## 8. 路由规范

### 8.1 路由命名

- name属性使用PascalCase命名
- path使用kebab-case命名
- 保持路由名称与组件名称一致

```javascript
// 推荐
const routes = [
  {
    path: '/user-profile',
    name: 'UserProfile',
    component: () => import('@/views/UserProfile.vue')
  },
  {
    path: '/user-list',
    name: 'UserList',
    component: () => import('@/views/UserList.vue')
  }
]

// 不推荐
const routes = [
  {
    path: '/userProfile',
    name: 'user-profile',
    component: UserProfile
  }
]
```

### 8.2 路由组织

- 按功能模块组织路由
- 使用嵌套路由组织相关页面

```javascript
// 推荐
const routes = [
  {
    path: '/user',
    component: UserLayout,
    children: [
      {
        path: 'profile',
        name: 'UserProfile',
        component: () => import('@/views/user/Profile.vue')
      },
      {
        path: 'settings',
        name: 'UserSettings',
        component: () => import('@/views/user/Settings.vue')
      }
    ]
  }
]
```

## 9. 状态管理规范

### 9.1 Vuex规范

- 使用模块化组织store
- mutations必须是同步函数
- actions处理异步操作
- getters用于派生状态

```javascript
// 推荐
const userModule = {
  namespaced: true,
  
  state: () => ({
    userList: [],
    currentUser: null
  }),
  
  mutations: {
    SET_USER_LIST(state, userList) {
      state.userList = userList
    },
    SET_CURRENT_USER(state, user) {
      state.currentUser = user
    }
  },
  
  actions: {
    async fetchUserList({ commit }) {
      try {
        const response = await api.getUserList()
        commit('SET_USER_LIST', response.data)
      } catch (error) {
        console.error('获取用户列表失败:', error)
        throw error
      }
    }
  },
  
  getters: {
    activeUsers: state => state.userList.filter(user => user.isActive),
    userCount: state => state.userList.length
  }
}
```

### 9.2 Pinia规范（Vue 3）

- 使用组合式API风格
- 合理组织store文件结构
- 使用setup store语法

```javascript
// 推荐
import { defineStore } from 'pinia'
import { ref, computed } from 'vue'

export const useUserStore = defineStore('user', () => {
  const userList = ref([])
  const currentUser = ref(null)
  
  const activeUsers = computed(() => 
    userList.value.filter(user => user.isActive)
  )
  
  const userCount = computed(() => userList.value.length)
  
  async function fetchUserList() {
    try {
      const response = await api.getUserList()
      userList.value = response.data
    } catch (error) {
      console.error('获取用户列表失败:', error)
      throw error
    }
  }
  
  return {
    userList,
    currentUser,
    activeUsers,
    userCount,
    fetchUserList
  }
})
```

## 10. 性能优化规范

### 10.1 组件优化

- 使用v-show替代v-if进行频繁切换
- 合理使用keep-alive缓存组件
- 使用异步组件进行代码分割

```javascript
// 推荐
const AsyncUserProfile = () => import('@/components/UserProfile.vue')

export default {
  components: {
    UserProfile: AsyncUserProfile
  }
}
```

### 10.2 响应式优化

- 避免在data中定义深层嵌套的复杂对象
- 使用shallowRef或shallowReactive减少响应式开销
- 合理使用计算属性缓存计算结果

```javascript
// 推荐
import { shallowRef, computed } from 'vue'

export default {
  setup() {
    const largeList = shallowRef([])
    
    const displayList = computed(() => {
      return largeList.value.slice(0, 10)
    })
    
    return {
      largeList,
      displayList
    }
  }
}
```

## 11. 错误处理规范

### 11.1 组件错误处理

- 使用errorCaptured钩子捕获子组件错误
- 设置全局错误处理机制
- 提供友好的错误提示

```javascript
// 推荐
export default {
  errorCaptured(error, component, info) {
    console.error('组件错误:', error)
    console.error('错误组件:', component)
    console.error('错误信息:', info)
    
    // 显示用户友好的错误提示
    this.showErrorMessage('组件加载失败，请刷新页面重试')
    
    // 返回false阻止错误继续向上传播
    return false
  }
}
```

### 11.2 异步错误处理

- 使用try-catch处理异步操作
- 提供错误边界组件
- 记录错误日志

```javascript
// 推荐
export default {
  methods: {
    async handleAsyncOperation() {
      try {
        await this.fetchData()
        await this.processData()
      } catch (error) {
        console.error('异步操作失败:', error)
        this.handleError(error)
      }
    },
    
    handleError(error) {
      // 统一的错误处理逻辑
      if (error.code === 'NETWORK_ERROR') {
        this.showNetworkError()
      } else {
        this.showGenericError()
      }
    }
  }
}
```

## 12. 测试规范

### 12.1 组件测试

- 为复杂组件编写单元测试
- 测试组件的props、事件和状态
- 使用Vue Test Utils进行组件测试

```javascript
// 推荐
import { mount } from '@vue/test-utils'
import UserProfile from '@/components/UserProfile.vue'

describe('UserProfile', () => {
  it('正确渲染用户信息', () => {
    const wrapper = mount(UserProfile, {
      props: {
        user: {
          name: '张三',
          age: 25
        }
      }
    })
    
    expect(wrapper.text()).toContain('张三')
    expect(wrapper.text()).toContain('25岁')
  })
  
  it('触发用户选择事件', async () => {
    const wrapper = mount(UserProfile, {
      props: {
        user: { id: 1, name: '张三' }
      }
    })
    
    await wrapper.find('button').trigger('click')
    
    expect(wrapper.emitted('user-selected')).toBeTruthy()
    expect(wrapper.emitted('user-selected')[0]).toEqual([{ id: 1, name: '张三' }])
  })
})
```

## 13. 代码组织规范

### 13.1 文件结构

```
src/
├── components/          # 公共组件
│   ├── common/         # 通用组件
│   ├── business/       # 业务组件
│   └── layout/         # 布局组件
├── views/              # 页面组件
│   ├── user/          # 用户相关页面
│   ├── product/       # 产品相关页面
│   └── ...
├── router/             # 路由配置
├── store/              # 状态管理
│   ├── modules/       # 状态模块
│   └── index.js       # 主store文件
├── api/                # API接口
├── utils/              # 工具函数
├── assets/             # 静态资源
├── styles/             # 全局样式
└── main.js            # 入口文件
```

### 13.2 导入顺序

- 先导入Vue相关库
- 再导入第三方库
- 然后导入内部模块
- 最后导入相对路径的模块

```javascript
// 推荐
import { ref, computed } from 'vue'
import { useStore } from 'vuex'
import axios from 'axios'

import { formatDate } from '@/utils/date'
import { userApi } from '@/api/user'
import UserAvatar from '@/components/UserAvatar.vue'

// 本地导入
import localConfig from './config'
import UserProfile from './UserProfile.vue'
```

这个Vue规范涵盖了Vue开发的各个方面，包括组件设计、数据管理、事件处理、性能优化等，可以帮助团队编写高质量的Vue代码。

# 分支管理规范 (308)

## 适用场景

- 本地化大项目（各城市定制项目）从 `master_paas` 切出后，决定分支与 tag 策略时适用。

## 规范

### 1. 无修改场景

若本地化项目直接基于 `master_paas` 切出，且未做任何业务代码修改：

- 不另建开发分支与生产分支
- 直接基于该分支切 `midend` tag 出来

### 2. 有修改场景 ❤️

若对象项目存在本地化业务修改，必须切对应的开发分支、测试分支与生产分支：

- 生产分支命名：`master_<项目拼音>`
- 开发分支命名：`master_<项目拼音>_dev`
- 测试分支命名：`master_<项目拼音>_test`
- 示例（南宁项目）：
  - 生产分支：`master_nanning`
  - 开发分支：`master_nanning_dev`
  - 测试分支：`master_nanning_test`

### 3. 分支隔离 ❤️

不同项目严禁共用分支。每个项目必须使用各自的分支命名空间，不得复用其他项目的分支。

- 反例：南宁项目使用 `jianfa` 项目的分支（如 `master_jianfa` / `master_jianfa_dev` / `master_jianfa_test`）
- 正例：南宁项目使用 `master_nanning` / `master_nanning_dev` / `master_nanning_test`

## 强制规则总结

1. 无修改 → 直接切 `midend` tag，不建分支
2. 有修改 → 必须切三套分支：生产 / 开发 / 测试
3. 不同项目 → 严禁共用分支，必须用各自项目拼音命名空间

# 前端架构基线 (306)

## 规则来源

本规范的主源在 `@../docs/architecture/frontend-architecture.md`，此处仅为 joycode 规则入口。
若 `@` 引用未生效，请直接读取项目根 `docs/architecture/frontend-architecture.md` 文件内容。

## 适用场景

- AI 生成 / 改动 `src/` 下任何代码前，先读主源确认是否触碰分层边界
- 生成 `views/<domain>/*.vue`、`apis/<domain>/*`、`components/*`、`composables/*` 时按本规范落点
- 新增业务域、新增 remote 模块、新增 shared 依赖时按本规范走评审

## 文件命名规范

- 目录名和文件名统一使用 **camelCase（小驼峰）**，禁止使用横杠（kebab-case）连接
- 示例：`src/apis/useChannel/index.ts`、`src/views/channel/putIn/List.vue`、`src/utils/constant/pagination.ts`
- Vue 组件文件使用 **PascalCase（大驼峰）**：`List.vue`、`Edit.vue`、`DetailDrawer.vue`
- 类型文件、常量文件等使用小驼峰：`types.ts`、`constants.ts`

## 核心约束速查

### 目录分层（§2）

- 全局层依赖单向（外层 → 内层），反向依赖必须显式反转接口
- 业务域 `views/<domain>/` 自治，域内 `components/` / `composables/` / `store.ts` / `types.ts` 只被本域 `*.vue` 引用，**禁止跨域 import**
- **业务域不再设 `api.ts`**：页面 / 组件 / 组合式函数 / 域内 store 一律直接调用全局 `src/apis/<domain>/index.ts`
- 域内 `store.ts` 不进 `src/store/modules/`，不做持久化

### 接口层边界（§2.3 + §6.3）

- `defHttp` 来自 `remoteApp/JDHttp`，**仅在 `src/apis/index.ts` 内包装使用**
- 所有业务接口统一放在 `src/apis/<domain>/index.ts`，业务模块通过此路径调用，**禁止**在 views / components / 域内 store 直接 import `defHttp` 或 `src/apis/index.ts`
- `src/apis/<domain>/index.ts` 是业务域的唯一接口出口，承担响应解包、UI 入参 → API 入参转换、DTO 转换三件事
- 跨域共享类型放 `src/types/<domain>.ts`，域内私有类型放 `src/views/<domain>/types.ts`（可 re-export 全局类型保持 import 路径稳定）

### 路由（§4）

- 路由基于文件系统自动生成（`unplugin-vue-router`），`routesFolder` 指向 `src/views`
- 每个 `.vue` 页面通过 `definePage()` 宏声明 `name` / `path` / `meta`，**无需 import**
- `name` 必填且全局唯一，`meta.title` 必填
- **不再**使用 `src/router/routes/modules/*.ts` + `import.meta.glob` 手写模式

### 状态（§3）

- 状态库 Pinia，优先 setup store
- 服务端数据**不强制放 store**——跨视图共享或跨组件协同时才进 store
- 持久化字段集中在全局 `preference` / `user` 模块，**业务域本地 store 不做持久化**

### 领域知识（§11）

- 承接业务需求 → 先读 `docs/knowledge/README.md` 定位业务域 → 读对应 `prd.md`
- 业务域未沉淀 PRD 时主动提示用户先补全，不直接进入编码
- 改动业务域前先读 `design.md` / `api-contract.md`，确认不破坏已有契约

## 边界规则速查表

| 层             | 可依赖                                                                  | 禁止依赖                           |
| -------------- | ----------------------------------------------------------------------- | ---------------------------------- |
| `views/*.vue`  | 域内私有 + 全局 components / composables / apis / store / types / utils | 跨域 import、直接 import `defHttp` |
| `components`   | types / composables / utils                                             | apis / store / router / views      |
| `composables`  | apis / store / types / utils                                            | views / components                 |
| `apis/<domain>` | `src/apis/index.ts` (request) / types                                  | store / views / components         |
| `apis/index.ts` | `remoteApp/JDHttp` (defHttp) / types                                   | store / views / components         |
| `store`        | apis / types / utils                                                    | views / components / router        |
| `utils`        | types                                                                   | 任何业务层                         |

业务域层：

| 域内                    | 可依赖                                      | 禁止依赖                            |
| ----------------------- | ------------------------------------------- | ----------------------------------- |
| `views/<d>/*.vue`       | 域内私有 + 全局层                           | 其他域 `views/<d2>/*`               |
| `views/<d>/components`  | 域内 types / composables                    | 域内 store、全局 apis / store       |
| `views/<d>/composables` | 域内 types、全局 apis / store / types       | 域外任何                            |
| `views/<d>/store.ts`    | 全局 `src/apis/<d>`、域内 types             | 全局 store 之外的域、持久化         |

完整规则、设计原则、变更约束见主源文件 `docs/architecture/frontend-architecture.md`。

# 前端团队开发规范 (309)

> 本规范旨在提高代码质量和开发效率，建立统一的开发标准和实践。
>
> ❤️ 表示强制遵守的规范，其余为建议性规范。

## 1. 命名规范

### 变量命名 ❤️

- 使用驼峰命名法：`let userInfo = {}`，`const orderId = 123`
- 尽量避免缩写：使用完整的描述性命名，`let buttonSubmit` 比 `btnSub` 更清晰
- 布尔值应以 `is`, `has`, `can`, `should` 开头，如：`isValid`, `hasError`
- 常量使用全大写下划线分隔命名（力求语义表达完整清楚，不嫌名字长）：`const API_ENDPOINT = "https://a"`
- 数组命名：名词+List, 名词+s, 如：`userList`

### 函数命名 ❤️

- 使用动词短语或（动词 或者 动词+名词 形式）：`getUserInfo()`, `fetchData()`, `validateForm()`
- 常用动词参考文档底部「命名规范常用动词参考」

### 组件命名 ❤️

- Vue 和 React 组件名使用大驼峰命名法：`UserProfile`, `OrderList`

### 文件命名 ❤️

- 全部采用小写方式，以中划线分隔：`user-profile.vue`，`order-list.js`
- 每个文件只包含一个组件或一个功能模块，避免混杂多个功能

### 命名严谨性（可读性）❤️

- 代码中的命名严禁使用拼音与英文混合的方式，更不允许直接使用中文的方式（除特殊含义命名：如shuidi,jingdong)
- 杜绝完全不规范的缩写，避免望文不知义

### 避免魔法数字

```javascript
// 魔法数字
if (state === 1 || state === 2) {
  // ...
} else if (state === 3) {
  // ...
}

// 魔法数字改用常量映射
const UNPUBLISHED = 1;
const PUBLISHED = 2;
const DELETED = 3;

if (state === UNPUBLISHED || state === PUBLISHED) {
  // ...
} else if (state === DELETED) {
  // ...
}
```

## 2. HTML规范

### 基本规范

- 缩进：缩进使用 2 个空格（一个 tab）
- 分块注释：在每一个组件模块，加上一对 HTML 注释
- 优先使用语义化标签：`<header></header>` `<footer></footer>`
- 引号：统一使用双引号(`" "`) 而不是单引号(`' '`)

## 3. CSS规范

### 命名 ❤️

- 使用有意义的类名，避免过于抽象的命名

### 选择器 ❤️

- CSS 选择器中避免使用标签名
- 使用直接子选择器

```css
/* 不推荐 */
.content .title {
   font-size: 2rem;
}

/* 推荐 */
.content > .title {
   font-size: 2rem;
}
```

### 属性简写

- 尽量使用缩写属性

```css
/* 不推荐 */
border-top-style: none; 
font-family: palatino, georgia, serif; 
font-size: 100%; 
line-height: 1.6; 
padding-bottom: 2em; 
padding-left: 1em;
padding-right: 1em; 
padding-top: 0;

/* 推荐 */
border-top: 0; 
font: 100%/1.6 palatino, georgia, serif; 
padding: 0 1em 2em;
```

- 省略 0 后面的单位

```css
/* 不推荐 */
div {
   padding-bottom: 0px; 
   margin: 0em;
}

/* 推荐 */
div {
   padding-bottom: 0; 
   margin: 0; 
}
```

- 尽量避免使用 ID 选择器及全局标签选择器防止污染全局样式

### LESS 规范 ❤️

- 将公共 less 文件放置在同一全局文件夹
- 顺序组织
  1. @import
  2. 变量声明
  3. 样式声明
- 避免嵌套层级过多

## 4. 取值规范 ❤️

### 默认值

- 函数参数中为参数提供默认值：`function fetchData(url = "/default-url") {}`
- 避免直接使用 undefined，使用 null 或适当的默认值作为占位符

### 对象解构

- 使用对象解构来获取对象中的值：`const { name, age } = user`
- 函数多个传参使用对象传参，解构取值

```javascript
// 行参封装成对象，对象函数内部解构（防止漏穿顺序错误导致的问题）
const getMyInfo = (options) => {
  const { name, age, gender, address, phone, email } = options;
  // ...
}

getMyInfo({
  name: '张三',
  age: 18,
  gender: '男',
  address: '北京',
  phone: '123456789',
  email: '123456789@qq.com'
})
```

### 空值处理

- 对可选链操作：`user?.profile?.avatar`

```javascript
// 深层对象
if (
  store.getters &&
  store.getters.userInfo &&
  store.getters.userInfo.menus
) {}

// 可以使用可选链进行优化
if (store?.getters?.userInfo?.menus) {}
```

- 使用空值合并操作符：`const value = input ?? "default"`
- 空函数判断

```javascript
// 优化前
props.onChange && props.onChange(e)

// 支持ES11
props?.onChange?.(e)

// 不支持ES11的老项目
const NOOP = () => {}
const { onChange = NOOP } = props
onChange(e)
```

## 5. 错误捕获规范 ❤️

### try-catch

- 对于所有异步请求使用 try-catch 捕获错误，确保错误不会被忽略

```javascript
try {
  const response = await fetchData();
} catch (error) {
  console.error("Error fetching data:", error);
}
```

### JSON 解析

```javascript
const jsonData = '{"name": "John", "age": 30}';

try {
  const user = JSON.parse(jsonData); // 正确的 JSON 解析
  console.log(user.name); // "John"
} catch (error) {
  console.error("Invalid JSON:", error); // 捕获 JSON 解析失败
}
```

### DOM 操作

```javascript
try {
  const element = document.getElementById("non-existent-id");
  element.innerText = "Hello"; // 如果 element 为空，则会抛出异常
} catch (error) {
  console.error("Failed to manipulate DOM:", error);
}
```

### 正则表达式

```javascript
const userInput = "(test";

try {
  const regex = new RegExp(userInput); // 捕获不正确的正则表达式
  const result = regex.test("test");
  console.log(result); // true or false
} catch (error) {
  console.error("Invalid regular expression:", error);
}
```

### 第三方库调用

```javascript
try {
  const result = thirdPartyLibrary.doSomething();
} catch (error) {
  console.error("Error in third-party library:", error);
  alert("操作失败，请稍后重试");
}
```

### 浏览器 API 错误捕获

```javascript
// 在用户拒绝授权或操作不当兼容性等问题
try {
  navigator.geolocation.getCurrentPosition((position) => {
    console.log(position.coords);
  });
} catch (error) {
  console.error("Geolocation error:", error);
}
```

### Promise 错误处理

- 必须处理所有 Promise 的 catch，不要忽略潜在错误

```javascript
fetchData().then(response => {
  // success
}).catch(error => {
  console.error("Error:", error); // 记录promise异常日志
});
```

### 全局错误处理

- 在 Vue 和 React 中设置全局错误处理机制，以便捕获组件树中框架级的错误（结合监控捕获上传日志）

```javascript
// 使用 Vue.config.errorHandler 全局捕获错误
Vue.config.errorHandler = function (err, vm, info) {
  console.error('Error in component: ', vm);
  console.error('Error info: ', info);
  console.error('Error message: ', err.message);
};

// React错误边界
class ErrorBoundary extends React.Component { 
  componentDidCatch(error, errorInfo) {
    // 可以在此处记录错误日志或进行其他处理
    console.error("Caught an error:", error, errorInfo);
  } 
}
export default ErrorBoundary;
```

## 6. Vue 规范

- 编码基础参考官方风格指南：https://v2.cn.vuejs.org/v2/style-guide/

### 组件结构

- 组件名使用大驼峰命名，且 name 字段应与文件名保持一致
- 组件名应该始终是多个单词组成（大于等于 2），避免与 HTML 元素相冲突。如：`UserAvatar`
- 组件文件名为小写字母加中划线格式: `my-component.vue`

### Prop 定义

- 避免直接修改 props，应通过 data 创建本地副本再修改
- 必须使用 camelCase 驼峰命名
- 必须指定类型
- 必须加上注释，表明其含义
- 必须加上 required 或者 default，两者二选其一

```javascript
props: {
  // 用户级别，用于显示皇冠个数
  userLevel：{
    type: String,
    required: true
  }
}
```

### 生命周期函数

- 按顺序排列生命周期函数：created -> mounted -> updated -> destroyed

### 样式规范

- 使用作用域样式 `<style scoped>`，避免全局样式污染

### 模板

- 避免使用内联样式、内联事件，模板应简洁明了
- v-for必须绑定key，不涉及删除添加的list可以使用`:key="index"` ❤️
- 组件的 data 必须是一个函数
- 如果组件特性元素较多，应该主动换行

```html
<MyComponent 
  foo="a" 
  bar="b" 
  baz="c"
  foo="a" 
  bar="b" 
  baz="c"
/>
 
<!-- 反例 -->
<MyComponent foo="a" bar="b" baz="c" foo="a" bar="b" baz="c" foo="a" bar="b" baz="c" baz="c"/>
```

### v-show 与 v-if 选择

- 如果运行时，需要非常频繁地切换，使用 v-show；如果在运行时，条件很少改变，使用 v-if

### script 标签内部结构顺序

- components > props > data > computed > watch > filter > 钩子函数（钩子函数按其执行顺序） > methods

### router 中的命名规范

- name 命名规范采用KebabCase命名规范且和component组件名保持一致（因为要保持keep-alive特性，keep-alive按照component的name进行缓存，所以两者必须高度保持一致）
- path、childrenPoints 命名规范采用kebab-case命名规范（尽量vue文件的目录结构保持一致，方便找到对应文件）

```javascript
{
  path: '/file',
  name: 'File',
  component: Main,
  meta: {
    title: '文件服务',
    icon: 'ios-cloud-upload'
  },
  children: [
    {
      path: '/file/file-list',
      name: 'FileList',
      component: () => import('@/views/file/file-list.vue')
    },
  ]
}
```

### 注意

- vue中尽量不要手动操作 DOM
- 尽量使用 vue 的数据驱动更新 DOM，尽量（不到万不得已）不要手动操作 DOM，包括：增删改 dom 元素、以及更改样式、添加事件等

## 7. React 规范

### 基础规范

- 函数式组件优先：React 组件应优先使用函数组件，结合 React Hooks 管理状态
- for循环加 key索引 ❤️

### 组件复用性

- 保持组件职责单一，避免组件过大。提取复用逻辑为自定义 Hooks

### JSX 书写规范

- JSX 代码中每个标签属性必须换行书写

```jsx
<Component
  prop1="value1"
  prop2="value2"
/>
```

## 8. JavaScript 规范

### ES6+ 特性

- 应优先使用 ES6+ 语法，如 const, let, 箭头函数, 模板字符串, 解构赋值，避免使用 var
- 箭头函数：优先使用箭头函数，特别是在回调函数和事件处理程序中，避免 this 指向问题

### 代码复杂度

- 条件判断和循环最多三层
- 慎用 console.log

## 9. 提交代码规范

- 小步提交：每次提交应专注于一个小的功能或修复，避免过大的提交
- 规范的 commit 信息 ❤️
- 每次提交详细说明提交内容：【项目】项目端+页面+功能说明；（如：【水滴信用】水滴小程序 详情页 底部广告隐藏）
- 避免大规模合并：在提交之前，请确保与主分支进行 rebase，避免复杂的合并冲突

## 10. 注释规范

### 函数注释

- 使用 JSDoc 标准注释函数

```javascript
/**
 * 获取用户数据
 * @param {string} userId 用户ID
 * @returns {Object} 用户数据
 */
const getUserData = (userId) => { ... };
```

### 代码注释原则

- 重要逻辑段落注释：在复杂逻辑或边界处理的地方加上注释，以提高代码可读性
- 避免显而易见的注释：如 `let x = 1; // 将 x 设置为 1` 这样的注释不必要

## 11. 逻辑判断规范

### 比较运算符

- 避免使用双等号 ==：应始终使用严格等于 === 来进行比较（避免隐式转换产生的异常）

### 条件判断简洁化

- 尽量避免使用复杂的嵌套条件语句，必要时使用早返回减少嵌套层次（"异常逻辑前置，正常逻辑后置"）

```javascript
// 不推荐
if (isValid) {
  if(data){
    // 逻辑    
  }
}

// 推荐
if (!data) return;
if (!isValid) return;
// 逻辑 
```

```javascript
// 判断逻辑不要嵌套太深
function checkStatus() {
  if (isLogin()) {
    if (isVip()) {
      if (isDoubleCheck()) {
        done();
      } else {
        throw new Error('不要重复点击');
      }
    } else {
      throw new Error('不是会员');
    }
  } else {
    throw new Error('未登录');
  }
}

// 将判断逻辑的异常逻辑提前，将正常逻辑后置
function checkStatus() {
  if (!isLogin()) {
    throw new Error('未登录');
  }

  if (!isVip()) {
    throw new Error('不是会员');
  }

  if (!isDoubleCheck()) {
    throw new Error('不要重复点击');
  }

  done();
}
```

### 三元运算符使用

- 对于简单的条件判断可以使用三元运算符，但应避免嵌套三元运算符

### 复杂判断逻辑处理

- 复杂判断逻辑抽离成单独函数

```javascript
// 复杂判断逻辑
function checkGameStatus() {
  if (remaining === 0 ||
    (remaining === 1 && remainingPlayers === 1) ||
    remainingPlayers === 0) {
      quitGame()
  }
}

// 复杂判断逻辑抽离成单独函数，更方便阅读
function isGameOver() {
  return (
    remaining === 0 ||
    (remaining === 1 && remainingPlayers === 1) ||
    remainingPlayers === 0
  );
}

function checkGameStatus() {
  if (isGameOver()) {
    quitGame();
  }
}
```

- 分支逻辑优化

```javascript
// if else
const statusMap = (status) => {
  if(status === 'success') return 'SuccessFully'
  else if (status === 'fail') return 'failed'
  else if (status === 'danger') return 'dangerous'
  else if (status === 'info') return 'information'
  else if (status === 'text') return 'texts'
  else return status
}

// 使用映射进行优化，代替分支逻辑
const STATUS_MAP = {
  'success': 'Successfull',
  'fail': 'failed',
  'warn': 'warning',
  'danger': 'dangerous',
  'info': 'information',
  'text': 'texts'
}
return STATUS_MAP[status] ?? status
```

## 12. 自检工具

- Lint 工具：项目必须配置 ESLint，确保代码风格统一并避免潜在的错误，开发工具配置代码检测插件
- 单元测试：比较复杂重要的逻辑模块，编写 Jest 或 Mocha 等工具的单元测试，确保主要逻辑和组件的稳定性
- AI工具自动codeReview：codeGeex, 豆包插件，或者GPT代码段落codeReview（实测GPT效果更好）；还有一款专业的codeReview工具：CodeRabbit

## 13. 性能优化规范

### 图片优化

- 图片资源使用合适的尺寸与格式：一般使用2倍ui图尺寸即可 ❤️
- 图片懒加载：确保非首屏图片采用懒加载（`<img loading="lazy">`），减少初始加载体积

### CSS 优化

- 避免使用无效的 CSS 规则，减少层级过深的选择器

### 减少重绘与重排

- 尽量减少 DOM 操作和样式修改，缓存 DOM 元素减少查询，避免频繁触发重绘（repaint）或重排（reflow）
- 脱离文档流进行大量的dom操作：通过 display: none 先移出文档流

```javascript
const list = document.getElementById('list');
list.style.display = 'none';  // 先隐藏列表，避免多次重排

for (let i = 0; i < 100; i++) {
  const li = document.createElement('li');
  li.textContent = `Item ${i}`;
  list.appendChild(li);
}

list.style.display = '';  // 批量操作完成后再显示
```

### 节流与防抖

- 对于频繁触发的用户操作（如输入、滚动、点击），使用节流（throttle）和防抖（debounce）技术，避免性能瓶颈

## 附录：命名规范常用动词参考

- add / update / delete / detail / get 
- get 获取/set 设置
- add 增加/remove 删除
- create 创建/destory 销毁
- start 启动/stop 停止
- open 打开/close 关闭
- read 读取/write 写入
- load 载入/save 保存
- begin 开始/end 结束
- backup 备份/restore 恢复
- import 导入/export 导出
- split 分割/merge 合并
- inject 注入/extract 提取
- attach 附着/detach 脱离
- bind 绑定/separate 分离
- view 查看/browse 浏览
- edit 编辑/modify 修改
- select 选取/mark 标记
- copy 复制/paste 粘贴
- undo 撤销/redo 重做
- insert 插入/delete 移除
- add 加入/append 添加
- clean 清理/clear 清除
- index 索引/sort 排序
- find 查找/search 搜索
- increase 增加/decrease 减少
- play 播放/pause 暂停
- launch 启动/run 运行
- compile 编译/execute 执行
- debug 调试/trace 跟踪
- observe 观察/listen 监听
- build 构建/publish 发布
- input 输入/output 输出
- encode 编码/decode 解码
- encrypt 加密/decrypt 解密
- compress 压缩/decompress 解压缩
- pack 打包/unpack 解包
- parse 解析/emit 生成
- connect 连接/disconnect 断开
- send 发送/receive 接收
- download 下载/upload 上传
- refresh 刷新/synchronize 同步
- update 更新/revert 复原
- lock 锁定/unlock 解锁
- check out 签出/check in 签入
- submit 提交/commit 交付
- push 推/pull 拉
- expand 展开/collapse 折叠
- enter 进入/exit 退出
- abort 放弃/quit 离开
- obsolete 废弃/depreciate 废旧

- collect 收集/aggregate 聚集

# 菜单架构 (307)

## 规则来源

本规范的主源在 `@../docs/architecture/menu-architecture.md`，此处仅为 joycode 规则入口。
若 `@` 引用未生效，请直接读取项目根 `docs/architecture/menu-architecture.md` 文件内容。

## 适用场景

- AI 新增 `src/views/<domain>/*.vue` 页面时，确认 `definePage` 字段（`name` + `meta.title`，无需 `menuVisible` / `menuIcon`）
- AI 改动 `src/utils/mp-layout.ts` 或 `src/store/modules/user.ts` 菜单相关逻辑时
- AI 接入 / 关闭 mp-layout 外壳、调整 `appId` / `menu-identify` 时
- AI 评估是否需要新增 `meta.menuVisible` 等菜单字段时（当前模式 `[不实现]`，需走 §7 迁移路径）

## 核心约束速查

### 菜单外壳外包

- 菜单 UI 由 mp-layout Web Component 渲染，**禁止**新建 `src/components/layout/` 自渲染菜单
- 菜单结构 100% 后端下发，**禁止**前端配置写死
- mp-layout 是 Web Component，只能用 `<mp-layout>` 标签消费，**禁止** import 其内部模块

### definePage 字段

- 必填：`name`（全局唯一）、`meta.title`
- 可选：`meta.layout = false`（关闭 mp-layout 外壳，用于登录页 / 空白页）
- **`[不实现]`**：`menuVisible` / `menuIcon` / `menuOrder` / `hidden`（mp-layout 模式下不影响菜单展示，声明属无效代码）

### 事件契约

- `submenu-click` { url } → `src/utils/mp-layout.ts` 监听 → 匹配 `router.getRoutes()` → `router.push`
- `menu-loaded` { menuList } → `userStore.setMenu`
- 事件名与 detail 字段固定，监听器统一在 `src/utils/mp-layout.ts` 注册，**禁止**散落到组件
- 事件流向单向（mp-layout → Vue），Vue 不主动 dispatch

### 状态

- 菜单状态只进 `userStore`（`appId` / `menuList`），不散落到业务域 store
- `menuList` 不做持久化，每次进入应用由 mp-layout 重新下发

### 与架构基线 §4 的差异

- 架构基线 §4.2 的 `menuVisible` / `menuIcon` / `menuOrder` / `hidden` 在 mp-layout 模式下**`[不实现]`**
- 架构基线 §4.4 动态路由 `routes-dynamic` **`[不实现]`**（mp-layout 已承担动态菜单，本仓库不再 `addRoute`）
- 架构基线 §4.2 `meta.layout` 实际类型为 `false`（关闭外壳），非 `string`

## 关键文件

- `index.html` — mp-layout 脚本注入
- `src/App.vue` — `<mp-layout :app-id>` 包裹 `<RouterView>`，`withLayout` 由 `meta.layout !== false` 控制
- `src/utils/mp-layout.ts` — `submenu-click` / `menu-loaded` 事件监听与路由跳转
- `src/store/modules/user.ts` — `appId` / `menuList` 状态
- `src/env.d.ts` — mp-layout Web Component 类型声明 + `RouteMeta` 扩展

完整规则、迁移路径、AI 使用规则、差异表见主源文件 `docs/architecture/menu-architecture.md`。
菜单相关冲突时以本文档 / 主源为准，架构基线 §4 仅管路由生成方式。

# 领域知识索引 (311)

## 规则来源

本规范的主源在 `@../docs/knowledge/README.md`，此处仅为 joycode 规则入口。
若 `@` 引用未生效，请直接读取项目根 `docs/knowledge/README.md` 文件内容。

## 适用场景

- AI 承接业务需求时，先读主源索引定位业务域
- 改动 `views/<domain>/` 下的业务代码前，先读对应业务域的 `prd.md`
- 业务域未沉淀 PRD 时，主动提示用户先补全，不直接进入编码

## 索引定位规则

1. 业务域文件夹名与 `src/views/<domain>/` 同构对应。
2. 每个业务域目录下文档类型固定：`prd.md`（必备）/ `design.md` / `api-contract.md` / `glossary.md`。
3. 跨域共享知识放 `docs/knowledge/_shared/`。

## 核心约束速查

- 承接需求 → 读 `docs/knowledge/README.md` → 找到业务域 → 读 `<domain>/prd.md`
- 业务域不存在或 PRD 缺失 → 提示用户先沉淀，不编码
- 改动业务域 → 先读 `design.md` / `api-contract.md`，确认不破坏已有契约
- 完成需求 → 主动建议用户沉淀或更新 knowledge 文档，同步更新索引

完整规则与沉淀状态见主源文件，详见架构基线 `@../docs/architecture/frontend-architecture.md` §11。

---

## 文档

### 前端模板规范仓库，包括mf中提供组件的skill, 前端代码规范以及整体布局的软约束（上下文包：`company/mc-front-template`）

文档根：`~/.teamstudio/environments/env_6fc7549db88cb66df7d28855/packages/company-mc-front-template--71eb54577a72/docs/`

- `architecture/ai-code-conventions.md`：AI 生成代码规范：表格与表单
- `architecture/frontend-architecture.md`：前端架构设计
- `architecture/menu-architecture.md`：菜单架构说明


## Skills

以下 Skills 已安装，可通过对应 slash command 调用：

- `layout-skill`：快速接入布局系统的指南，支持Vue.js和.NET项目集成mp-layout组件，提供完整的工程化配置和路由集成方案。
- `mf-cropper-integration`：MF 图片裁剪组件接入指南
- `mf-enum-integration`：MF 枚举接入指南
- `mf-project-selector`：MF 组织架构选择器接入指南
- `mf-richtext-integration`：MF 富文本编辑器接入指南
- `vue-form-page`：Vue 表单页生成指南
- `vue-table-form-page`：Vue 表格 + 表单列表页生成指南

## TeamStudio 托管上下文

本区块及 `~/.teamstudio/environments/env_6fc7549db88cb66df7d28855/` 由 `ctx` 生成，是上下文投影而非权威源，请勿直接修改。

需要了解 TeamStudio 和 `ctx` 相关的上下文规则、文档、Skills 的同步、缓存、来源、更新或托管机制，或排查相关问题时，读取 `~/.teamstudio/AGENT_GUIDE.md`。

仅按当前任务读取描述匹配的文档；读取后，必须遵守其中在当前任务适用范围内明确声明的规范和约束。
<!-- teamstudio:end -->
