# JSON Formatter VS Code Extension

一个带有可视化界面的VS Code插件，用于格式化和美化JSON数据。

## 功能

- 在VS Code中打开一个可视化面板
- JSON格式化（美化）功能
- JSON压缩（Minify）功能
- 错误检测和提示
- 剪贴板操作（粘贴/复制）
- 清空输入功能
- 美观的渐变背景和毛玻璃效果
- 响应式布局，支持不同屏幕尺寸

## 安装依赖

```bash
npm install
```

## 编译

```bash
npm run compile
```

## 打包

```bash
npm run package
```

将生成 `hello-world-extension-0.0.1.vsix` 文件。

## 安装VSIX

1. 在VS Code中按 `Cmd+Shift+P`（Mac）或 `Ctrl+Shift+P`（Windows/Linux）
2. 输入 `Install from VSIX...`
3. 选择生成的 `.vsix` 文件
4. 重启VS Code后即可使用

## 调试运行

1. 在VS Code中打开项目
2. 按 `F5` 启动扩展开发主机
3. 在新窗口中打开命令面板（`Cmd+Shift+P` 或 `Ctrl+Shift+P`）
4. 输入并执行 `JSON Formatter` 命令
5. 右侧将打开一个可视化面板，输入JSON后点击Format按钮进行格式化

## 使用方法

1. 打开JSON Formatter面板
2. 在左侧输入框中粘贴或输入JSON数据
3. 点击 "Format" 按钮格式化JSON，或点击 "Minify" 按钮压缩JSON
4. 格式化后的JSON会显示在右侧输出框
5. 点击 "Copy" 按钮复制格式化后的JSON到剪贴板
6. 如果需要清空，点击输入框上方的 "Clear" 按钮

## 项目结构

```
├── src/
│   ├── extension.ts           # 插件主入口
│   └── HelloWorldPanel.ts     # Webview面板管理器
├── out/                       # 编译输出目录
├── package.json               # 插件配置文件
└── tsconfig.json             # TypeScript配置文件
```

## 特性

- 使用Webview创建可视化界面
- TypeScript类型安全
- 单例模式管理面板实例
- 安全的CSP（Content Security Policy）配置
- 响应式布局和美观的UI设计
- 完整的JSON格式化和压缩功能
- 错误处理和用户友好的提示信息
