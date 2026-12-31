# MallCardDistributeRecord 索引（上线脚本，应用启动不建）

完整索引及消费连接执行脚本见 [11-数据库索引完整清单.md](11-数据库索引完整清单.md)。本集合使用 `MongoDB_UserCenter_Consume` 连接，数据库名为 `SP_UserCenter`。

唯一索引，部分过滤只包含支付宝，避免约束已有美团记录。`SNSType` 使用 `Mc.Mall.Enum` 2.2.4 中 `SNSType.AliPay` 的存储值 6。

- unique `{ MallID: 1, SNSType: 1, MsgID: 1 }`
- partialFilterExpression: `{ SNSType: 6 }`

不把 `RefID` 放进索引。
