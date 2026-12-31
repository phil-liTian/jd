# MongoDB 凭据

> 来源：`mc-gateway/src/main/prop/{dev,test,product}.properties`
> 经 `@mongo.uri@` / `@mongo.database@` 占位符注入 `application.properties`。

## 开发环境（dev）= 测试环境（test）

| 项 | 值 |
|---|---|
| URI | `mongodb://imuser:9AyNvBwnDj@master-t.stand4.mongo:29003/IM?authSource=admin&replicaSet=teststand4` |
| 主机 | `master-t.stand4.mongo:29003` |
| 用户名 | `imuser` |
| 密码 | `9AyNvBwnDj` |
| 数据库 | `IM` |
| 认证库 | `admin` |
| 副本集 | `teststand4` |

## 生产环境（product）

| 项 | 值 |
|---|---|
| URI | `mongodb://tbshuser:Gs0AnUrR2I3a7TCe@master.stand4.mongo:28001,slave01.stand4.mongo:28001,slave02.stand4.mongo:28001/Troubleshooting?authSource=admin&readPreference=secondaryPreferred&replicaSet=stand4` |
| 主机 | `master.stand4.mongo:28001` / `slave01.stand4.mongo:28001` / `slave02.stand4.mongo:28001`（三节点副本集） |
| 用户名 | `tbshuser` |
| 密码 | `Gs0AnUrR2I3a7TCe` |
| 数据库 | `Troubleshooting` |
| 认证库 | `admin` |
| 副本集 | `stand4` |
| 读偏好 | `secondaryPreferred` |

## 备注

- dev 与 test 共用同一套测试库 `IM`，生产库为 `Troubleshooting`。
- 明文凭据存放在 `mc-gateway/src/main/prop/{dev,test,product}.properties`，注意保密，不要在日志、聊天截图里外泄完整 URI。
- 上述凭据仅用于公司内网 MongoDB，外网无法直接访问。
