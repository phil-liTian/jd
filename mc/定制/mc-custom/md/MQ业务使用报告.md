# MQ消息服务业务使用报告

## 一、概述

本项目使用RabbitMQ作为消息队列中间件，主要用于异步消息处理、业务解耦和事件通知。项目中存在两套MQ消息发送工具：

### 1.1 MQ消息发送工具类

| 工具类 | 路径 | Exchange配置 | 用途 |
|--------|------|--------------|------|
| `MqSendService` | `mc-custom-core` | `customtopic` (Topic Exchange) | 核心业务消息发送 |
| `MqMessageUtil` | `mc-custom-common` | `${custom.Notify.exchange.name}` (配置化) | 通用通知消息发送 |

### 1.2 核心实现

#### MqSendService.java
```java
@Component
public class MqSendService {
    @Autowired
    private AmqpTemplate rabbitTemplate;

    public <T> boolean sendMessage(String exchange, String routingKey, T message) {
        try {
            this.rabbitTemplate.convertAndSend(exchange, routingKey, JsonUtil.serialize(message));
            return true;
        } catch (Exception e) {
            logger.error("消息发送失败exchange:{}, routingKey:{},message:{}", exchange, routingKey, JsonUtil.serialize(message), e);
            return false;
        }
    }
}
```

#### MqMessageUtil.java
```java
@Component
public class MqMessageUtil {
    @Autowired
    private RabbitAdmin rabbitAdmin;

    @Value("${custom.Notify.exchange.name}")
    private String smartVendjoinNotifyExchange;

    public void sendMessage(String rout_key, Object message) {
        var msgBody = JsonUtil.obj2String(message);
        rabbitAdmin.getRabbitTemplate().convertAndSend(smartVendjoinNotifyExchange, rout_key, msgBody);
    }
}
```

---

## 二、MQ业务使用明细

### 2.1 mc-custom-core 模块

#### 2.1.1 XAJRCService - 西安金润城业务

| 方法 | Routing Key | 业务场景 | 消息内容 |
|------|-------------|----------|----------|
| `bindAddTag` | `custom.ZhongHuan.{QueueName}.{MallID}` | 业主认证标签添加通知 | MallID, UserID, ApplyTime |

**代码示例：**
```java
mqSendService.sendMessage("customtopic", "custom.ZhongHuan."+ele.get().getProperty().get("QueueName").getValue()+"." + request.getMallID(), result);
```

---

#### 2.1.2 ZhongHaiService - 中海中心业务

| 方法 | Routing Key | 业务场景 | 消息内容 |
|------|-------------|----------|----------|
| `receiveOwnerReward` | `custom.zhonghai.owner.{MallID}` | 业主奖励领取通知 | MallID, UserID, Mobile, Time |

**代码示例：**
```java
Map<String, String> result = new HashMap<>();
result.put("MallID", String.valueOf(record.getMallid()));
result.put("UserID", String.valueOf(record.getUserId()));
result.put("Mobile", String.valueOf(record.getMobile()));
result.put("Time", DateTimeUtil.getLocalDateTimeToStr(record.getCreateTime(), "yyyy-MM-dd HH:mm:ss"));
mqSendService.sendMessage("customtopic", "custom.zhonghai.owner." + request.getMallID(), result);
```

---

#### 2.1.3 ChongBangService - 宠邦业务

| 方法 | Routing Key | 业务场景 | 消息内容 |
|------|-------------|----------|----------|
| `MQOpenOrBindingMallCard` | `custom.chongbang.member.{MallID}` | 会员开绑卡事件通知 | MallID, UserID, CardNo, Mobile, IsLogout, LogoutTime, LogoutType |

**代码示例：**
```java
var result = objectToMapWithJsonProperty(request);
result.put("IsLogout", member.getHasLogout());
result.put("LogoutTime", member.getLogoutTime());
result.put("LogoutType", member.getLogoutType());
mqSendService.sendMessage("customtopic", "custom.chongbang.member." + request.getMallID(), result);
```

---

#### 2.1.4 XingHeService - 星河业务

| 方法 | Routing Key | 业务场景 | 消息内容 |
|------|-------------|----------|----------|
| `sendMessage` | `XingHePOCSendMessage` | POC消息发送 | MallID, UserID, Mobile, CreateTime |
| `freeParkingByPlateNo` | `custom.xinghe.freeParking.{MallID}` | 山姆停车券发送通知 | PlateNo, UserID, MallID, Time |

**代码示例：**
```java
// POC消息发送
Map<String, String> parameters = new HashMap<>();
parameters.put("MallID", String.valueOf(request.getMallID()));
parameters.put("UserID", request.getUserId().toString());
parameters.put("Mobile", memberInfo.getMobile());
parameters.put("CreateTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.DATETIME_FORMAT));
mqMessageUtil.sendMessage("XingHePOCSendMessage", parameters);

// 停车券发送
Map<String, Object> result = new HashMap<>();
result.put("PlateNo", shanMuFreeParking.getPlateNo());
result.put("UserID", shanMuFreeParking.getUserId());
result.put("MallID", shanMuFreeParking.getMallid());
result.put("Time", shanMuFreeParking.getCreateTime());
mqSendService.sendMessage("customtopic", "custom.xinghe.freeParking." + shanMuFreeParking.getMallid(), result);
```

---

#### 2.1.5 GHTicketService - 光环票务业务

| 方法 | Routing Key | 业务场景 | 消息内容 |
|------|-------------|----------|----------|
| `createOrder` | `GuangHuanTickeOrder` | 票务订单创建通知 | MallID, UserID, RefOrderNo, UseDate, DayPartName, DayPartStartTime, DayPartEndTime, Quantity, Mobile, CreateTime |

**代码示例：**
```java
Map<String, String> parameters = new HashMap<>();
parameters.put("MallID", String.valueOf(request.getMallID()));
parameters.put("UserID", String.valueOf(ticketOrder.getUserID()));
parameters.put("RefOrderNo", ticketOrder.getRefOrderNo());
parameters.put("UseDate", ticketOrder.getUseDate());
parameters.put("DayPartName", ticketOrder.getDayPartName());
parameters.put("DayPartStartTime", ticketOrder.getDayPartStartTime());
parameters.put("DayPartEndTime", ticketOrder.getDayPartEndTime());
parameters.put("Quantity", String.valueOf(ticketOrder.getQuantity()));
parameters.put("Mobile", ticketOrder.getMobile());
parameters.put("CreateTime", DateTimeUtil.getLocalDateTimeToStr(ticketOrder.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
mqMessageUtil.sendMessage("GuangHuanTickeOrder", parameters);
```

---

### 2.2 mc-custom-mpcore 模块

#### 2.2.1 ReceiptServiceOptimized - 小票录入服务

| 依赖注入 | 用途 |
|----------|------|
| `MqMessageUtil` | 小票录入相关业务消息通知 |

---

## 三、消息中心客户端 (MessageCenterClient)

### 3.1 使用模块

以下模块使用 `MessageCenterClient` 进行消息发送：

| 模块 | 服务类 |
|------|--------|
| mc-custom-core | XHJService, MessageService, YuBeiService, HJParkService, HJLeaseService, XingHeCZKService |
| mc-custom-mpcore | IFCService, HJActivityOAService, HuiJuActivityService, HuiJuService |

### 3.2 MessageCenterClient 说明

`MessageCenterClient` 是一个封装了消息中心HTTP接口调用的客户端，用于发送短信、模板消息等通知类消息，与RabbitMQ的异步消息处理有所区别。

---

## 四、Routing Key 命名规范

### 4.1 命名模式

项目采用以下命名规范：

```
{业务前缀}.{业务类型}.{子类型}.{商场ID}
```

### 4.2 已使用的Routing Key汇总

| Routing Key Pattern | 业务模块 | 说明 |
|---------------------|----------|------|
| `custom.ZhongHuan.{QueueName}.{MallID}` | XAJRCService | 中环业主认证 |
| `custom.zhonghai.owner.{MallID}` | ZhongHaiService | 中海业主奖励 |
| `custom.chongbang.member.{MallID}` | ChongBangService | 宠邦会员事件 |
| `custom.xinghe.freeParking.{MallID}` | XingHeService | 星河山姆停车券 |
| `XingHePOCSendMessage` | XingHeService | 星河POC消息 |
| `GuangHuanTickeOrder` | GHTicketService | 光环票务订单 |

---

## 五、消息数据结构

### 5.1 通用字段

| 字段名 | 类型 | 说明 |
|--------|------|------|
| MallID | Long/String | 商场ID |
| UserID | Long/String | 用户ID |
| Mobile | String | 手机号 |
| CreateTime/Time | String | 创建时间 |

### 5.2 业务特定字段

#### 业主认证消息
```json
{
  "MallID": 12345,
  "UserID": 67890,
  "ApplyTime": "2024-01-01 12:00:00"
}
```

#### 业主奖励消息
```json
{
  "MallID": "12345",
  "UserID": "67890",
  "Mobile": "138****1234",
  "Time": "2024-01-01 12:00:00"
}
```

#### 宠邦会员事件
```json
{
  "MallId": 12345,
  "UserId": 67890,
  "CardNo": "123456",
  "Mobile": "13812345678",
  "IsLogout": "true",
  "LogoutTime": "2024-01-01 12:00:00",
  "LogoutType": 1
}
```

#### 票务订单消息
```json
{
  "MallID": "12345",
  "UserID": "67890",
  "RefOrderNo": "TO12345678",
  "UseDate": "2024-01-01",
  "DayPartName": "上午场",
  "DayPartStartTime": "09:00",
  "DayPartEndTime": "12:00",
  "Quantity": "2",
  "Mobile": "13812345678",
  "CreateTime": "2024-01-01 10:30:00"
}
```

---

## 六、最佳实践建议

### 6.1 消息发送规范

1. **统一使用JSON序列化**：所有消息体使用JSON格式序列化
2. **异常处理**：消息发送失败应记录日志，不影响主业务流程
3. **幂等性设计**：消费端应考虑消息重复消费的场景

### 6.2 Routing Key规范

1. 采用层级命名，便于订阅和路由
2. 包含商场ID，支持按商场维度订阅
3. 使用有意义的前缀标识业务模块

### 6.3 监控与运维

1. 建议对MQ消息发送失败情况进行监控告警
2. 建议记录消息发送日志，便于问题排查
3. 考虑消息积压情况的处理策略

---

## 七、相关配置

### 7.1 Exchange配置

| Exchange名称 | 类型 | 用途 |
|--------------|------|------|
| `customtopic` | Topic | 核心业务消息交换机 |
| `${custom.Notify.exchange.name}` | Topic | 通知消息交换机（配置化） |

### 7.2 配置文件

MQ相关配置应在配置文件中设置：

```yaml
custom:
  Notify:
    exchange:
      name: custom.Notify.Exchange
```

---

## 八、模块依赖关系

```
mc-custom-common (MqMessageUtil)
       ↓
mc-custom-core (MqSendService)
       ↓
├── mc-custom-host-api
├── mc-custom-host-mp
└── mc-custom-host-service

mc-custom-mpcore (MqMessageUtil)
       ↓
mc-custom-host-mp
```

---

*报告生成时间：2026年3月6日*