# 移除 msg.service (MessageCenter 1.0) 相关配置修改文档

## 修改概述
删除项目中所有与 `msg.service`（消息中心 1.0 / MessageCenter）相关的配置项，并注释掉直接或间接使用这些配置的代码。
**注意：MessageCenter 2.0（msg2.dispatcher / Service_MsgCenter2）保留继续使用，不做修改。**

---

## 一、配置文件修改（仅删除 Service_MsgCenter 配置项，保留 Service_MsgCenter2）

| 文件 | 删除项 | 保留项 |
|------|--------|--------|
| `source/Mc.Tuan.API.HostWeb/appsettings.product.json` | `"Service_MsgCenter": "http://msg.service.mallcoo.cn/"` | — |
| `source/Mc.Tuan.API.HostWeb/appsettings.json` | `"Service_MsgCenter": "http://msg.service-t.mallcoo.cn/"` | — |
| `source/Mc.Tuan.API.HostWeb/appsettings.test.json` | `"Service_MsgCenter": "http://msg.service-t.mallcoo.cn/"` | — |
| `source/Mc.Tuan.API.HostWeb/appsettings.Development.json` | `"Service_MsgCenter": "http://msg.service-t.mallcoo.cn/"` | — |
| `source/Mc.Tuan.Job/Mc.Tuan.Job.Host/appsettings.product.json` | `"Service_MsgCenter": "http://msg.service.mallcoo.cn/"` | `"Service_MsgCenter2": "http://msg2.dispatcher.mallcoo.cn/"` |
| `source/Mc.Tuan.Job/Mc.Tuan.Job.Host/appsettings.json` | `"Service_MsgCenter": "http://msg.service-t.mallcoo.cn/"` | `"Service_MsgCenter2": "http://msg2.dispatcher-t.mallcoo.cn/"` |
| `source/Mc.Tuan.Job/Mc.Tuan.Job.Host/appsettings.test.json` | `"Service_MsgCenter": "http://msg.service-t.mallcoo.cn/"` | `"Service_MsgCenter2": "http://msg2.dispatcher-t.mallcoo.cn/"` |
| `source/Mc.Tuan.Job/Mc.Tuan.Job.Host/appsettings.Development.json` | `"Service_MsgCenter": "http://msg.service-t.mallcoo.cn/"` | `"Service_MsgCenter2": "http://msg2.dispatcher-t.mallcoo.cn/"` |
| `source/Mc.Tuan.MP/Mc.Tuan.MP.WebSite/appsettings.product.json` | `"Service_MsgCenter": "http://msg.service.mallcoo.cn/"` | — |
| `source/Mc.Tuan.MP/Mc.Tuan.MP.WebSite/appsettings.json` | `"Service_MsgCenter": "http://msg.service-t.mallcoo.cn/"` | — |
| `source/Mc.Tuan.MP/Mc.Tuan.MP.WebSite/appsettings.Development.json` | `"Service_MsgCenter": "http://msg.service-t.mallcoo.cn/"` | — |
| `source/Mc.Tuan.MP/Mc.Tuan.MP.WebSite/appsettings.test.json` | `"Service_MsgCenter": "http://msg.service-t.mallcoo.cn/"` | — |

---

## 二、服务初始化代码修改

### 2.1 Mc.Tuan.API.HostWeb/Program.cs
- 注释 `msgRpc` 初始化及 `TemplateMessageService.Init(msgRpc)` 调用（MessageCenter 1.0）

### 2.2 Mc.Tuan.Job/Mc.Tuan.Job.Host/Boot.cs
- 注释 `msgRpc` 初始化及 `TemplateMessageService.Init(msgRpc)` 调用（MessageCenter 1.0）
- **保留** `msg2Rpc` 初始化及 `MessageService.Init(msg2Rpc)` 调用（MessageCenter 2.0）

### 2.3 Mc.Tuan.MP/Mc.Tuan.MP.WebSite/Program.cs
- 注释 `msgRpc` 初始化及 `TemplateMessageService.Init(msgRpc)` 调用（MessageCenter 1.0）

---

## 三、配置容器属性修改

### 3.1 Mc.Tuan.Shared/Mc.Tuan.Config/ConfigContainer.cs
- 注释 `Service_MsgCenter` 静态属性（1.0）
- **保留** `Service_MsgCenter2` 静态属性（2.0）

### 3.2 Mc.Tuan.Shared/Mc.Tuan.Util/ConfigUtil/GlobalConfigContainer.cs
- 注释 `Service_MsgCenter` 属性（1.0）
- **保留** `Service_MsgCenter2` 属性（2.0）

---

## 四、业务代码中 MessageCenter 1.0 调用注释（保留 2.0 调用）

### 4.1 Mc.Tuan.API/Mc.Tuan.Service/OrderPayService.cs
- 注释 `TemplateMessageService.Instance.Send` 调用（MessageCenter 1.0）
- **保留** `MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync` 调用（MessageCenter 2.0）

### 4.2 Mc.Tuan.Job/Mc.Tuan.Job/MessageSendJob.cs
- 注释 `using Mc.MessageCenter.Protocol.Std` 引用
- 注释 `TemplateMessage` 构造代码（引用1.0包类型）
- 注释 `TemplateMessageService.Instance.Send` 调用（MessageCenter 1.0）
- 注释对应的 `_repository.IncremCount` 调用
- **保留** `MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync` 调用（MessageCenter 2.0）

### 4.3 Mc.Tuan.Shared/Mc.Tuan.AllClientService/MessageCenterService.cs
- 注释 `using Mc.MessageCenter.Protocol.Std` 引用
- 注释 `SendConfigRequest` 构造代码（引用1.0包类型）
- 注释 `TemplateMessageService.Instance.GetSendConfig` 调用（MessageCenter 1.0）

### 4.4 Mc.Tuan.MP/Mc.Tuan.MP.Business/TuanBusiness.cs
- 注释 `MessageCenterService.GetPushMins` 调用

---

## 五、Controller 层 IApplyMsgService 使用注释

### 5.1 Mc.Tuan.API/Mc.Tuan.API/Controllers/TuanController.cs
- 注释 `_msgService` 字段声明
- 注释 `_msgService.Exists()` 调用

### 5.2 Mc.Tuan.API/Mc.Tuan.API/Controllers/TuanMessageController.cs
- 注释 `_msgService` 字段声明及初始化
- 注释 `ApplyMessage` 方法中的 `_msgService.Canceled/Apply` 调用，替换为默认返回
- 注释 `ApplyMessageV2` 方法中的 `_msgService.Canceled/Apply` 调用，替换为返回"消息服务已下线"

---

## 六、NuGet 包引用修改

| 文件 | 注释的包（1.0） | 保留的包（2.0） |
|------|------------------|------------------|
| `source/Mc.Tuan.API/Mc.Tuan.Service/Mc.Tuan.Service.csproj` | `msg.service.mallcoo.cn` (1.1.5) | `msg2.dispatcher.mallcoo.cn` (1.0.17) |
| `source/Mc.Tuan.Job/Mc.Tuan.Job/Mc.Tuan.Job.csproj` | `msg.service.mallcoo.cn` (1.1.5) | `msg2.dispatcher.mallcoo.cn` (1.0.17) |
| `source/Mc.Tuan.MP/Mc.Tuan.MP.Repository/Mc.Tuan.MP.Repository.csproj` | `msg.service.mallcoo.cn` (1.1.5) | — |
| `source/Mc.Tuan.Shared/Mc.Tuan.AllClientService/Mc.Tuan.AllClientService.csproj` | `msg.service.mallcoo.cn` (1.1.5) | — |

---

## 影响范围

- **MessageCenter 1.0 消息推送**：拼团开团模板消息（TemplateMessageService.Send）将不再发送
- **MessageCenter 2.0 消息推送**：**保留正常使用**，拼团成功/失败消息仍通过 MessageService.SendMessageSync 发送
- **开团提醒设置**：TuanMessageController 的 ApplyMessage/ApplyMessageV2 接口将返回"消息服务已下线"
- **推送时间配置**：MessageCenterService.GetPushMins 将不再从消息中心获取配置，默认返回5分钟
- **MessageSendJob**：1.0 模板消息不再发送，2.0 消息仍正常发送