# 客户咨询：C 端小程序联登授权怎么走

## 入库正文

客户问 open.m.mallcoo.cn 上的 C 端小程序联登怎么走，按本段回答。这是咨询。入口是 User/V1/OAuth/LiteAppBaseInfo，查询参数要有 AppID、PublicKey、CallbackUrl。CallbackUrl 要做 URL 编码。三者有空的，跳到本站 error/index，提示参数错误。

权限按接口名 /User/OAuth/LiteAppBaseInfo/ 检查。没通过就跳到错误页，文案是鉴权返回的 Message，不是 JSON 报文体。调用日志里的接口名写成 /User/V2/OAuth/LiteAppBaseInfo/，和浏览器路由里的 V1 不一样，查日志用这条例名。

没有轻应用登录票，或票上的商场和应用所属商场不一致，或票换不到用户，会跳到用户中心 https://m.mallcoo.cn/a/user/{商场ID}/MP/AcceptWeiXinOpenID。带回的地址是小程序路径 /pages/identity/identity，再套一层回到 LiteAppBaseInfo。isGoSuccessPage 不传就是 0。用户中心返回 311 时也重新去登录，不进错误页。

用户状态不是正常时，错误页写「目前的用户状态为：【状态】,无法进行授权登录操作！」。通过后按用户、项目、开发者查找或新建 OpenUser，用户类型仍是轻应用，再发一张新 Ticket，跳回客户的 CallbackUrl，参数是明文 Ticket 和 DataSource。不要再用私钥做 DES。H5 的 User/V1/OAuth/BaseInfo 才会把 Ticket DES 加密后放进回调，两条不要混用。
