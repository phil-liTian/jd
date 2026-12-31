# Pi Mono Repo - 包概览

所有包采用锁步版本管理（当前版本：`0.75.4`）。

## @earendil-works/pi-ai (`packages/ai`)

统一的多供应商 LLM API。将 25+ 个供应商（OpenAI、Anthropic、Google、Mistral、Bedrock、xAI、Groq 等）抽象到单一的 `stream()`/`complete()` 接口背后。功能：

- 自动模型发现与供应商配置
- 基于 TypeBox schema 验证的工具调用
- 流式（文本、思考、工具调用增量）和非流式模式
- 跨供应商切换（对话中切换模型，思考块自动转换）
- Token/费用追踪、上下文序列化、图片输入/输出
- 订阅制供应商的 OAuth 支持（Anthropic Claude Pro、OpenAI Codex、GitHub Copilot）
- 用于确定性测试的 Faux Provider
- 浏览器兼容（需显式传入 API key）

## @earendil-works/pi-agent-core (`packages/agent`)

基于 `pi-ai` 构建的有状态 Agent 运行时。提供 `Agent` 类：

- 事件驱动架构（`agent_start/end`、`turn_start/end`、`message_start/update/end`、`tool_execution_*`）
- 工具执行（并行或串行），支持预检（`beforeToolCall`）和后处理（`afterToolCall`）钩子
- Steering（工具执行期间中断）和 Follow-up（完成后排队）消息队列
- 通过声明合并支持自定义消息类型
- 上下文转换管道（`transformContext` -> `convertToLlm` -> LLM）
- 浏览器端应用的代理支持
- 底层 `agentLoop()`/`agentLoopContinue()` 用于不使用 `Agent` 类的直接控制

## @earendil-works/pi-coding-agent (`packages/coding-agent`)

交互式终端编程 Agent CLI。面向用户的主产品，以 `pi` 命令发布。功能：

- 四种模式：交互式 TUI、print/JSON、RPC（stdin/stdout）、SDK 嵌入
- 内置工具：`read`、`write`、`edit`、`bash`、`grep`、`find`、`ls`
- 基于 JSONL 树结构的会话管理，支持分支（`/tree`）、分叉（`/fork`）、克隆（`/clone`）
- 长会话的自动和手动上下文压缩
- 可扩展性：TypeScript 扩展、技能（Agent Skills 标准）、提示模板、主题
- Pi 包：通过 npm 或 git 安装/分享扩展（`pi install npm:...` / `pi install git:...`）
- 多行编辑器，支持 `@` 文件引用、Tab 路径补全、图片粘贴
- OAuth 登录（`/login`）用于订阅制供应商
- 通过 `~/.pi/agent/models.json` 或扩展自定义供应商/模型

## @earendil-works/pi-tui (`packages/tui`)

驱动编程 Agent 界面的终端 UI 框架。功能：

- 差分渲染（三种策略）配合同步输出（CSI 2026）实现无闪烁更新
- 基于组件：`Text`、`TruncatedText`、`Input`、`Editor`、`Markdown`、`Loader`、`SelectList`、`SettingsList`、`Spacer`、`Image`、`Box`、`Container`
- 用于对话框/菜单的覆盖层系统，支持锚点定位
- 内联图片渲染（Kitty 和 iTerm2 图形协议）
- 自动补全（斜杠命令 + 文件路径）
- IME 支持（中日韩输入法）通过 `Focusable` 接口
- 按键检测，支持 Kitty 键盘协议
- ANSI 感知文本工具：`visibleWidth()`、`truncateToWidth()`、`wrapTextWithAnsi()`
- `ProcessTerminal` 用于真实终端，`VirtualTerminal`（xterm headless）用于测试

## 依赖关系图

```
pi-tui（独立）
  |
  v
pi-ai（独立）
  |
  v
pi-agent-core（依赖 pi-ai）
  |
  v
pi-coding-agent（依赖 pi-agent-core、pi-ai、pi-tui）
```
