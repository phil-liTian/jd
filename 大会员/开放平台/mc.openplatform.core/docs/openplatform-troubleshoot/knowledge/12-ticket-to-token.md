# 客户咨询：联登 Ticket 怎么换 UserToken，什么时候算过期

## 入库正文

小程序联登回调拿到 Ticket 之后，换票不在 open.m.mallcoo.cn 上做。客户用开放接口 POST User/OAuth/v1/GetToken/ByTicket/，请求仍要带开放平台签名，报文体里传 Ticket。只想要 OpenUserId、不发新令牌时，用 User/OAuth/v1/GetOpenUserID/ByTicket/，下面的查找和过期规则相同。

Ticket 为空是参数异常。查不到这张票时码是 2，文案是「未找到Ticket:」加上传入的值。票上的项目或开发者和当前应用不一致时，文案是「Ticket与开发者或商场不匹配」。小程序 LiteAppBaseInfo 回调里的 Ticket 是明文。客户若把 H5 BaseInfo 那条已经用私钥 DES 过的字符串拿来换，也会是未找到 Ticket。先确认走的是哪条授权页，不要先改签名。

过期返回 30007「Ticket已经过期」。配置 TicketEndTime 是 5。代码比较的是（当前时间减去票的 UpdateTime）的 Minutes 是否大于 5。Minutes 只是时间差里的分钟一位，范围 0 到 59，不是从发出 Ticket 起的总分钟。不要对客户说「超过 5 分钟一定过期」，也不要说「超过一小时一定过期」。看到 30007，就是这次比较命中了。

换票成功会新发一个 UserToken，不复用旧令牌。TokenEndTime 配置是 7，单位是天，从创建时起算。返回里的 Expires 是剩余分钟。同一用户、同一项目、同一开发者会沿用已有 OpenUserId。手机号和微信 OpenID 仍可能因敏感信息开关变成 null。
