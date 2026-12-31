package com.jd.mallcoo.sms.center.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.service.core.service.SendRecordService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-08-27
 */
@RestController
@Api(tags = "余额提醒")
@RequestMapping("SendRecord")
public class SendRecordController {

    @Autowired
    private SendRecordService sendRecordService;
    //region 定时程序（调用接口之后，四天没回调就自行回调）

    @RequestMapping(value = "PushMqNoticeJob", method = RequestMethod.POST)
    @ApiOperation("补偿发送结果的推送")
    public BizResult sendSMSStatusNoticeJob() {
        return sendRecordService.sendSMSStatusNoticeJob();
    }
    //endregion

}
