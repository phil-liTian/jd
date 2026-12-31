package com.jd.mallcoo.sms.center.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.service.contract.request.SendSMSCodeRequest;
import com.jd.mallcoo.sms.center.service.contract.request.VerSMSCodeRequest;
import com.jd.mallcoo.sms.center.service.core.service.SmsVCodeService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-08-08
 */
@RestController
@Api(tags = "验证码")
public class SmsVCodeController {

    @Autowired
    private SmsVCodeService smsVCodeService;

    /**
     * 发送验证码
     * @param request
     * @return
     */
    @RequestMapping(value = "SmsVCode/SendSMSCode", method = RequestMethod.POST)
    public BizResult SendSMSCode(@RequestBody SendSMSCodeRequest request) {
        return smsVCodeService.SendSMSCode(request);
    }

    /**
     * 验证验证码
     * @param request
     * @return
     */
    @RequestMapping(value = "SmsVCode/VerSMSCode", method = RequestMethod.POST)
    public BizResult VerSMSCode(@RequestBody VerSMSCodeRequest request){
        return smsVCodeService.VerSMSCode(request);
    }
}
