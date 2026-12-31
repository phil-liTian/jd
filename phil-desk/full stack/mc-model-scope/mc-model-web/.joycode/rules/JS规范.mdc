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