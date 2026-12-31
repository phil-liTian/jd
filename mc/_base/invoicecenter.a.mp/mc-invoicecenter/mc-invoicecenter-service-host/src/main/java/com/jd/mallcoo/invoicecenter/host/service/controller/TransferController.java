package com.jd.mallcoo.invoicecenter.host.service.controller;

import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.service.contract.request.MailSendResultRequest;
import com.jd.mallcoo.invoicecenter.service.core.service.TransferService;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.concurrent.CompletableFuture;

/**
 * @author : penghaiqing3
 * @date : 2023/10/27 15:33
 * @desc : 发送邮件、微信插卡、上传文件
 */
@RestController
@Api(tags = "发送邮件、微信插卡、上传文件")
@RequestMapping("/Transfer")
public class TransferController {
    @Autowired
    private TransferService transferService;

    /**
     * 发送邮件
     * @return
     */
    @PostMapping("SendEmail")
    public BaseResult SendEmail(){
        CompletableFuture.runAsync(()->{
            transferService.timedSend();
        });
        return BaseResultUtil.success();
    }

    /**
     * 更新邮件发送状态
     * @return
     */
    @PostMapping("UpdateEmailStatus")
    public BaseResult UpdateEmailStatus(@RequestBody MailSendResultRequest request){
        return transferService.updateEmailStatus(request);
    }

    /**
     * 插卡服务
     * @return
     */
    @PostMapping("InsertCard")
    public BaseResult InsertCard(){
        CompletableFuture.runAsync(()->{
            transferService.timedInsertCard();
        });
        return BaseResultUtil.success();
    }
}
