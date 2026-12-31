# commonBehavior 的 `...common` 顶层展开不会注入组件实例方法

## 踩坑场景

珠光集团 `extra/components/identityIcon/index.js` 组件。组件 `behaviors: [commonBehavior]` 后,在 `loadData` 里调用了 `this.isLogin()`,运行时报错 `this.isLogin is not a function`。该错误代码曾推送到远端(commit 7191c0c86),用户报错后修复。

## 根因

误以为 `commonBehavior` 里 `export default Behavior({ ...common, ... })` 的展开会把 `common.js` 导出的方法(`isLogin` / `formatImgUrl` 等)混入组件实例,于是写 `this.isLogin()`、`this.formatImgUrl(...)`。

实际上微信 Behavior 定义只识别 `data` / `properties` / `methods` / `lifetimes` 等标准字段,`...common` 展开在 **Behavior 顶层**的键(如 `isLogin`、`formatImgUrl`、`goRoutePage`)会被直接忽略,不会挂到组件实例上。只有显式写进 `methods: {...}` 的方法(如 commonBehavior 里的 `gotoPage`、`tapProxy`、`getUid`)才能 `this.xxx()` 调用——注意 `getUid` 内部自己也是 `import common` 后用 `common.getCookie(...)`,而不是 `this.getCookie`。

## 正确做法

组件需要 `isLogin` / `formatImgUrl` 等工具方法时,直接顶部 `import common from '../../utils/common'`,以 `common.isLogin()`、`common.formatImgUrl(...)` 调用(commonBehavior.js 自身就是这么用的)。`common` 在 dist 由 Mall 基座提供(`dist/utils/common.js`),custom 目录没有副本,相对路径按 dist 最终位置解析即可。

## 适用范围

所有复用 `commonBehavior` 的 custom 组件。其他商场项目复用 commonBehavior 时同样适用。

## 相关条目

- `.joycode/rules/js-code.md` 第 4 条「缺失模块的定位策略(dist 基座优先)」——解释了为什么 `../../utils/common` 在 custom 源码目录不存在但运行时可用
