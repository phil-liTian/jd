# 文章模块（views/article）接口调用清单

> 本文档沉淀 `views/article` 目录下各业务页面调用的后端接口清单。每个接口独立成段，便于 Dify 切片检索。

## 模块概览
文章模块共 4 个页面：
- `index/` 文章+分类首页：展示商场文章分类与分类下文章列表，支持分页加载
- `classify_index/` 分类文章列表页：展示指定分类下的文章列表，支持分页加载
- `classify_detail/` 文章详情页：展示文章详情、点赞、评论列表、回复与写评论入口
- `commentlist/` 评论详情页：展示单条评论与其回复列表，支持点赞、回复、写评论
- `comment/` 写评论页：独立的评论提交页，支持文字与图片上传前校验

5 个页面均调用后端接口。无辅助工具文件。

## API 根路径约定
- `ApiRootUrl_Content` → `{domain}api/content/`，文章与评论主域名，用于文章列表、文章详情、点赞、评论增删查、回复列表
- `ApiRootUrl_LiteApp` → `{domain}a/liteapp/api/`，轻应用域名，用于微信内容安全检测（`SecCheck/MsgSecCheck`）

---

## Category/GetList
- **调用文件**：`views/article/index/index.js`
- **调用方法**：`getCategoryList`
- **所属模块**：文章+分类首页
- **触发时机**：`onLoad` 调用 `getData`，分类未加载完成时调用；`onReachBottom` 上拉加载更多时调用
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `pid`(string, 父分类ID，从页面参数 pid 获取)
  - `pi`(int, 当前页码，从 1 开始递增)
  - `ps`(int, 每页数量，默认 20)
- **关键字段**：`l`、`l.p`、`l.ps`、`cam`、`isdt`、`n`
- **业务用途**：分页查询文章分类列表。根据 `cam`（卡片展示模式）处理分类封面图（大图 684x347 或小图 88x88），`cam=2或3` 时按两列分组。返回数量小于 `ps` 时标记分类加载完成，并继续加载文章列表。失败时降级直接调用 `getArticleList`。

---

## article/GetList
- **调用文件**：`views/article/index/index.js`、`views/article/classify_index/index.js`
- **调用方法**：`getArticleList`
- **所属模块**：文章+分类首页、分类文章列表页
- **触发时机**：`index.js` 在分类加载完成或 `getCategoryList` 失败时调用；`classify_index.js` 在 `onLoad` 与 `onReachBottom` 上拉加载时调用
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `cid`(string, 分类ID，从页面参数 cid 获取)
  - `scid`(string, 二级分类ID，从页面参数 scid 获取)
  - `pi`(int, 当前页码，从 1 开始递增)
  - `ps`(int, 每页数量，默认 20)
  - `showArt`(string, 是否展示文章标识，仅 `classify_index.js` 传)
- **关键字段**：`l`、`l.p`、`l.ps`、`l.pm`、`c`、`c.com`、`c.t`、`c.p`
- **业务用途**：分页查询指定分类下的文章列表。根据 `c.com`（列表展示模式）处理文章封面图（大图 684x347、小图 150x150 或三图 330x205）。`classify_index.js` 额外处理分类头部 banner 图（`c.p` 750x380）。返回数量小于 `ps` 时标记加载完成，无数据时显示「以上为全部」。

---

## article/getdetail
- **调用文件**：`views/article/classify_detail/index.js`
- **调用方法**：`getDetail`
- **所属模块**：文章详情页
- **触发时机**：`onLoad` 页面加载时调用
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `id`(string, 文章ID，从页面参数 id 获取)
  - `ir`(int, 固定 1，标记为阅读请求)
  - `ispreview`(string, 是否预览模式，从页面参数 ispreview 获取)
- **关键字段**：`iol`、`olu`、`p`、`sp`、`c`、`isndb`、`ec`、`lc`、`likeCur`、`st`、`t`
- **业务用途**：获取文章详情。若 `iol=true` 直接重定向到 `olu` 外链；处理封面图（`p` 750x480、`sp` 300x240），将富文本 `c` 赋值给 `html` 用于渲染；非草稿文章时根据 Cookie 判断是否可点赞（`likeCur`），若 `ec=true` 则加载评论列表。分享时使用 `st`（分享标题）与 `sp`（分享封面）。

---

## article/like
- **调用文件**：`views/article/classify_detail/index.js`
- **调用方法**：`like`
- **所属模块**：文章详情页
- **触发时机**：用户点击文章点赞按钮且当前未点赞（`likeCur != "cur"`）时调用
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `id`(string, 文章ID)
- **关键字段**：无（仅判断 `m` 状态码）
- **业务用途**：文章点赞。成功后点赞数 `lc` 加 1，标记 `likeCur="cur"`，并写入 Cookie `{id}_AT_{uid}=1` 防止重复点赞。

---

## comment/GetCommentList
- **调用文件**：`views/article/classify_detail/index.js`
- **调用方法**：`getCommentList`
- **所属模块**：文章详情页
- **触发时机**：`getDetail` 返回 `ec=true` 时调用；`onShow` 检测到 `isComment=true`（写评论页返回）时重新调用；`onReachBottom` 上拉加载更多时调用
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `aid`(string, 文章ID)
  - `pi`(int, 当前页码)
  - `ps`(int, 每页数量，默认 10)
- **关键字段**：`ID`、`Avatar`、`PhotoList`、`CreateTime`、`LikeCount`、`RevertCount`、`likeClass`
- **业务用途**：分页查询文章评论列表。处理评论头像（默认头像、HTTP 协议处理、85x85 缩略图）、评论图片（88x88 缩略图与原图 `PhotoListBig`）、回复时间格式化（刚刚/N分钟前/N小时前/N天前/N个月前/N年前）、点赞高亮 class（基于 Cookie `{id}_CO_{uid}`）。返回数量小于 `ps` 时标记加载完成。

---

## comment/GetRevertList
- **调用文件**：`views/article/classify_detail/index.js`、`views/article/commentlist/index.js`
- **调用方法**：`getRevertList`
- **所属模块**：文章详情页、评论详情页
- **触发时机**：`classify_detail.js` 在 `sendReply` 提交回复成功且回复数小于 2 时调用；`commentlist.js` 在 `getDetail` 成功后、`sendReply` 成功后、`onShow` 检测到 `isComment=true`、`onReachBottom` 上拉加载时调用
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `aid`(string, 文章ID)
  - `pid`(string, 父评论ID)
  - `pi`(int, 当前页码，`classify_detail.js` 固定 1，`commentlist.js` 从 1 递增)
  - `ps`(int, 每页数量，`classify_detail.js` 默认 10，`commentlist.js` 默认 30)
- **关键字段**：评论回复列表数据
- **业务用途**：查询某条评论的回复列表。`classify_detail.js` 用于在文章详情页展开单条评论的回复（回复数从 ≥2 增加时刷新）；`commentlist.js` 用于评论详情页主回复列表的分页加载。

---

## comment/like
- **调用文件**：`views/article/classify_detail/index.js`、`views/article/commentlist/index.js`
- **调用方法**：`commentLike`
- **所属模块**：文章详情页、评论详情页
- **触发时机**：用户点击评论点赞按钮且当前未点赞（`likeClass != "Siconv2-assist"`）时调用；`commentlist.js` 额外要求已登录
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `aid`(string, 文章ID)
  - `id`(string, 评论ID)
- **关键字段**：无（仅判断 `m` 状态码）
- **业务用途**：评论点赞。成功后点赞数 `LikeCount` 加 1，标记 `likeClass="Siconv2-assist"`，并写入 Cookie `{id}_CO_{uid}=1` 防止重复点赞。`commentlist.js` 未登录时跳转授权页。

---

## comment/AddComment
- **调用文件**：`views/article/classify_detail/index.js`、`views/article/commentlist/index.js`、`views/article/comment/detail.js`
- **调用方法**：`sendReply`（`classify_detail.js`、`commentlist.js`）、`sendComment`（`comment/detail.js`）
- **所属模块**：文章详情页、评论详情页、写评论页
- **触发时机**：`classify_detail.js` 与 `commentlist.js` 在回复弹窗中输入文字后点击发送；`comment/detail.js` 在写评论页点击提交且 `msgSecCheck` 通过后调用
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `c`(string, 评论内容)
  - `pl`(array, 图片列表，`classify_detail.js` 与 `commentlist.js` 传空数组，`comment/detail.js` 传 `Photo` 数组)
  - `aid`(string, 文章ID)
  - `pid`(string, 父评论ID，0 表示顶级评论)
  - `tn`(string, 回复目标用户昵称，空字符串表示无定向回复)
- **关键字段**：`m`（业务状态码）
- **业务用途**：提交评论或回复。`classify_detail.js` 成功后若父评论回复数 ≥2 则本地累加，否则调用 `GetRevertList` 刷新；`commentlist.js` 成功后重置分页并重新拉取回复列表；`comment/detail.js` 成功后通知上一页 `isComment=true` 并 `navigateBack` 返回文章详情页。

---

## SecCheck/MsgSecCheck
- **调用文件**：`views/article/classify_detail/index.js`、`views/article/comment/detail.js`
- **调用方法**：`msgSecCheck`
- **所属模块**：文章详情页、写评论页
- **触发时机**：`classify_detail.js` 在回复弹窗中点击发送后调用；`comment/detail.js` 在点击提交按钮后、提交评论前调用，并防重复提交（`processing` 标志）
- **请求参数**：
  - `MallID`(string, 商场ID)
  - `MsgContent`(string, 待检测的评论内容)
- **关键字段**：`m`（业务状态码，1 表示通过）
- **业务用途**：调用微信内容安全接口检测评论内容是否违规。`m=1` 时继续调用 `AddComment` 提交评论；检测失败时 `classify_detail.js` 关闭回复弹窗，`comment/detail.js` 关闭弹窗并返回上一页。

---

## comment/GetCommentDetail
- **调用文件**：`views/article/commentlist/index.js`
- **调用方法**：`getDetail`
- **所属模块**：评论详情页
- **触发时机**：`onLoad` 页面加载时调用
- **请求参数**：
  - `mallid`(string, 商场ID)
  - `id`(string, 评论ID，从页面参数 id 获取)
  - `aid`(string, 文章ID，从页面参数 aid 获取)
- **关键字段**：`ID`、`Avatar`、`PhotoList`、`CreateTime`、`LikeCount`、`likeClass`
- **业务用途**：获取单条评论详情。处理头像（默认头像、HTTP 协议处理、85x85 缩略图）、评论图片（88x88 缩略图与原图 `PhotoListBig`）、回复时间格式化、点赞高亮 class。成功后继续加载回复列表 `getRevertList`。

---

## 辅助文件说明
- 文章模块无独立辅助工具文件，所有工具方法（`revertTime`、`canLikeComment`、`canLikeArticle`、`getUid`、`sliceArray`、`splitArr`）均散落在各页面内。
- 通用工具 `common`、`master`、`api` 来自 `utils/` 目录，不属于本模块。

---

## 接口汇总表
| 序号 | 接口路径 | 模块 | 调用文件 |
|------|---------|------|---------|
| 1 | Category/GetList | 文章+分类首页 | index/index.js |
| 2 | article/GetList | 文章+分类首页、分类文章列表 | index/index.js、classify_index/index.js |
| 3 | article/getdetail | 文章详情 | classify_detail/index.js |
| 4 | article/like | 文章详情 | classify_detail/index.js |
| 5 | comment/GetCommentList | 文章详情 | classify_detail/index.js |
| 6 | comment/GetRevertList | 文章详情、评论详情 | classify_detail/index.js、commentlist/index.js |
| 7 | comment/like | 文章详情、评论详情 | classify_detail/index.js、commentlist/index.js |
| 8 | comment/AddComment | 文章详情、评论详情、写评论 | classify_detail/index.js、commentlist/index.js、comment/detail.js |
| 9 | SecCheck/MsgSecCheck | 文章详情、写评论 | classify_detail/index.js、comment/detail.js |
| 10 | comment/GetCommentDetail | 评论详情 | commentlist/index.js |

---

## 关键业务流程串联
### 流程1：文章浏览
1. 用户进入 `index` 页面，`onLoad` 触发 `getData`，先调用 `Category/GetList` 拉取分类列表
2. 分类加载完成后调用 `article/GetList` 拉取该分类下文章列表
3. 用户上拉触底，分类或文章列表分页加载，直至返回数量小于 `ps` 标记完成
4. 用户点击分类项跳转 `classify_index` 页面，`onLoad` 调用 `article/GetList` 拉取指定分类文章
5. 用户点击文章项跳转 `classify_detail` 页面，`onLoad` 调用 `article/getdetail` 拉取文章详情
6. 文章详情 `ec=true` 时调用 `comment/GetCommentList` 拉取评论列表

### 流程2：文章点赞
1. 用户在文章详情页点击点赞按钮，校验 `likeCur != "cur"` 与 Cookie
2. 调用 `article/like`，成功后 `lc` 累加、`likeCur="cur"`、写入 Cookie

### 流程3：评论点赞
1. 用户在文章详情页或评论详情页点击评论点赞按钮，校验 `likeClass` 与 Cookie
2. 调用 `comment/like`，成功后 `LikeCount` 累加、`likeClass="Siconv2-assist"`、写入 Cookie

### 流程4：写评论与回复
1. 用户在文章详情页或评论详情页点击写评论，跳转 `comment/detail` 写评论页（顶级评论）或弹出回复输入框（回复）
2. 用户输入文字（≥5 字）并点击提交，先调用 `SecCheck/MsgSecCheck` 检测内容安全
3. 检测通过后调用 `comment/AddComment` 提交评论，`pid=0` 为顶级评论，`pid>0` 为回复
4. 提交成功后：写评论页 `navigateBack` 返回并通知上一页 `isComment=true`；回复弹窗关闭并刷新回复列表
5. 上一页 `onShow` 检测到 `isComment=true` 重新拉取评论或回复列表

### 流程5：评论详情查看
1. 用户在文章详情页点击「查看更多」跳转 `commentlist` 页面
2. `onLoad` 调用 `comment/GetCommentDetail` 拉取评论详情
3. 详情加载成功后调用 `comment/GetRevertList` 拉取回复列表
4. 用户上拉触底分页加载回复，直至返回数量小于 `ps`
