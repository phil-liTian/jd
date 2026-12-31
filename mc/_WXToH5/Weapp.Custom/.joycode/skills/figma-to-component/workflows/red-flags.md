# Figma 转组件 - 踩坑实录

实际流程中遇到的问题与规避方法。遇到报错或异常时先查这里。

## 1. Figma API 返回 404（文件不可访问）

**现象**：`/v1/files/{fileKey}` 或 `/nodes` 返回 `{"status":404,"err":"Not found"}`，但 token 本身有效（`/v1/me` 返回 200）。

**根因**：token 对应的 Figma 账号没有该文件的访问权限。文件是别人私有/团队文件，未分享给当前账号。figma-developer-mcp 用的是同一个 `FIGMA_API_KEY`，所以 MCP 工具同样会 404。

**解决**（任选其一）：
- 在 Figma 文件里 Share → 邀请 token 账号（至少 Viewer），或设为「Anyone with the link can view」。邀请可能需几分钟生效且需对方接受。
- 让用户提供一个对该文件有权限的 Personal Access Token，覆盖 `FIGMA_API_KEY` 走脚本 API 模式。
- 让用户把文件复制一份（Copy to your drafts），副本归当前账号所有，用副本的 fileKey。

**验证**：先 `curl -H "X-Figma-Token: xxx" https://api.figma.com/v1/me` 确认 token 有效，再 curl 文件端点确认权限。

## 2. figma-cache.js 误入 stdin 空模式 → 中转文件 nodes 为空

**现象**：脚本输出 `从 stdin 读取 Figma 数据...`，保存的 JSON 只有几百字节，`nodes: {}`、`designWidth: 390`（默认值）。

**根因**：脚本优先判断 `!process.stdin.isTTY`，在 Claude Code 的 Bash 工具里 stdin 不是 TTY（被当作管道），于是进入 stdin 模式读到一个空流，生成空缓存——即便你本意是用 API 模式（传了 `FIGMA_TOKEN`）。

**解决**：用文件中转，绕开 stdin 检测的歧义：
```bash
# 1. curl 先写到临时文件（-o，不进上下文）
curl -s -H "X-Figma-Token: $FIGMA_TOKEN" \
  -o /tmp/figma.json \
  "https://api.figma.com/v1/files/{fileKey}/nodes?ids={nodeId}&depth=8"
# 2. 脚本从文件读 stdin
node .joycode/skills/figma-to-component/figma-cache.js \
  "custom/{项目}/temp/figma-{name}-{nodeId}.json" \
  "{fileKey}" "{nodeId}" "{name}" < /tmp/figma.json
```
脚本只回显摘要（文件大小、设计宽度、rpx 系数），大 JSON 不进对话上下文。

## 3. `curl | node figma-cache.js` 管道被 hook 干扰

**现象**：`curl -s ... | node figma-cache.js ...` 的 Bash 输出里出现 `FAILED: curl {大段JSON}`，且输出体积极大（400KB+ 进入上下文）。

**根因**：Claude Code 的 hook（RTK 代理 / 安全检查）会拦截 `curl` 管道，把响应体回显到 stdout，导致大 JSON 灌进上下文、且脚本没正确消费 stdin。

**解决**：不要用 `curl | node` 管道。用方式 2 的 `curl -o /tmp/x.json` 写文件 + `node ... < /tmp/x.json` 重定向。

## 4. SECTION / CANVAS 根节点的 designWidth 提取错误

**现象**：缓存文件 `globalVars.designWidth` 是 1966 之类的大数，`rpxScale` 0.38，与用户说的「1px=2rpx（375 宽）」不符。

**根因**：`figma-cache.js` 用根节点 `absoluteRenderBounds.width` 算设计宽度。当拉取的根是 SECTION/CANVAS（整页/跨多页的分区）时，其跨度远大于单屏设计宽度（如 1966 = 多页并排）。

**解决**：拉取后核对摘要里的设计宽度，与目标设计宽度（常见 375 / 390 / 750）比对；不符则用小脚本原地修正：
```bash
node -e '
const fs=require("fs"),p="path/to/cache.json"
const j=JSON.parse(fs.readFileSync(p,"utf8"))
j.globalVars.designWidth=375
j.componentConfig.rpxScale=2
fs.writeFileSync(p,JSON.stringify(j,null,2))'
```
更稳妥：从根节点下某个单屏 FRAME 子节点的 `absoluteRenderBounds.width`（如 375）读设计宽度，而不是根节点本身。

## 5. 1px = N rpx 的换算要用户确认

设计稿宽度 ≠ 750 时，`rpx = px * 750 / designWidth`。常见：375 宽 → 1px=2rpx；390 宽 → 1px≈1.923rpx。**不要默认 390**，从根节点子 FRAME 的实际宽度判断，并向用户确认「1px=?rpx」。

## 6. SECTION 节点是一整页 mockup，不是单个组件

**现象**：拉取 SECTION「首页新卡片」得到 1.25MB 数据，里面混了服务图标网格、banner、底部导航、商品卡、活动卡、Tab bar 等一整页内容。

**根因**：Figma 节点是按页面分区组织的，一个 SECTION 可能含多个不相关组件的设计。

**解决**：
- 先用遍历脚本输出**紧凑节点树**（名称/类型/尺寸/文字/颜色/圆角）到 txt，再读分析，不要把 1MB+ 的 JSON 直接 Read 进上下文。
- 树见 `workflows/node-tree-extract.md`（按需创建）。
- 与用户确认本次要对齐 SECTION 里的哪一块（Tab 栏？卡片？整体？），再动手改组件。

## 7. Figma 卡片字段与配置中心字段对不齐

**现象**：Figma 活动卡有「日期 + 标题 + tag」三个文本，但配置中心该卡片 schema 只有 `Title` / `SubTitle` 两个字段。

**解决**：字段不够时，走 `config-driven-component` skill 给 schema 增字段（如 `Tag`、`DateIcon`），更新 init 脚本并重跑同步到配置中心，再在组件里映射。详见 [config-driven-component/workflows/red-flags.md](../../config-driven-component/workflows/red-flags.md)。

## 8. mc-image 的 width/height 属性不能控制尺寸

**现象**：`<mc-image width="324" height="246">` 里 width 不是 mc-image 的 property（被忽略），height 传的是无单位数字（`height:246` 非法 CSS，被忽略）。

**根因**：mc-image 只声明了 `height`(String, 作内联 style)、`borderRadius`，没有 `width`。尺寸实际由外层 CSS 控制。

**解决**：用 CSS 设 `mc-image { width/height }`；`mode="aspectFill"` 控制裁剪。`formatImgUrl(url, w, h, mode, quality)` 的 w/h 是服务端取图尺寸（按卡片 rpx 尺寸传，如 480/704）。

## 9. swiper 原生组件裁切 box-shadow

**现象**：给 swiper 内卡片设 `box-shadow` 看不到阴影。

**根因**：`swiper` 是小程序原生组件，内部自带 `overflow:hidden`，CSS `overflow:visible` 覆盖不了；阴影超出 swiper 边界即被裁。

**解决**（任选）：
- 把 `.section-swiper` 高度设为「卡片高度 + 上下阴影扩散量」（如卡片 704rpx + 2×40rpx = 784rpx），卡片在 swiper-item 内居中，阴影落在 swiper 未裁切区内。
- 或直接不要 box-shadow，改用卡片自身的 `border` / 背景描边。

横向阴影还会被 swiper-item 的左右 `padding` 裁：padding 16rpx 只给左右 16rpx，32rpx 扩散会被裁一半。要完整横向阴影需 padding ≥ 32rpx（但会加大卡片间距）。
