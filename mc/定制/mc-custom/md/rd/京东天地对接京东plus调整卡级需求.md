# 产品需求

需求：通过会员手机号查询是否为京东plus会员，如果是，调整等级为PLUS会员，等级cardtypeID：2087

1、新会员注册成功后查询

2、订阅登录成功事件查询当前是否是plus会员

- 是plus会员&当前等级cardtypeID=2087，无操作
- 是plus会员&当前等级cardtypeID≠2087，等级变更
- 不是plus会员&当前等级cardtypeID=2087，降级到2065
- 不是plus会员&当前等级cardtypeID≠2087，无操作

# 技术实现

* 消息订阅通过消息总线平台实现，只需提供http接口用于消费调用即可，接口放到source/mc-custom-host-service/src/main/java/com/jd/mallcoo/custom/host/service/web/controller模块目录。

* 新会员注册成功（用户开绑卡）消息事件消费接口出入参、如何调整卡级 可参考com.jd.mallcoo.custom.core.service.custom.EMeiXianXiaService#MQOpenOrBindingMallCard接口。

* 用户登录消息事件消费接口出入参 可参考com.jd.mallcoo.custom.host.service.web.controller.WuYueController#userLogin接口

* 产品需求中的卡等级2087、2065、AppKey、AppSecret、systemId均以配置形式实现，通过com.jd.mallcoo.custom.mpcore.service.ServiceBase#getExtConfig接口读取配置，该接口返回原始值，对于json格式需要自行解析，参考com.jd.mallcoo.custom.mpcore.service.custom.BAHQOwnerService#getExtConfig接口逻辑，但不能直接调用。

* 卡级配置key=JD_CARD_LEVEL，值={"jdPlusLevel":"","defaultLevel":""}

* 京东plus接口鉴权参数key=JD_PLUS_APP，值={"AppKey":"","AppSecret":"","SystemId":""}
* 将卡级调整记录下来

## 判断手机号是否为京东plus会员的方法

maven依赖

```xml
<dependency>
    <groupId>com.jd.open.api</groupId>
    <artifactId>jd.plus.api.sdk</artifactId>
    <version>2.0.0</version>
</dependency>

<!-- 宙斯sdk 2025.12.23版本 -->
<dependency>
    <groupId>com.jd.open.api</groupId>
    <artifactId>open-api-sdk</artifactId>
    <version>2.0.4</version>
</dependency>
```

```java
public boolean checkIsJdPlus(String mobile) {
    log.info("checkIsJdPlus mobile: {}", mobile);
    if (!StringUtils.hasLength(mobile)) {
        return false;
    }
    try {
        // 该接口不需要授权 不需要accessToken
        String mobileEncryptStr = RSAUtil.encryptForBase64(jdConfig.getJdPlusMobileRsaKey(), mobile.getBytes());
        JdClient jdClient = new DefaultJdClient(jdConfig.getApiGateway(), "", jdConfig.getAppKey(), jdConfig.getAppSecret());
        PlusGetPlusStatusByMobileRequest request = new PlusGetPlusStatusByMobileRequest();
        request.setSystemId(SYSTEM_ID);
        request.setMobile(mobileEncryptStr);
        request.setAppKey(Md5Util.getMd5(mobile));
        log.info("checkIsJdPlus call jingdong.plus.getPlusStatusByMobile request: {}", JSON.toJSONString(request));
        PlusGetPlusStatusByMobileResponse response = jdClient.execute(request);
        log.info("checkIsJdPlus call jingdong.plus.getPlusStatusByMobile response: {}", JSON.toJSONString(response));
        // 判断是否是plus会员（resultCode==3001）
        if (response.getPllusPinsStatusResult() != null && IS_PLUS_MEMBER.equals(response.getPllusPinsStatusResult().getResultCode())) {
            return true;
        }
    } catch (Exception e) {
        log.error("checkIsJdPlus error", e);
        throw new RuntimeException(e);
    }
    return false;
}
```

jdConfig.getJdPlusMobileRsaKey() 取配置文件jd.rsa.plus.publickey，若没有配置则新增，值由我补充

jdConfig.getApiGateway()取配置文件jd.api.gateway，若没有配置则新增，值为https://api.jd.com/routerjson

jdConfig.getAppKey()、jdConfig.getAppSecret()、SYSTEM_ID从JD_PLUS_APP配置取对应key

