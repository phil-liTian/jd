# 评论模块（views/comment）接口调用清单

> 本文档沉淀 `views/comment` 目录下各业务页面调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。

## 模块概览
评论模块共 2 个页面：
- `list/` 评论列表页：展示某商铺下的评论列表，支持分页加载与写评论入口
- `add/` 写评论页：独立的评论提交页，支持文字与多图上传，提交前进行内容安全检测

2 个页面均调用后端接口。无辅助工具文件。

## API 根路径约定
- `ApiRootUrl_Home` → `{domain}api/home/`，评论主域名，用于评论列表查询与评论提交
- `ApiRootUrl_LiteApp` → `{domain}a/liteapp/api/`，轻应用域名，用于微信内容安全检测（`SecCheck/MsgSecCheck`）

---

## Comment/GetList
- **调用文件**：`views/comment/list/list.js`
- **调用方法**：`commentList`
- **所属模块**：评论列表页
- **触发时机**：`onShow` 页面显示时首次调用；`loadMore` 上拉触底加载更多时调用（`isMore=true`）
- **请求参数**：
  - `RID`(string, 商铺ID，从页面参数 rid 获取)
  - `MallID`(string, 商场ID)
  - `CommentType`(int, 固定 1，评论类型)
  - `pageIndex`(int, 当前页码，从 1 开始递增)
  - `pageSize`(int, 每页数量，固定 10)
- **关键字段**：`List`、`IsComment`、`UserAvatar`、`CommentTime`、`ReplyContent`、`Photo`、`UserName`、`Content`
- **业务用途**：分页查询商铺评论列表。处理评论头像（空值默认头像、100x100 缩略图）、评论时间格式化（`dateSlotFromat`）、回复内容空值兜底、评论图片分割与格式化（`formatImgUrl`）。拼接写评论跳转 URL `a/home/{mid}/Comment/Add?rid={sid}`。`isMore=false` 时清空原数据，`isMore=true` 时累加到列表末尾。返回 `IsComment` 控制底部「写评论」按钮是否展示。

---

## SecCheck/MsgSecCheck
- **调用文件**：`views/comment/add/add.js`
- **调用方法**：`msgSecCheck`
- **所属模块**：写评论页
- **触发时机**：用户点击「提交评论」按钮，`sendData` 校验内容长度 ≥5 字后调用，并防重复提交（`processing` 标志）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `MsgContent`(string, 待检测的评论内容)
- **关键字段**：`m`（业务状态码，1 表示通过）
- **业务用途**：调用微信内容安全接口检测评论内容是否违规。`m=1` 时继续调用 `comment/PostComment` 提交评论；检测失败时关闭提交状态并 `navigateBack` 返回上一页。

---

## comment/PostComment
- **调用文件**：`views/comment/add/add.js`
- **调用方法**：`sendComment`
- **所属模块**：写评论页
- **触发时机**：`msgSecCheck` 检测通过（`m=1`）后调用，使用 `common.throttle` 节流防重复
- **请求参数**：
  - `RID`(string, 商铺ID，从页面参数 rid 获取)
  - `MallID`(string, 商场ID)
  - `Content`(string, 评论文字内容)
  - `Photo`(string, 评论图片路径，多图逗号分隔)
- **关键字段**：`m`（业务状态码，1 表示成功）
- **业务用途**：提交评论。成功后关闭提交状态，若当前页为第一页则 `redirectTo` 跳转至商铺详情页，否则 `navigateBack` 返回评论列表页。失败时 toast 提示错误信息并关闭提交状态。

---

## 辅助文件说明
- 评论模块无独立辅助工具文件。
- 通用工具 `common`、`master`、`api` 来自 `utils/` 目录，不属于本模块。
- `add.js` 中的 `uploadStatus` 方法用于响应 `mc-uploadImg` 组件上传图片事件与 textarea 输入事件，更新 `Photo` 与 `msg` 数据，无后端接口调用。
- `list.js` 中的 `initScollHeight` 方法用于计算 scroll-view 滚动高度，无后端接口调用。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
|------|---------|------|---------|
| 1 | Comment/GetList | 评论列表 | list/list.js |
| 2 | SecCheck/MsgSecCheck | 写评论 | add/add.js |
| 3 | comment/PostComment | 写评论 | add/add.js |

---

## 关键业务流程串联
### 流程1：评论列表浏览
1. 用户进入 `list` 评论列表页，`onShow` 设置 `_sid`、重置 `pageIndex=1`，调用 `Comment/GetList` 拉取第一页
2. 接口返回后处理头像、时间、图片，`isMore=false` 时清空原数据写入新列表
3. 用户上拉触底触发 `loadMore`，递增 `pageIndex` 后再次调用 `Comment/GetList`，`isMore=true` 累加到列表末尾
4. 返回 `IsComment=true` 时底部展示「写评论」按钮，点击跳转 `add` 写评论页

### 流程2：写评论提交
1. 用户在 `add` 写评论页输入文字（≥5 字）并通过 `mc-uploadImg` 组件上传图片
2. 点击「提交评论」按钮触发 `sendData`，校验内容长度后调用 `msgSecCheck`
3. `msgSecCheck` 先调用 `SecCheck/MsgSecCheck` 进行内容安全检测
4. 检测通过（`m=1`）后调用 `sendComment`，提交 `comment/PostComment`
5. 提交成功（`m=1`）后：若当前页栈深度为 1 则 `redirectTo` 跳转商铺详情页，否则 `navigateBack` 返回评论列表页
6. 评论列表页 `onShow` 重新触发，重置分页并拉取最新评论列表
