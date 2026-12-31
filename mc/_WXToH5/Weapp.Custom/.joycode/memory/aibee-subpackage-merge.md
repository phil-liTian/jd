# aibee 分包合并去重 + aibee.json 带注释解析

## 踩坑场景

构建钩子 `custom/{商场}/aibee_sdk/bin.js` 的 task3 把 `aibee.json` 声明的 aibee 分包合并进 `dist/app.json` 的 `subpackages`。

- 标准版 `Mall/app.json` 的 `subpackages[0]` 已内置 `root: "aibee-vr"`（构建时 `Mall/` 先拷到 `dist/`）。
- `aibee.json` 又声明 `aibee-vr` + `aibee-loading`。
- task3 直接 `app_subpackages.concat(aibeeObj)`，不去重。

结果 `dist/app.json` 中 `aibee-vr` 出现两次 → `miniprogram-ci` 上传报错：
`app.json: ["subpackages"][45] and ["subpackages"][0] have same "root"`。

## 两个坑

### 坑1：concat 不去重

直接 concat 不去重，与标准版内置 aibee-vr 分包重复。

**正确做法** — 合并前先按 root 去重，用定制声明覆盖标准版（定制版 pages 更全，含 `forward-car` 等）：

```js
const aibeeRoots = aibeeObj.map(item => item.root)
app_subpackages = app_subpackages.filter(item => !aibeeRoots.includes(item.root))
app_subpackages = app_subpackages.concat(aibeeObj)
```

### 坑2：aibee.json 带注释，readJsonSync 报错

`fs.readJsonSync` 读 `aibee.json`，但 aibee.json 带 `//` 注释，`readJsonSync` 会抛 `Unexpected token '/'`。

**正确做法** — 用 `strip-json-comments`（项目已安装）先去注释再 `JSON.parse`：

```js
const stripJsonComments = require('strip-json-comments')
const aibeeObj = JSON.parse(stripJsonComments(fs.readFileSync(aibeeJsonPath, 'utf8')))
```

## 受影响文件

- `custom/前滩太古里/aibee_sdk/bin.js`（已修复）
- `custom/aibee_sdk/bin.js`（通用层，**未修**，同样直接 concat 不去重）
- `custom/吉宝PAC/aibee_sdk/bin.js`、`custom/大吉巷会员/aibee_sdk/bin.js`（同模式，未逐个核验）

## 待办

- [ ] 统一修复通用层 `custom/aibee_sdk/bin.js` 的 task3（去重 + strip-json-comments）
- [ ] 核验 `吉宝PAC`、`大吉巷会员` 等 aibee 商场是否复现
- [ ] 修复后重新 `npm run build` 验证 `dist/app.json` 无重复 root
