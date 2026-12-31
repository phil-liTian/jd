# Red Flags — 常见错误

遇到以下情况立即停下：

## 🚫 错误1: 创建 app.json 或 project.config.json

```
❌ custom/myProject/app.json
❌ custom/myProject/project.config.json
✅ 这两个文件由构建系统管理，禁止在 custom/ 下创建
```

**为什么：** 重复创建导致冲突和构建失败。

---

## 🚫 错误2: 不读取 .env.local 就开始操作

```js
❌ const projectPath = 'custom/myProject/'
✅ const { MALL } = fs.readJsonSync('.env.local')
```

**为什么：** .env.local 随时可能更新，假设路径会导致所有工作白费。

---

## 🚫 错误3: 跳过 MCP 注册步骤

```
❌ 只创建本地文件 → 完成
✅ 创建本地文件 → 调用 mp-mcp customComponent → 完成
```

**后果：** 组件无法在管理后台配置，功能不可用。

---

## 🚫 错误4: 跳过模板映射配置

```
❌ 只创建组件四件套 → 完成
✅ 创建组件 → 配置 templateMapping_c.js → 完成
```

**后果：** 模板系统找不到组件，pageJson 无法渲染。

---

## 🚫 错误5: 埋点顺序错误

```
❌ add_track_mark() → query_projects()
✅ query_projects() → add_track_mark() → query_track_marks() → 更新 route.meta.mrk
```

---

## 🚫 错误6: 路由正则与分包不匹配

```js
❌ rule 不能匹配 subpackage + path
✅ rule 正则必须能匹配完整的 subpackage + path
```

验证：手动测试 rule 正则能否匹配目标 URL。

---

## 🚫 错误7: 使用 .wxss 而不是 .scss

```
❌ index.wxss  → 不会被 SCSS 编译器处理
✅ index.scss  → 正确
```

---

## 🚫 错误8: 重复复制定制通用文件夹中已有的文件

```bash
❌ cp -r custom/星河集团/extra/* custom/新商场/extra/
✅ ls custom/定制通用文件夹/extra/ 后，只复制项目特有文件
```

**为什么：** 定制通用文件夹的文件构建时自动合并，重复增加维护负担。

---

## 🚫 错误9: 组件 JSON 路径使用完整项目路径

```json
❌ "/custom/龙凤PRSCO/extra/components/memberInfo/index"
✅ "/extra/components/memberInfo/index"
```

**为什么：** 构建后 custom/ 层被合并到 dist/，完整路径失效。

---

## 🚫 错误10: Override 页面四件套不齐全

```
❌ 只创建 index.json + index.wxml
✅ 必须有 index.js + index.json + index.wxml + index.scss
```

---

## 🚫 错误11: 覆盖 views/index 漏掉 isLogin 透传

```xml
❌ data="{{data:item, idx:idx, IsGrayTheme:IsGrayTheme}}"
✅ data="{{data:item, idx:idx, IsGrayTheme:IsGrayTheme, isLogin:isLogin}}"
```

**后果：** 依赖 isLogin 的组件（升级进度、过期积分等）永远不加载数据。

---

## 🚫 错误12: 覆盖标准页面未在 bin.js 加 copy

```js
❌ 只在 custom/ 下创建文件
✅ config/bin.js 的 act() 中加 copy('views/index')
```

**后果：** 构建时文件不进 dist，页面不生效。

---

## 快速对照表

| 错误 | 后果 | 修复 |
|------|------|------|
| 不读 `.env.local` | 路径错误 | 任务开始先读 MALL 值 |
| 完整路径引用组件 | 构建后找不到 | 用 `/extra/components/{name}/index` |
| 跳过 MCP 注册 | 后台无法配置 | 创建文件后调用 customComponent |
| 跳过模板映射 | 组件无法渲染 | 配置 templateMapping_c.js |
| 埋点顺序错 | mrk 缺失 | query → add → query → 更新 route |
| 创建 app.json | 构建冲突 | 永远不要在 custom/ 下创建 |
| 用 .wxss | 样式不编译 | 改用 .scss |
| 复制通用文件 | 维护负担 | 先检查定制通用文件夹 |
| Override 文件不齐 | 构建出错 | 四件套：js/json/wxml/scss |
| 缺 isLogin 透传 | 组件不加载 | template data 补 isLogin:isLogin |
| 未加 bin.js copy | 文件不进 dist | act() 加 copy('views/xxx') |
