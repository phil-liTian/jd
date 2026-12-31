package com.jd.mallcoo.sms.center.host.openapi20.controller;

import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.service.core.client.redis.RedisClient;
import com.jd.mallcoo.sms.center.service.core.repository.mongo.SmsSettingRepo;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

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

    @PostMapping("test/get")
    @ApiOperation("测试接口-返回输入内容")
    public String get(@RequestBody String s){
        return s;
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
}
