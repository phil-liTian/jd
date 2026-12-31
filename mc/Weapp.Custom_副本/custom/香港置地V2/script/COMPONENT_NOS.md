# 香港置地V2 首页 — 后台组件编号（测试环境 mallId=10232）

创建时间：2026-10-29
环境：test（`https://mp-t.mallcoo.cn/api/customv3`）

## 9 个组件定义

挂载顺序即设计稿自上而下的首页模块顺序。

| sort | 组件 | componentNo | 脚本 | configItems |
|------|------|-------------|------|-------------|
| 0 | Banner | `COMP_AAA5225AEBD4455E` | `init-banner-component.py` | 深度3 / 18节点 |
| 1 | 用户信息 | `COMP_DA59FC8490044814` | `init-userinfo-component.py` | 空（纯接口） |
| 2 | 快捷功能 | `COMP_5694164C51F34252` | `init-quickentry-component.py` | 空（纯接口） |
| 3 | 近期热门 | `COMP_5A91A952EA6F4493` | `init-hotcontent-component.py` | 空（纯接口） |
| 4 | 新店推荐 | `COMP_CB4EEC7472CE4715` | `init-newshop-component.py` | 深度2 / 6节点 |
| 5 | 精彩西岸 | `COMP_9FFC2B59EB5E4EB3` | `init-westbund-component.py` | 深度3 / 11节点 |
| 6 | 探索更多 | `COMP_668D9EB00B714A62` | `init-explore-component.py` | 深度2 / 8节点 |
| 7 | 关注更多 | `COMP_F243FDD53B654B6E` | `init-follow-component.py` | 深度1 / 1节点 |
| — | 固底 | `COMP_1C13C48BC48F446F` | `init-tabbar-component.py` | 深度2 / 11节点 |

固底不参与首页模块排序（它是页面级固定元素），但同样要挂到页面上才能被 `pageRender/get` 返回。

## 改配置项的正确做法

组件 `update` 对 `configItems` **整体覆盖**，所以必须改对应脚本后用 `--update` 重跑，不要手工在后台改：

```bash
cd custom/香港置地V2/temp
python3 init-banner-component.py --env test --cookie-file ~/.mc_cookie_test \
    --mall-id 10232 --update COMP_AAA5225AEBD4455E
```

## 待补

`previewImg` 9 个全是空的。运营在搭建页靠预览图辨认组件，上线前必须补齐：
Figma 导出 → `mp-mcp uploadImage` 取短路径 → 填进脚本 → `--update` 重跑。
裁剪区间见 `design.md §4.9`。

## 关于 mallId=10232

10232 是**测试环境的共用测试商场**，不是香港置地专属 —— 北京太古坊的组件
（如 `COMP_E6284590FB8440E8`）`supportMallIds` 也是 `[11944, 10232]`。
所以搭建页会同时看到两个项目的组件，靠组件名前缀区分。迁生产时必须换成香港置地的真实 mallId。

---

# 香港置地V2 个人中心 — 后台组件编号（测试环境 mallId=10232）

创建时间：2026-11-02
环境：test（`https://mp-t.mallcoo.cn/api/customv3`）
页面 key：`hklandcenterconfig`
PageV2 page_id：`15281`

## 2 个组件定义（固底复用首页，不单独建）

| sort | 组件 | componentNo | 脚本 | configItems |
|------|------|-------------|------|-------------|
| 1 | 会员信息 | `COMP_C4A4350BD1684260` | `init-center-userinfo-component.py` | 空（纯接口） |
| 2 | 会员服务 | `COMP_134B03B08AD64C0D` | `init-center-service-component.py` | 深度2 / 9节点 |
| — | 固底 | 复用首页 `COMP_1C13C48BC48F446F` | — | 读 `homeConfig`（hklandhomeconfig） |

固底组件实例仍挂载在 PageV2 个人中心页面（15281），但配置数据从首页
`pageRender/get` 读取（`HOME_KEYS.tabBar`），B 端改一次两端同步。

## PageV2 自定义页面项（usedForType=2）

| 组件 | PageAsseID | template |
|------|-----------|----------|
| 会员信息 | 1408 | `wbcCenterMemberInfoCCode` |
| 会员服务 | 1409 | `wbcCenterServiceCCode` |
| 固底 | 1410 | `wbcHomeTabbarCCode`（复用首页） |
