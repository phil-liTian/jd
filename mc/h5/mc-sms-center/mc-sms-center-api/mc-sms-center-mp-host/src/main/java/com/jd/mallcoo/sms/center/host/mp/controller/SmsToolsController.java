package com.jd.mallcoo.sms.center.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.mp.core.client.smsCenter.SmsCenterClient;
import com.jd.mallcoo.sms.center.mp.core.client.smsCenter.dto.SendRequest;
import com.jd.mallcoo.sms.center.mp.core.client.smsCenter.dto.SendResponse;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2023-12-05
 */
@RestController
@Api(tags = "短信工具")
@RequestMapping("SmsTools")
public class SmsToolsController {
    @Autowired
    private SmsCenterClient smsCenterClient;
    /**
     *
     * @param request
     * @return
     */
    @PostMapping("Send")
    @ApiOperation("发送短信")
    @CheckPermission(value = "ManageSmsSetting")
    public SendResponse send(@RequestBody SendRequest request){
        if(request.getSmsSendType()== SmsSendTypeEnum.VERIFY_SMS.getCode()){
            return smsCenterClient.send(request);
        }else  if(request.getSmsSendType()== SmsSendTypeEnum.MARKETING_SMS.getCode()){
            return smsCenterClient.sends(request);
        }else if(request.getSmsSendType()== SmsSendTypeEnum.SINGLE_MARKETING_SMS.getCode()){
            return smsCenterClient.sendMu(request);
        }else{
            SendResponse sendResponse=new SendResponse();
            sendResponse.setCode(0);
            sendResponse.setMessage("参数异常");
            return sendResponse;
        }
    }
}
