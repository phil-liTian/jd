# Ticket 联登页 — 第三方对接指南

## 一、小程序信息

| 项目       | 值                          |
| ---------- | --------------------------- |
| AppID      | `wxbe77035fd9080812`        |
| 联登页路径 | `pages/identity/ticketAuth` |

---

## 二、跳转方式

第三方小程序通过 `wx.navigateToMiniProgram` 跳转：

```js
wx.navigateToMiniProgram({
  appId: "wxbe77035fd9080812",
  path: "pages/identity/ticketAuth?ticket=xxx&redirectUrl=xxx",
  envVersion: "release", // 体验版用 trial，开发版用 develop
})
```

---

## 三、参数说明

| 参数          | 必填 | 说明                                                                         |
| ------------- | ---- | ---------------------------------------------------------------------------- |
| `ticket`      | 是   | 第三方系统签发的登录凭证，用于调用 Ticket 登录接口完成身份认证               |
| `redirectUrl` | 否   | 登录成功后跳转的目标 URL，需要 **encodeURIComponent** 编码；不传则默认跳首页 |

### 示例

```
pages/identity/ticketAuth?ticket=abc123&redirectUrl=https%3A%2F%2Fm.ltzxgl.com.cn%2Fa%2Fhome%2F13182
```

---

## 四、处理流程

```
第三方小程序
  └── wx.navigateToMiniProgram
        → pages/identity/ticketAuth?ticket=xxx&redirectUrl=xxx
           │
           ├── 无 ticket → 直接跳 redirectUrl 或首页
           ├── 已登录   → 直接跳 redirectUrl 或首页
           │
           └── 未登录 + 有 ticket
                 │
                 ├── 尝试静默登录
                 │     ├── 成功 → 获取会员信息 → 跳 redirectUrl 或首页
                 │     └── 失败 → 跳 H5 中间页获取公众号 authCode → 回到本页
                 │
                 └── Ticket 登录
                       ├── 成功 → 获取会员信息 → 跳 redirectUrl 或首页
                       └── 失败 → 显示错误 2 秒 → 跳 redirectUrl 或首页
```

---

## 五、注意事项

1. **ticket 由第三方系统生成**，我方通过 `api/user/MallCard/GetUserByTicket` 接口校验并完成登录
2. **redirectUrl 必须 encodeURIComponent 编码**，否则 URL 中的特殊字符导致参数截断
3. 第三方小程序的 AppID 需加入我方小程序的 **跳转白名单**（`navigateToMiniProgramAppIdList`），请提前提供 AppID 进行配置
4. 如果用户已处于登录态，页面会跳过登录流程直接跳转目标页
