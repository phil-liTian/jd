# 调用日志：失败和请求记在哪里，结论里能写什么

## 入库正文

核对「有没有真正调用过」时，查调用日志，不要向运营要私钥。结论里不写私钥、密码、身份证。签名字符串可以用来对是否同一条请求，不要要求运营把私钥贴到对话里。

ClientApp 的 ApiLog 过滤器会把当次请求记下来：接口路径、AppID、公钥、时间戳、签名、报文体、域名。写入 Kafka 的连接名是 OpenPlateformKafka，topic 是 OpenApiLog，同时写入 Mongo。这套 Mongo 的配置键是 MongoDB_MP_OpenPlatform_Log，库名是 OpenPlatform_Ext。动作结束后，如果已经拿到应用信息，会再记一条返回内容。

鉴权在 Service 里失败时，Identity 会另记一条：接口名、AppID、公钥、时间戳、签名、TraceID、鉴权结果、Host。Kafka 同样是连接名 OpenPlateformKafka、topic OpenApiLog。Mongo 用的是另一套配置键 MongoDB_MP_OpenPlatform_Ext，库名也是 OpenPlatform_Ext。鉴权成功的那条路径不会在 Identity 里再写这条失败日志。

MP 后台「接口日志」查的是 Elasticsearch。索引名是 openapilog 加年月，如 openapilog202612，type 是 openapilog。页面权限点是 op_ApiLog。可以按时间、接口名、AppID、公钥、签名、TraceID、内容查。

集合名在代码里没有写死，不要猜测。topic OpenPlatformLog 没有调用方，不要当成现行通道。

日志能确认请求到过开放平台、AppID、公钥、路径、签名、报文体和鉴权结果。它不能代替下游单据。返回码已经是 1 时，不要用调用日志解释券、积分或停车的结果。
