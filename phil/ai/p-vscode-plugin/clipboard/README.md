# Clipboard History VSCode Extension

一个简单的 VSCode 插件，用于显示和管理剪切板历史记录，支持快捷键快速选择。

## 功能

- 📋 自动跟踪剪切板历史
- ⌨️ 快捷键快速访问历史记录 (Ctrl/Cmd+Shift+V)
- 🔍 在 QuickPick 界面中搜索历史记录
- 💾 可选的持久化存储
- ⚙️ 可配置历史记录最大数量

## 快捷键

- `Ctrl/Cmd+Shift+V` - 打开剪切板历史选择器

## 配置项

- `clipboardHistory.maxHistorySize` - 最大历史记录数量（默认：50）
- `clipboardHistory.saveHistory` - 是否保存历史记录到磁盘（默认：true）
- `clipboardHistory.duplicateHandling` - 处理重复内容的方式（ignore/replace/allow）

## 使用方法

1. 安装扩展
2. 使用快捷键 `Ctrl+Shift+V` (Windows/Linux) 或 `Cmd+Shift+V` (Mac) 打开历史记录
3. 输入文本搜索历史记录
4. 选择需要的内容插入到当前编辑器

## 开发

### 编译

```bash
npm run compile
```

### 调试

按 `F5` 启动扩展开发主机

## 打包

### 基本打包

```bash
npm run package
```

这会生成 `clipboard-history-x.x.x.vsix` 文件

### 带版本升级的打包

```bash
# 修订版本号 (0.0.1 -> 0.0.2)
npm run package:patch

# 次要版本号 (0.0.1 -> 0.1.0)
npm run package:minor

# 主要版本号 (0.0.1 -> 1.0.0)
npm run package:major
```

### 安装 VSIX 文件

在 VSCode 中：

1. 打开扩展面板 (Ctrl+Shift+X)
2. 点击右上角 `...` 菜单
3. 选择 "Install from VSIX..."
4. 选择生成的 `.vsix` 文件

或使用命令行：

```bash
code --install-extension clipboard-history-0.0.1.vsix
```

### 发布到市场

1. 注册 [Visual Studio Marketplace](https://marketplace.visualstudio.com/) 账号
2. 修改 `package.json` 中的 `publisher` 字段为你的发布者名称
3. 运行：

```bash
npx @vscode/vsce publish
```

## 注意事项

- 首次发布前需要在 `package.json` 中设置正确的 `publisher` 和 `repository` 字段
- 确保已创建 LICENSE 文件
- 发布命令会自动创建新版本并上传到市场
