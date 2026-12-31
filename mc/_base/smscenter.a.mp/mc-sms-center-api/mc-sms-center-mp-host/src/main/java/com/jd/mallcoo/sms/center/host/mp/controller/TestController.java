package com.jd.mallcoo.sms.center.host.mp.controller;

import com.jd.mallcoo.sms.center.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.sms.center.mp.core.client.dto.BaseResponse;
import com.jd.mallcoo.sms.center.mp.core.client.smsCenter.SmsCenterClient;
import com.jd.mallcoo.sms.center.mp.core.client.smsCenter.dto.SendRequest;
import com.jd.mallcoo.sms.center.mp.core.client.smsCenter.dto.SendResponse;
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
    private  SmsCenterClient smsCenterClient;
    @GetMapping("test/invoke")
    @IgnoreResponseBodyAdvice
    @ApiOperation("测试接口")
    public String test() {
        return LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
    }


    /**
     *
     * @param request
     * @return
     */
    @PostMapping("test/send")
    @ApiOperation("发送短信")
    public SendResponse send(@RequestBody SendRequest request){
         return smsCenterClient.send(request);
    }

    /**
     *service 中的test/invoke
     * @return
     */
    @GetMapping("test/ServiceInvoke")
    @ApiOperation("发送短信")
    @IgnoreResponseBodyAdvice
    public BaseResponse<String> serviceInvoke(){
        return smsCenterClient.invoke();
    }
}
