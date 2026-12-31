# langchain-examples

此文件夹包含如何使用 LangChain 的示例。

## 运行示例

通常您想要执行的操作。

首先，构建 langchain。从仓库根目录运行：

```sh
pnpm install
pnpm build
```

大多数示例需要 API 密钥。运行 `cp .env.example .env`，然后使用您的 API 密钥编辑 `.env`。

然后从 `examples/` 目录运行：

`pnpm run start <示例路径>`

例如：

`pnpm run start ./src/prompts/few_shot.ts`

## 使用编译后的 JS 运行示例

您不需要这样做，但如果想使用编译后的 JS 运行示例，可以这样做：

`pnpm run start:dist <示例路径>`

例如：

`pnpm run start:dist ./dist/prompts/few_shot.js`
