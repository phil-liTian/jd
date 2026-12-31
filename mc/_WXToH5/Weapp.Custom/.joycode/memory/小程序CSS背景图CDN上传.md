# 小程序 CSS background-image 不能引用本地路径，需先上传 CDN

## 踩坑场景

社区认证历史页弹窗需要用本地图片 `custom/新天地V3/views/communityAuth/history/image.png` 作为弹窗背景图，`background-position: 0 bottom`。

## 错误

直接在 SCSS 中写 `background: url('./image.png')` — 小程序 wxss 不支持相对路径引用本地图片作为 CSS background-image（仅支持 base64 内联或网络 URL）。80KB 的 PNG 也太大不适合 base64。

## 正确做法

1. 用 `mp_mcp__uploadimage`（env=prod）将本地 PNG 上传到 CDN
2. 拿到返回的 `fullPath`（如 `https://i1.mallcoo.cn/sp_mall/xxx.png`）
3. 在 SCSS 中用 CDN URL：

```scss
.dialog {
  background: #ecebeb url('https://i1.mallcoo.cn/sp_mall/xxx.png') no-repeat 0 bottom;
  background-size: 100% auto;
}
```

4. 底色作为兜底：`background-color` 或 shorthand 第一个值

## 通用规则

小程序 CSS background-image 只支持两种形式：
- **网络 URL**（CDN 地址）— 推荐用于大图
- **base64 内联** — 仅用于小图标（<4KB），否则增大 wxss 体积

**不支持**相对/绝对本地文件路径。
