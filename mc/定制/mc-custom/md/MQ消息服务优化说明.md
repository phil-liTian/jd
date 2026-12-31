# MQ消息服务优化说明

## 1   现状&功能分析

传统的MQ发布订阅开发中，开发人员需要自己定义MQ订阅服务，并且对应的开发出处理消息的webAPI，在此开发模式中MQ订阅服务往往并不包含业务逻辑，只是增加了一个job单独处理某个队列里面的消息。虽然MQ订阅服务开发难度以及复杂度都不大，但是这种方式必须要对MQ服务进行重新发布部署job才能生效。

 基于以上情况进行分析，在MQ服务中job的定义只是为了让编写代码能够订阅到队列的消息并请求对应的接口并运行与单独的子线程中。

 在此基础上完全有条件，有方法可以将订阅服务进行抽象工具化，具体思路为：

1.1    定义一个自动订阅job类型(AutoSubscrilbeJob)，该类型的实例化需要完整的能够订阅一个MQ队列的所有参数包含：MQ服务器连接字符串、交换机名称、交换机类型、队列名称、绑定路由Key以及获取到消息后的请求的WebAPI。

1.2    持久化AutoSubscrilbeJob类能够订阅一个MQ队列的的参数信息。

1.3    定义一个可以创建线程并且实例化一个AutoSubscrilbeJob对象的AddMQEvent类，该类通过订阅Custom.AddMQEvent队列实现实时创建AutoSubscrilbeJob对象并运行与线程中。

1.4    添加配置后台，后台中可以维护AutoSubscrilbeJob类订阅一个MQ的参数，并且可以在后台操作订阅与取消订阅操作，当操作订阅或取消订阅时往Custom.AddMQEvent队列写入消息让AddMQEventJob类实现AutoSubscrilbeJob对象的创建于销毁。

## 2   架构图

![img](./Img/MQ订阅服务架构图.png)

## 3   功能使用说明

3.1    定义业务接口，具体业务参数由MQ消息结构而定例如积分变动事件

![img](./Img/MQ消息结构.jpg)

具体接口内部逻辑以实际业务为导向进行开发并部署。

3.2    进入后台入口：https://mp.mallcoo.cn/a/custom/common/mqevent

![img](./Img/MQ后台管理页面.jpg)

3.3    点击页面【新增】按钮弹窗如下：

![img](./Img/MQ服务新增编辑.jpg)

3.3.1  分组id：

可按找商场名称进设置。

3.3.2  事件id：

不同的事件请确保同一个分组id中事件id的唯一性。

3.3.3  事件名称：

可填写事件的简述。

3.3.4  交换机名称：

订阅队列绑定的交换机名称

3.3.5  交换机类型：

我们的订阅模式在MQ服务器不存在该队列绑定的交换机时将会自动创建该交换机，此参数表示在创建交换机时的交换机类型。

3.3.6  路由Key：

与交换机类型类似，在MQ服务器上不存在该绑定关系时会将队列与交换机用该路由Key建立绑定关系。

3.3.7  队列名：

与交换机类型类似，在MQ不存在该队列是将创建该队列。

3.3.8  消息处理URL：

实现处理该消息的接口，接口定义以及参数模型请查看3.1

3.3.9  服务器部署数量：

MQ消息服务可能部署多台，在此情况下可根据实际情况填写，但是具体真实能够订阅该队列的服务器数量可能会低于该数值(服务器数量为1的情况除外)，可多次操作订阅达到该数值。

3.3.10 MQ服务地址：

为空时测试环境默认为

amqp://guest:1234qwer@service-t.rabbitmq:5672

正式环境默认为：

amqp://guest:1234qwer@production.publish-subscribe.rabbitmq:5672

如有值，则以实际填写值进行订阅消息

3.3.11 订阅商场：

此配置不为空时将验证消息中的mallid字段，假如消息中的mallid值不存在该配置中那么将不请求WebAPI。

---

## 4   代码实现

### 4.1 后端API接口

#### 4.1.1 MQEventController - MQ事件配置控制器

**文件路径**: `mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/MQEventController.java`

```java
@RestController
@RequestMapping("MQEvent")
@Api(tags = "MQ事件配置")
public class MQEventController extends BaseController {
    @Autowired
    private MQEventService mqEventService;

    @ApiOperation("编辑配置")
    @RequestMapping(value = "/EditEventConfig", method = RequestMethod.POST)
    public BizResult<Boolean> EditEventConfig(@RequestBody EditEventConfigRequest request) {
        return getResult(x -> mqEventService.EditEventConfig(x), request);
    }

    @ApiOperation("订阅取消订阅")
    @RequestMapping(value = "/SubscribeOrCancel", method = RequestMethod.POST)
    public BizResult<Boolean> SubscribeOrCancel(@RequestBody EditEventConfigRequest request) {
        return getResult(x -> mqEventService.SubscribeOrCancel(x), request);
    }

    @ApiOperation("配置列表")
    @RequestMapping(value = "/SearchAutoEventConfig", method = RequestMethod.POST)
    public BizResult<Pager<SearchAutoEventConfigResponse.AutoEventConfig>> SearchAutoEventConfig(@RequestBody SearchAutoEventConfigRequest request) {
        return getResult(x -> mqEventService.SearchAutoEventConfig(x), request);
    }
}
```

#### 4.1.2 MQEventService - MQ事件服务层

**文件路径**: `mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/comm/MQEventService.java`

```java
@Service
public class MQEventService extends ServiceBase {
    @Autowired
    private CustomClient customClient;

    public Boolean EditEventConfig(EditEventConfigRequest request) {
        var user = getCurrUser();
        if(request.getID() == null || request.getID() == 0){
            request.setCreator(user.getName());
            request.setCreatorID(user.getId());
        }
        request.setUpdator(user.getName());
        request.setUpdatorID(user.getId());
        request.setEdit(true);
        var res = customClient.EditEventConfig(request);
        if (res.getCode() == 1) {
            return res.getData();
        } else {
            throw new BizException(res.getCode(), res.getMessage());
        }
    }

    public Boolean SubscribeOrCancel(EditEventConfigRequest request) {
        var user = getCurrUser();
        if(request.getID() == null || request.getID() == 0){
            request.setCreator(user.getName());
            request.setCreatorID(user.getId());
        }
        request.setUpdator(user.getName());
        request.setUpdatorID(user.getId());
        request.setEdit(false);
        var res = customClient.EditEventConfig(request);
        if (res.getCode() == 1) {
            return res.getData();
        } else {
            throw new BizException(res.getCode(), res.getMessage());
        }
    }

    public Pager<SearchAutoEventConfigResponse.AutoEventConfig> SearchAutoEventConfig(SearchAutoEventConfigRequest request) {
        var res = customClient.SearchAutoEventConfig(request);
        if (res.getCode() == 1) {
            return new Pager<>(request.getPageInfo().getPageIndex(), request.getPageInfo().getPageSize(), 
                              res.getData().getCount(), res.getData().getData());
        } else {
            throw new BizException(res.getCode(), res.getMessage());
        }
    }
}
```

### 4.2 数据模型

#### 4.2.1 EditEventConfigRequest - 编辑事件配置请求

**文件路径**: `mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/client/custom/dto/EditEventConfigRequest.java`

```java
public class EditEventConfigRequest implements ICustomValidate {
    private String ExChangeName;        // 交换机名称
    private String exchangeType;        // 交换机类型 (direct/topic/fanout)
    private String RouteKey;            // 路由Key
    private String QueueName;           // 队列名称
    private Integer EventType;          // 事件类型 (1:添加订阅, 0:取消订阅)
    private String GroupId;             // 分组ID
    private String Url;                 // 消息处理URL
    private String EventId;             // 事件ID
    private String EventName;           // 事件名称
    private String MallExConfigKey;     // 商场扩展配置Key
    private Integer ServiceCount;       // 服务器部署数量
    private String MQConnectionStr;     // MQ服务地址
    private List<Long> execMallids;     // 订阅商场ID列表
    private Map<String, String> extendConfig;  // 扩展配置
    
    private Long CreatorID;             // 创建人ID
    private String Creator;             // 创建人
    private Long UpdatorID;             // 修改人ID
    private String Updator;             // 修改人
    private Long ID;                    // 数据ID
    private Boolean edit;               // 是否编辑模式
    
    // ... getter/setter 省略
}
```

#### 4.2.2 SearchAutoEventConfigResponse - 查询事件配置响应

**文件路径**: `mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/client/custom/dto/SearchAutoEventConfigResponse.java`

```java
public class SearchAutoEventConfigResponse {
    private Long count;
    private List<AutoEventConfig> data;

    public static class AutoEventConfig {
        private String exchangeType;       // 交换机类型
        private String GroupId;            // 分组ID
        private String Url;                // 消息处理URL
        private String EventId;            // 事件ID
        private String EventName;          // 事件名称
        private String ExChangeName;       // 交换机名称
        private String RouteKey;           // 路由Key
        private String QueueName;          // 队列名称
        private String MallExConfigKey;    // 扩展配置Key
        private Integer EventType;         // 事件类型
        private Long CreatorID;            // 创建人ID
        private String Creator;            // 创建人
        private Long UpdatorID;            // 修改人ID
        private String Updator;            // 修改人
        private Long ID;                   // 数据ID
        private Integer ServiceCount;      // 服务器部署数量
        private String MQConnectionStr;    // MQ服务地址
        private List<Long> execMallids;    // 订阅商场ID列表
        private Map<String, String> extendConfig;  // 扩展配置
        
        // ... getter/setter 省略
    }
}
```

### 4.3 MQ消息消费者接口示例

#### 4.3.1 MQNotifyController - MQ订阅处理控制器

**文件路径**: `mc-custom-host-service/src/main/java/com/jd/mallcoo/custom/host/service/web/controller/MQNotifyController.java`

```java
/**
 * 订阅队列处理类
 * 通过后台配置MQ订阅后，消息会被路由到此接口处理
 */
@RestController
@RequestMapping("MQNotify")
public class MQNotifyController extends BaseContoller {
    @Resource
    private MQNotifyService mqNotifyService;

    /**
     * 【13239】-东升-【对接会员开绑卡事件接口】
     * 消息处理URL: /MQNotify/DS/OpenOrBindingCard
     */
    @PostMapping(value = "/DS/OpenOrBindingCard")
    public BizResult<String> DSOpenOrBindingCard(@RequestBody MQOpenOrBindingMallCardModel request) {
        return mqNotifyService.DSOpenOrBindingCard(request);
    }

    /**
     * 【13239】-东升-【对接会员注销事件接口】
     * 消息处理URL: /MQNotify/DS/MallCardLogOff
     */
    @PostMapping("/DS/MallCardLogOff")
    public BizResult DSMallCardLogOff(@RequestBody MQMallCardLogOffRequest request) {
        return mqNotifyService.DSMallCardLogOff(request);
    }
}
```

#### 4.3.2 MQNotifyService - MQ消息处理服务

**文件路径**: `mc-custom-core/src/main/java/com/jd/mallcoo/custom/core/service/custom/mq/MQNotifyService.java`

```java
@Service
public class MQNotifyService extends ServiceBase {

    @Autowired
    private TrdHttpClient trdHttpClient;

    /**
     * 东升会员开绑卡事件处理
     * @param request MQ消息体
     * @return 处理结果
     */
    public BizResult<String> DSOpenOrBindingCard(MQOpenOrBindingMallCardModel request) {
        // 1. 验证商场权限
        if(request.getMallID() != 13239 && request.getMallID() != 10296)
            return BizResultUtil.fail("该商场不支持");
        
        // 2. 查询用户信息
        UserCModel currUser = getCurrUser(new BaseUserIdRequest(request.getUID(), request.getMallID()), false);
        if(currUser == null)
            return BizResultUtil.fail("用户不存在");
        
        // 3. 构建请求参数
        String timestamp = System.currentTimeMillis() + "";
        Map<String, String> params = new HashMap<>();
        params.put("userName", StringUtils.isEmpty(currUser.getUserName()) ? currUser.getNickName() : currUser.getUserName());
        params.put("cardNo", request.getCardNo());
        params.put("phone", request.getMobile());
        params.put("gender", currUser.getGender_New() + "");
        params.put("openTime", LocalDateTimeUtil.formatNormal(request.getTime_CreateTime()));
        params.put("birthday", LocalDateTimeUtil.format(currUser.getBirthday(), DatePattern.NORM_DATE_PATTERN));
        
        // 4. 查询用户微信信息
        UserSNSInfoModel userSNSInfo = getUserSNSInfo(new BaseUserIdRequest(request.getUID(), request.getMallID()), 3, false);
        if(userSNSInfo != null) {
            params.put("openId", userSNSInfo.OpenID);
            params.put("miniOpenId", userSNSInfo.WxMiniOpenID);
        }
        
        // 5. 签名并调用第三方接口
        String params_json = JsonUtil.obj2String(params);
        Map<String, Object> preSignMap = new HashMap<>();
        preSignMap.put("phone", request.getMobile());
        preSignMap.put("timestamp", timestamp);
        preSignMap.put("data", params);
        String sortedPreSign = RSAUtil.buildSigningString(preSignMap);
        String sign = RSAUtil.generateSignature(sortedPreSign, RSAUtil.getPrivateKey(RSAPrivateKey));
        
        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("DSOpenOrBindingCard");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList(request.getMobile(), timestamp, params_json, sign));
        }});
        
        // 6. 处理返回结果
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        if (result.getCode() == 1 && mbRes != null && mbRes.getSuccess() == true) {
            return BizResultUtil.success();
        } else {
            if (StringUtils.isEmpty(result.getMessage()) && mbRes != null) {
                result.setMessage(mbRes.getExceptionMessage());
            }
            return BizResultUtil.fail(result.getMessage());
        }
    }

    /**
     * 会员注销事件处理
     */
    public BizResult DSMallCardLogOff(MQMallCardLogOffRequest request) {
        // 实现逻辑...
    }
}
```

### 4.4 MQ消息体模型

#### 4.4.1 MQOpenOrBindingMallCardModel - 开绑卡消息模型

**文件路径**: `mc-custom-contract/src/main/java/com/jd/mallcoo/custom/contract/base/mq/MQOpenOrBindingMallCardModel.java`

```java
public class MQOpenOrBindingMallCardModel implements ICustomValidate {
    // 会员基本信息
    public long MallID;           // 商场ID
    public long UID;              // 用户ID
    public String CardNo;         // 卡号
    public String Mobile;         // 手机号
    public long CardTypeID;       // 卡类型ID
    public String CardTitle;      // 卡类型名称
    public int CardLevel;         // 卡等级
    public double Bonus;          // 积分
    public double TotalBonus;     // 累计积分
    public double TotalConsume;   // 累计消费
    
    // 用户基本信息
    public Integer Gender;        // 性别 (0:未知, 1:男, 2:女)
    public String IDNum;          // 身份证号
    public String Birthday;       // 生日
    public String Address;        // 地址
    
    // 开卡信息
    public Integer DataSource;    // 开卡来源
    public Boolean IsActive;      // 是否激活
    public Boolean IsBindCard;    // 是否绑卡
    public Boolean IsBindUser;    // 是否绑定用户
    public String ApplyTime;      // 开卡时间
    public String CreateTime;     // 创建时间
    public String UpdateTime;     // 更新时间
    
    // 其他信息
    public long InvitedUID;       // 邀请人ID
    public int AuthStatus;        // 认证状态
    public int BusinessSourceID;  // 业务来源ID
    public String BusinessSourceData;  // 业务来源数据
    
    // ... getter/setter 省略
}
```

### 4.5 配置调用接口

#### 4.5.1 CustomClient - 远程调用客户端

**文件路径**: `mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/client/custom/CustomClient.java`

```java
@RetrofitClient(baseUrl = "${custom.api.url: http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface CustomClient {

    /**
     * 编辑事件配置 / 订阅取消订阅
     */
    @POST("/api/custom/MQEvent/EditEventConfig")
    CustomBaseResponse<Boolean> EditEventConfig(@Body EditEventConfigRequest request);

    /**
     * 查询事件配置列表
     */
    @POST("/api/custom/MQEvent/SearchAutoEventConfig")
    CustomBaseResponse<SearchAutoEventConfigResponse> SearchAutoEventConfig(@Body SearchAutoEventConfigRequest request);
}
```

---

## 5   配置示例

### 5.1 新增MQ订阅配置示例

```json
{
    "GroupId": "DongSheng",
    "EventId": "OpenOrBindingCard",
    "EventName": "会员开绑卡事件",
    "ExChangeName": "customtopic",
    "exchangeType": "topic",
    "RouteKey": "custom.mallcard.open.*",
    "QueueName": "Custom.DS.OpenOrBindingCard",
    "Url": "/MQNotify/DS/OpenOrBindingCard",
    "ServiceCount": 2,
    "MQConnectionStr": "",
    "execMallids": [13239, 10296]
}
```

### 5.2 常用交换机配置

| 交换机名称 | 类型 | 用途 |
|-----------|------|------|
| `customtopic` | topic | 核心业务消息交换机 |
| `custom.Notify.Exchange` | topic | 通知消息交换机 |

---

## 6   使用流程

1. **开发业务接口**：根据MQ消息结构开发对应的处理接口（如 `/MQNotify/XXX`）
2. **配置订阅**：登录后台配置MQ订阅参数
3. **启动订阅**：点击"订阅"按钮启动消息订阅
4. **监控日志**：观察消息处理日志，确保业务正常
5. **停止订阅**：如需停止，点击"取消订阅"按钮

---

*文档更新时间：2026年3月6日*