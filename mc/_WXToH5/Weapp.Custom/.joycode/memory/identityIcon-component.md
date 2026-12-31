# identityIcon slot 改造时不能丢掉 card-main 包裹层

## 适用场景

珠光集团个人中心用户头部（UserInfoStyle==5，css5-login）。`.card-main` 包裹了 `.card`（会员卡标签）、`.card-f5`（刷新按钮）和 `<identity-icon>` 组件。

## 约束

需求是让身份图标和 card/card-f5 在同一层级一起换行，但不能为此删除 `.card-main` 包裹层。**`.card-main` 是已有结构层，有语义和样式钩子，重构 slot 时必须保留。**

## 正确结构

保留 `.card-main` 作为外层包裹，`<identity-icon>` 放在 `.card-main` 内部，`.card` 和 `.card-f5` 通过 slot 进入 `.identity-icon-list`：

```
.card-main > identity-icon(.identity-icon-list) > [slot: card, card-f5] + 图标项
```

这样既保留了 `.card-main` 的语义和样式钩子，又让 card/card-f5/图标项在同一 flex 容器内一起换行。

## 反模式

- ❌ 为了实现 slot 方案直接删除 `.card-main`，用 `.identity-icon-list` 替代它
- ❌ 把 `.card` 和 `.card-f5` 放进 slot 后丢掉外层包裹层

## 来源

珠光集团个人中心 identityIcon slot 改造，用户纠正"card-main, 不能丢"。
