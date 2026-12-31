# vite-plugin-jd-qiankun

Vite plugin for Qiankun micro-frontend framework.

## 重要说明

**插件主函数 (`qiankun`) 只能在 Node.js 环境中使用**，作为 Vite 构建过程的一部分。它不能在浏览器环境中直接运行。

**但是，helpers 模块中的函数 (`renderWithQiankun`, `qiankunWindow` 等) 是可以在浏览器环境中使用的**，它们只使用浏览器环境的 API。

## 安装

```bash
npm install vite-plugin-jd-qiankun
```

## 使用方法

### 在 Vite 配置中使用（Node.js 环境）

```typescript
// vite.config.ts
import { defineConfig } from "vite";
import qiankun from "vite-plugin-jd-qiankun";

export default defineConfig({
  plugins: [qiankun("your-app-name")],
});
```

### 在浏览器中使用 Qiankun 生命周期函数

如果你需要在浏览器环境中使用 Qiankun 生命周期函数，请从 helpers 模块导入：

```typescript
// 浏览器环境代码
import { renderWithQiankun, qiankunWindow } from "vite-plugin-jd-qiankun";

// 在浏览器中使用
renderWithQiankun({
  bootstrap: () => console.log("bootstrap"),
  mount: (props) => console.log("mount", props),
  unmount: (props) => console.log("unmount", props),
  update: (props) => console.log("update", props),
});
```

## 错误处理

如果你在浏览器环境中尝试直接使用插件主函数，将会收到明确的错误信息：

```
Error: vite-plugin-jd-qiankun is a Vite plugin and should only be used in Node.js environment (Vite build/development server). It cannot be used directly in browser environments. If you need to use Qiankun lifecycle functions in browser, import them from './helpers' instead.
```

## 环境要求

- Node.js 14+
- Vite 4+
- 浏览器环境只能使用 helpers 模块中的函数

## 许可证

ISC
