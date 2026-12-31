package com.jd.mallcoo.sms.center.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.User;
import com.jd.mallcoo.sms.center.service.contract.request.SendSingleRequest;
import com.jd.mallcoo.sms.center.service.core.client.redis.RedisClient;
import com.jd.mallcoo.sms.center.service.core.repository.mongo.SmsSettingRepo;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.bouncycastle.jce.provider.BouncyCastleProvider;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.core.io.Resource;
import org.springframework.web.bind.annotation.*;

import java.io.IOException;
import java.io.InputStream;
import java.security.*;
import java.security.cert.CertificateException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.concurrent.TimeUnit;

/**
 * @author mallcoo
 */
@RestController
@Api(tags = "示例")
public class TestController {

    @Autowired
    private RedisClient redisClient;

    @Autowired
    private SmsSettingRepo smsSettingRepo;
    @GetMapping("test/invoke")
    @ApiOperation("测试接口")
    public String test() {
        return LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
    }

    @GetMapping("test/get")
    @ApiOperation("测试接口-返回输入内容")
    public String get(@RequestParam String s) throws InterruptedException {
        Thread.sleep(3000);return s;
    }

    @PostMapping("test/sendSingle")
    public BizResult sendSingle(@RequestBody SendSingleRequest request) {
        return new BizResult(request);
    }
    @GetMapping("test/getTraceId")
    @ApiOperation("测试接口")
    public String getTraceId(){
       return  MyThreadLocalHelper.getTraceId();
    }
    /**
     * 测试redis
     */
    @ApiOperation("测试redis")
    @GetMapping("test/TestRedisSmsSetting")
    public String testRedisSmsSetting()
    {
            //var cache_key="SMS:SingleSetting:10024-0-0";
            //var setting = new ObjectMapper().convertValue(redisClient.get(cache_key), SmsSetting.class);
           // return JsonUtil.obj2String(setting);
      //  ApplicationContext applicationContext = new ClassPathXmlApplicationContext("spring-context-jedis.xml");
       // RedisTemplate redisTemplate = applicationContext.getBean(RedisTemplate.class);
       // User user = new User();
       // user.setName("哈哈");
       // user.setMobile("1234");
        var smsSetting =smsSettingRepo.GetMallByMallIdAndSendType(10024, 0,  0);
       //SmsSetting smsSetting=new SmsSetting();
       // smsSetting.setMallId(10024);
       //var has=redisClient.set("SMS:SingleSetting:10024-0-0", smsSetting, 60l * 60l * 24l * 7l, TimeUnit.SECONDS);
       // SmsSetting smsSetting1 = (SmsSetting) redisClient.get("SMS:SingleSetting:10024-0-0");
        return JsonUtil.obj2String(smsSetting);
    }
    @ApiOperation("测试redis")
    @GetMapping("test/TestRedisUser")
    public String testRedisUser()
    {
        //var cache_key="SMS:SingleSetting:10024-0-0";
        //var setting = new ObjectMapper().convertValue(redisClient.get(cache_key), SmsSetting.class);
        // return JsonUtil.obj2String(setting);
        //  ApplicationContext applicationContext = new ClassPathXmlApplicationContext("spring-context-jedis.xml");
        // RedisTemplate redisTemplate = applicationContext.getBean(RedisTemplate.class);
         User user = new User();
         user.setName("哈哈");
         user.setMobile("18656310853");
        redisClient.set("SMS:SingleSetting:10024-0-user1", user, 60l * 60l * 24l * 7l, TimeUnit.SECONDS);
        User User1 = (User) redisClient.get("SMS:SingleSetting:10024-0-user1");
        return JsonUtil.obj2String(User1);
    }
//    @Value("${spring.data.mongodb.tls.trust-store}")
//    private Resource trustStore;
//
//    @Value("${spring.data.mongodb.tls.trust-store-password}")
//    private String trustStorePassword;
//    @GetMapping("test/TrustStore")
//    public String trustStore() throws KeyStoreException, NoSuchProviderException, IOException {
//        // 加载 TrustStore
//        Security.addProvider(new BouncyCastleProvider());
//
//        // 加载 TrustStore
//        KeyStore keyStore = KeyStore.getInstance("PKCS12", "BC");
//        try (InputStream trustStoreStream = trustStore.getInputStream()) {
//            keyStore.load(trustStoreStream, trustStorePassword.toCharArray());
//        } catch (CertificateException e) {
//            return e.getMessage();
//        } catch (NoSuchAlgorithmException e) {
//            return e.getMessage();
//        }
//        return "1";
//    }
}
