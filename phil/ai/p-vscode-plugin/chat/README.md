# P-Chat

一个带有可视化聊天界面的 VSCode 扩展插件。

## 功能特性

- 🎨 简洁美观的聊天界面
- 💬 实时发送和接收消息
- 🔄 自动保存聊天状态
- ⌨️ 支持 Enter 快捷发送消息
- 📱 响应式设计，适配不同窗口大小

## 安装方法

### 方法一：通过 VSIX 文件安装（推荐）

1. 安装依赖并打包：
   ```bash
   npm install
   npm run package
   ```

2. 安装生成的 `.vsix` 文件：
   ```bash
   code --install-extension p-chat-*.vsix
   ```

3. 重新加载 VSCode 窗口

### 方法二：开发模式运行

1. 克隆或下载本项目
2. 安装依赖：
   ```bash
   npm install
   ```

3. 按 `F5` 启动 VSCode 扩展开发主机

## 使用说明

1. **打开聊天面板**
   - 按 `Ctrl+Shift+P`（Windows/Linux）或 `Cmd+Shift+P`（Mac）打开命令面板
   - 输入 `P-Chat: Open Panel` 并选择该命令
   - 聊天面板会在编辑器区域打开

2. **发送消息**
   - 在输入框中输入消息
   - 点击 "Send" 按钮，或按 `Enter` 键发送

3. **查看回复**
   - 插件会简单回复 "You said: [你发送的消息]"
   - 当前版本为演示版本，不包含真实的 AI 对话功能

## 开发指南

### 项目结构

```
p-chat/
├── src/
│   ├── extension.ts      # 扩展入口文件
│   └── ChatPanel.ts      # 聊天面板逻辑
├── package.json          # 扩展配置文件
├── tsconfig.json         # TypeScript 配置
└── README.md             # 项目说明
```

### 开发命令

```bash
# 安装依赖
npm install

# 编译 TypeScript 代码
npm run compile

# 监听文件变化并自动编译
npm run watch

# 打包成 .vsix 文件
npm run package
```

### 扩展开发

1. 在 `src/extension.ts` 中注册扩展命令
2. 在 `src/ChatPanel.ts` 中实现聊天面板逻辑
3. 运行 `npm run watch` 启动自动编译
4. 按 `F5` 启动扩展开发主机进行调试

## 发布到 VSCode Marketplace

1. 访问 [VS Code Marketplace](https://marketplace.visualstudio.com/manage) 创建发布者账号
2. 在 `package.json` 中更新 `publisher` 字段为你的发布者名称
3. 运行 `npm run package` 生成 `.vsix` 文件
4. 访问 [VS Code Marketplace](https://marketplace.visualstudio.com/manage) 上传并发布

**注意**：首次发布前请确保已设置正确的 `repository` 和 `publisher` 信息。

## 系统要求

- VSCode 版本 >= 1.85.0
- Node.js >= 18.0.0

## License

MIT License

## 贡献

欢迎提交 Issue 和 Pull Request！
