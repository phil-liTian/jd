package com.jd.mallcoo.sms.center.host.openapi20.controller;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.openapi20.contract.request.shangxintong.VideoPullReportRequest;
import com.jd.mallcoo.sms.center.service.contract.request.SendStatusReportByAgainRequest;
import com.jd.mallcoo.sms.center.service.contract.request.SendStatusReportRequest;
import com.jd.mallcoo.sms.center.service.core.service.SendRecordService;
import com.jd.mallcoo.sms.center.service.core.service.async.AsyncService;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

/**
 * @author liuxiaoqing45
 * @date 2024-11-11
 */
@RestController
@RequestMapping("ShangXinTong")
public class ShangXinTongController {


    @Autowired
    private SendRecordService sendRecordService;

    @Autowired
    private AsyncService asyncService;
    @PostMapping("/video/pull/report")
    @ApiOperation("视频彩信状态推送")
    public String videoPullReport(@RequestBody List<VideoPullReportRequest> requests, @RequestParam(name = "mallId", required = false) String mallId) {
        try {
            if (CollectionUtils.isEmpty(requests)) {
                return "无数据";
            }
            asyncService.asyncDo(() -> {
                for (VideoPullReportRequest request :
                        requests) {
                    SendStatusReportRequest sendStatusReportRequest = new SendStatusReportRequest();
                    //region 处理数据
                    try {
                        sendStatusReportRequest.setMallId(Long.parseLong(mallId));
                    } catch (Exception ex) {
                        sendStatusReportRequest.setMallId(0);
                    }
                    sendStatusReportRequest.setMobile(request.getMobile());
                    sendStatusReportRequest.setSupplier("商信通");
                    sendStatusReportRequest.setThirdMsgId(request.getMsgId());
                    sendStatusReportRequest.setLength(1);
                    sendStatusReportRequest.setSuccess(request.getErrorCode().equals("2"));
                    sendStatusReportRequest.setReceiveTime(request.getReportTime());
                    sendStatusReportRequest.setType(3);
                    sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
                    if (clErrorCode.containsKey(request.getErrorDesc())) {
                        sendStatusReportRequest.setErrorMessage(request.getErrorDesc()+":"+clErrorCode.get(request.getErrorDesc()));
                    }else{
                        sendStatusReportRequest.setErrorMessage(request.getErrorDesc());
                    }
                    //endregion
                    sendRecordService.SendStatusReport(sendStatusReportRequest);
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

    private Map<String, String> clErrorCode = new ConcurrentHashMap<>() {
        {
            put("10000", "黑名单");
            put("MA:0028", "黑名单");
            put("MA:0020", "触发关键字自动驳回");
            put("MA:0022", "超限");
            put("MA:0030", "审核驳回");
            put("MA:0098", "模板驳回");
            put("MA:0094", "内容里有特殊字符或者空格");
            put("MA:0096", "携号转网/号段不支持/发送无对应的通道");
            put("5", "黑名单或者终端问题");
            put("8", "移动平台超频次");
            put("66", "普通任务发的变量模板，模版与实际下发不符");
            put("89", "变量模版与普通任务不匹配/模板编号不存在");
            put("112", "普通模版创新建变量任务");
            put("102", "发送元素和模板变量元素不匹配");
            put("2", "黑名单/终端问题");
            put("99", "黑名单");
            put("MI:0004", "终端问题");
            put("MI:0008", "终端问题");
            put("MI:0024", "终端问题");
            put("MK:0001", "终端问题");
            put("MK:0006", "终端问题");
            put("MK:0012", "终端问题");
            put("MK:0036", "终端问题");
            put("EXPIRED", "终端问题");
            put("IC:0055", "终端问题");
            put("MI:0005", "终端问题");
            put("MI:0011", "终端问题");
            put("MI:0012", "终端问题");
            put("MI:0013", "终端问题");
            put("MI:0029", "终端问题");
            put("MK:0005", "终端问题");
            put("MK:0029", "终端问题");
            put("MN:0001", "终端问题");
            put("MN:0029", "终端问题");
            put("REJECTD", "终端问题");
            put("UNDELIV", "终端问题");
            put("MA:0051", "终端问题");
            put("MN:0011", "终端问题");
            put("MN:0013", "终端问题");
            put("DB:0141", "终端问题");
            put("MK:0022", "终端问题");
            put("MA:0021", "终端问题");
            put("MC:0055", "终端问题");
            put("MK:0004", "终端问题");
            put("MK:0013", "终端问题");
            put("MK:0011", "终端问题");
            put("nosend", "终端问题");
            put("MI:0017", "终端问题");
            put("MN:0174", "终端问题");
            put("DB:0164", "黑名单");
            put("MK:0660", "终端问题");
            put("IB:0008", "超限");
            put("MI:0010", "终端问题");
            put("MI:0099", "终端问题");
            put("MN:0036", "终端问题");
            put("SIGFAIL", "终端问题");
            put("MN:0017", "手机内存满");
            put("10003", "黑名单");
            put("LJ:001", "内容不符");
            put("4001", "内容不符");
            put("UNDELIVRD", "终端问题");
            put("50001", "黑名单");
            put("50000", "终端问题");
            put("50005", "终端问题");
            put("1002", "模板设置问题");
            put("50012", "终端问题");
        }
    };

    @PostMapping("/reAgain/video/pull/report")
    @ApiOperation("视频彩信状态推送")
    public String videoPullReport_reAgain(@RequestBody List<VideoPullReportRequest> requests, @RequestParam(name = "mallId", required = false) String mallId) {
        try {
            if (CollectionUtils.isEmpty(requests)) {
                return "无数据";
            }
            asyncService.asyncDo(() -> {
                for (VideoPullReportRequest request :
                        requests) {
                    SendStatusReportByAgainRequest sendStatusReportRequest = new SendStatusReportByAgainRequest();
                    //region 处理数据
                    try {
                        sendStatusReportRequest.setMallId(Long.parseLong(mallId));
                    } catch (Exception ex) {
                        sendStatusReportRequest.setMallId(0);
                    }
                    sendStatusReportRequest.setMobile(request.getMobile());
                    sendStatusReportRequest.setSupplier("商信通");
                    sendStatusReportRequest.setThirdMsgId(request.getMsgId());
                    sendStatusReportRequest.setLength(1);
                    sendStatusReportRequest.setSuccess(request.getErrorCode().equals("2"));
                    sendStatusReportRequest.setReceiveTime(request.getReportTime());
                    sendStatusReportRequest.setType(3);
                    sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
                    if (clErrorCode.containsKey(request.getErrorDesc())) {
                        sendStatusReportRequest.setErrorMessage(request.getErrorDesc()+":"+clErrorCode.get(request.getErrorDesc()));
                    }else{
                        sendStatusReportRequest.setErrorMessage(request.getErrorDesc());
                    }
                    sendStatusReportRequest.setMsgId(request.getMessageCenter_MsgId());
                    sendStatusReportRequest.setRePush(true);
                    //endregion
                    sendRecordService.SendStatusReport_Again(sendStatusReportRequest);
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
