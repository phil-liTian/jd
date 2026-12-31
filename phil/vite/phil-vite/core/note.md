NOTE

### pnpm create 会自动下载对应的 create-xxx 包并执行它来设置项目结构

### import.meta.url 获取当前执行代码的路径

### process.cwd() 返回的是用户运行这个 create-vite 命令时的当前目录路径

### process.env.npm_config_user_agent 获取 npm 信息

### fs.readdirSync(templateDir); 读取当前文件夹中的文件

### fs.copyFileSync(src, dest);

同步复制文件 这是一个阻塞操作，会等待复制完成后才继续执行后续代码 如果目标文件已存在，它会被覆盖

### fs.statSync(src)

包含文件/目录的详细信息（大小、创建时间、修改时间等）

### fs.mkdirSync(destDir, { recursive: true });

创建文件夹, recursive 递归创建

### process.stdin.isTTY - 这是一个 Node.js 属性，用于检测当前是否在终端（TTY）环境中运行

#### 如果是在终端中运行（如命令行），isTTY 为 true，使用交互式模式

#### 如果是在非终端环境（如 CI/CD 管道、脚本重定向等），isTTY 为 false，使用非交互式模式

### vite

```json
{
  "bin": {
    "pvite": "bin/pvite.js"
  }
}
```

将包中的脚本或可执行文件注册为命令行命令，方便用户通过终端直接调用，无需手动指定脚本路径。这是开发命令行工具（CLI）的关键配置。

escape-html
是一个简单但非常实用的 npm 包，它的核心功能是将 HTML 字符串中的特殊字符转义为对应的 HTML 实体。这是防止 XSS (跨站脚本攻击) 的关键手段之一，也是在网页上安全地显示用户生成内容（UGC）的基础。
使用原则: 凡是来自用户输入、外部 API、数据库等不可信来源的文本，在插入到 HTML 文档之前，都应该进行转义处理。

#### 核心实现流程

启动服务器: createServer 创建一个开发服务器 -> 在 cli 中调用 listen 方法 启动服务器(使用 node 的核心模块 http) -> 注册中间件(htmlFallbackMiddleware、 indexHtmlMiddlewares(默认读取 index.html 文件))

hmr: 核心思路 使用 ws 进行通讯, chokidar 监听文件发生变化, 一旦发生变化通过 ws 发送信息.在客户端 使用@vite/client 注入 js, 接收 ws 的信息, 接收到 full-reload 的信息时, 执行 location.reload() 实现热更新。

ViteDevServer 中 environments 起到什么作用呢？
记录不同执行环境的对象。environment 机制实现了多环境并行开发的能力，让同一个 Vite 实例可以同时处理浏览器端代码、服务端代码甚至更多自定义环境，实现了高效的开发体验。
client 环境：浏览器端代码执行环境
ssr 环境：服务端渲染代码执行环境
自定义环境：用户可定义的额外环境

模块管理

1. moduleGraph: 跟踪模块间的依赖关系
2. fetchModule(): 获取和转换模块
3. transformRequest(): 转换请求 URL 对应的模块
4. reloadModule(): 热更新特定模块
   构建优化
5. depsOptimizer: 依赖优化器，用于预构建和优化 npm 包
6. warmupRequest(): 预加载和缓存模块
   热模块替换(HMR)
7. hot: 热更新通道，支持 WebSocket 通信
8. invalidateModule(): 使模块失效并触发更新
   插件系统
9. pluginContainer: 插件容器，运行各种 Vite 插件

那么如何实现个别 js 发生变化，针对性的实现热更新呢？

hmr 写入@vite/client 流程
注册插件 indexHtml -> 内部调用 createDevHtmlTransformFn 返回 server.transformIndexHtml() -> 内部定义 transformHooks (其中 devHtmlHook 返回@vite/client 脚本) 然后调用 applyHtmlTransforms 生成带之前 script 标签的 html 文件

客户端代码读取@vite/client 流程
转化的核心中间件 transformMiddleware -> 通过 environments 上面的 transformRequest 方法 转换请求的结果, 将@vite/client 的 js 请求转换成获取 dist/client/client.mjs 文件。然后返回对应的 js 文件, 设置返回 header `

```js
const alias: Record<string, string | undefined> = {
  js: "text/javascript",
  css: "text/css",
  html: "text/html",
  json: "application/json",
};

res.setHeader("Content-Type", alias[type] || type);
```

使用 rollup 插件 `@rollup/plugin-alias` 结合 `clientAlias` 常量实现 @vite/client 和 @vite/env 与本地环境的映射 给地址前面添加@fs
然后使用 vite:resove 插件 格式化 @fs 开头的文件
! 重写 PluginContext 上的方法
