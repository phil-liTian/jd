package com.jd.mallcoo.invoicecenter.host.open.controller;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.request.AliInvoiceSyncRequest;
import com.jd.mallcoo.invoicecenter.api.contract.request.SendEmailRequest;
import com.jd.mallcoo.invoicecenter.api.core.service.EmailService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:07
 * @desc : 文件描述
 */
@RestController
@Api(tags = "邮件发送服务")
@RequestMapping("/InvoiceEmail")
public class InvoiceEmailController {

    @Autowired
    private EmailService emailService;

    /**
     * 邮件发送
     * @param request
     * @return
     */
    @PostMapping("SendEmail")
    public BaseResult SendEmail(@RequestBody SendEmailRequest request){
        return emailService.sendEmail(request);
    }
}
