package com.jd.mallcoo.sms.center.host.openapi20.controller;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.openapi20.contract.request.youxuntong.PullReportRequest;
import com.jd.mallcoo.sms.center.service.contract.request.SendStatusReportRequest;
import com.jd.mallcoo.sms.center.service.core.service.SendRecordService;
import com.jd.mallcoo.sms.center.service.core.service.async.AsyncService;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/9/25
 */
@RestController
@RequestMapping("YouXunTong")
public class YouXunTongController {
    @Autowired
    private SendRecordService sendRecordService;

    @Autowired
    private AsyncService asyncService;

    @PostMapping("/marketing/pull/report")
    @ApiOperation("营销短信状态推送")
    public String videoPullReport(@RequestBody List<PullReportRequest> requests, @RequestParam(name = "mallId", required = false) String mallId) {
        try {
            if (CollectionUtils.isEmpty(requests)) {
                return "无数据";
            }
            asyncService.asyncDo(() -> {
                for (PullReportRequest request :
                        requests) {
                    SendStatusReportRequest sendStatusReportRequest = new SendStatusReportRequest();
                    //region 处理数据
                    try {
                        sendStatusReportRequest.setMallId(Long.parseLong(mallId));
                    } catch (Exception ex) {
                        sendStatusReportRequest.setMallId(0);
                    }
                    sendStatusReportRequest.setMobile(request.getPhone());
                    sendStatusReportRequest.setSupplier("优讯通");
                    sendStatusReportRequest.setThirdMsgId(request.getMsgid());
                    sendStatusReportRequest.setLength(1);
                    sendStatusReportRequest.setSuccess(request.getStatus().equals("0"));
                    sendStatusReportRequest.setReceiveTime(request.getTime());
                    sendStatusReportRequest.setType(2);
                    sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
                    sendStatusReportRequest.setErrorMessage(request.getWgcode()+":"+request.getDesc());
                    //endregion
                    sendRecordService.SendStatusReport_YouXunTong(sendStatusReportRequest);
                }
            });
            return "SUCCESS";
        } catch (Exception ex) {
            if (ex instanceof AllowException) {
                return ex.getMessage();
            }
            return ex.getMessage();
        }
    }

}
