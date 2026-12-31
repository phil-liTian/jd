# 多页面共享样式需完整同步，不能只改一处

## 适用场景

珠光集团个人中心用户头部样式（`.css5-login .top .userInfo .card-main`）同时在 `views/home/index/index.scss` 和 `views/user/center/center.scss` 中定义。两处 scss 文件结构高度相似（都 import 相同的 wxss），共享样式应保持一致。

## 约束

当用户说"把 center 的更新同步到 home"（或反向）时，应先 **完整读取源文件**，将所有新增/修改的样式块全部同步过去，而不是只挑自己记得的部分。

## 正确做法

1. 完整读取源 scss（如 center.scss），识别所有本次新增/修改的样式块
2. 逐块同步到目标文件（如 home/index.scss），保持两处一致
3. 注意整块定位样式（如 `.css5-login { position: relative; .top-right { position: absolute; ... } .userInfo { flex: 1 } }`）也要一起带过去，不能只复制单个选择器

## 反模式

- ❌ 只复制自己记得的某个选择器（如只复制 `.card-main` 块），遗漏同文件内新增的整块定位样式
- ❌ 凭记忆同步，导致用户不得不再次要求"更新到home"

## 来源

珠光集团 home/center 双页面共享样式同步，center 加了 `flex:1`、`.css5-login` 定位样式后同步到 home 时遗漏整块定位样式，被用户二次纠正。
