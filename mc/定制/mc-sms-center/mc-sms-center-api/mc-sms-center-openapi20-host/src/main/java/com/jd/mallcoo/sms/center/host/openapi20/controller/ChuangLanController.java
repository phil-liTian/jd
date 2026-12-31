package com.jd.mallcoo.sms.center.host.openapi20.controller;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.openapi20.contract.request.chuanglan.PullReportRequest;
import com.jd.mallcoo.sms.center.openapi20.contract.request.chuanglan.VideoPullReportRequest;
import com.jd.mallcoo.sms.center.openapi20.contract.response.chuanglan.PullReportResponse;
import com.jd.mallcoo.sms.center.service.contract.request.SendStatusReportByAgainRequest;
import com.jd.mallcoo.sms.center.service.contract.request.SendStatusReportRequest;
import com.jd.mallcoo.sms.center.service.core.service.SendRecordService;
import com.jd.mallcoo.sms.center.service.core.service.async.AsyncService;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.*;

import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

/**
 * @author liuxiaoqing45
 * @date 2024-06-25
 */
@RestController
@RequestMapping("chuanglan")
public class ChuangLanController extends BaseController {

    @Autowired
    private SendRecordService sendRecordService;

    @Autowired
    private AsyncService asyncService;

    @GetMapping("/verify/pull/report")
    @ApiOperation("创蓝验证状态推送")
    public PullReportResponse verifyPullReport(@ModelAttribute PullReportRequest request) {
        try {
            //region 处理数据
            SendStatusReportRequest sendStatusReportRequest = new SendStatusReportRequest();
            try {
                var mallId = Long.parseLong(request.getMallId());
                sendStatusReportRequest.setMallId(mallId);
            } catch (Exception ex) {
                sendStatusReportRequest.setMallId(0);
            }
            sendStatusReportRequest.setMobile(request.getMobile());
            sendStatusReportRequest.setSupplier("创蓝");
            sendStatusReportRequest.setThirdMsgId(request.getMsgid());
            sendStatusReportRequest.setUid(request.getUid());
            sendStatusReportRequest.setLength(request.getLength());
            sendStatusReportRequest.setSuccess(request.getStatus().equals("DELIVRD"));
            sendStatusReportRequest.setErrorMessage(request.getStatusDesc());
            try {
                DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyMMddHHmmss");
                sendStatusReportRequest.setReceiveTime(LocalDateTime.parse(request.getNotifyTime(), formatter));
            } catch (Exception ex) {
            }
            sendStatusReportRequest.setType(1);
            sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
            //endregion
            sendRecordService.SendStatusReport(sendStatusReportRequest);
            return new PullReportResponse();
        } catch (Exception ex) {
            if (ex instanceof AllowException) {
                return new PullReportResponse();
            }
            //返回111111会重推
            return new PullReportResponse("111111");
        }
    }

    @GetMapping("/marketing/pull/report")
    @ApiOperation("创蓝验证状态推送")
    public PullReportResponse marketingPullReport(@ModelAttribute PullReportRequest request) {
        try {
            //region 处理数据
            SendStatusReportRequest sendStatusReportRequest = new SendStatusReportRequest();
            try {
                var mallId = Long.parseLong(request.getMallId());
                sendStatusReportRequest.setMallId(mallId);
            } catch (Exception ex) {
                sendStatusReportRequest.setMallId(0);
            }
            sendStatusReportRequest.setMobile(request.getMobile());
            sendStatusReportRequest.setSupplier("创蓝");
            sendStatusReportRequest.setThirdMsgId(request.getMsgid());
            sendStatusReportRequest.setUid(request.getUid());
            sendStatusReportRequest.setLength(request.getLength());
            sendStatusReportRequest.setSuccess(request.getStatus().equals("DELIVRD"));
            sendStatusReportRequest.setErrorMessage(request.getStatusDesc());
            try {
                DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyMMddHHmmss");
                sendStatusReportRequest.setReceiveTime(LocalDateTime.parse(request.getNotifyTime(), formatter));
            } catch (Exception ex) {
            }
            sendStatusReportRequest.setType(2);
            sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
            //endregion
            sendRecordService.SendStatusReport(sendStatusReportRequest);
            return new PullReportResponse();
        } catch (Exception ex) {
            if (ex instanceof AllowException) {
                return new PullReportResponse();
            }
            //返回111111会重推
            return new PullReportResponse("111111");
        }
    }

    @PostMapping("/video/pull/report")
    @ApiOperation("创蓝视频彩信状态推送")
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
                    sendStatusReportRequest.setMobile(request.getPhone());
                    sendStatusReportRequest.setSupplier("创蓝");
                    sendStatusReportRequest.setThirdMsgId(request.getBatchId());
                    sendStatusReportRequest.setLength(1);
                    sendStatusReportRequest.setSuccess(request.getDeliveryStatus().equals("1"));
                    if (clErrorCode.containsKey(request.getClErrorCode())) {
                        sendStatusReportRequest.setErrorMessage(clErrorCode.get(request.getClErrorCode()));
                    }
                    try {
                        // 将时间戳转换为Instant对象
                        Instant instant = Instant.ofEpochMilli(request.getCreateTime());

                        // 将Instant转换为LocalDateTime
                        LocalDateTime localDateTime = LocalDateTime.ofInstant(instant, ZoneId.systemDefault());

                        sendStatusReportRequest.setReceiveTime(localDateTime);
                    } catch (Exception ex) {
                    }
                    sendStatusReportRequest.setType(3);
                    sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
                    //endregion
                    sendRecordService.SendStatusReport(sendStatusReportRequest);
                }
            });
            return "ok";
        } catch (Exception ex) {
            if (ex instanceof AllowException) {
                return ex.getMessage();
            }
            return ex.getMessage();
        }
    }


    @GetMapping("/reAgain/verify/pull/report")
    @ApiOperation("创蓝验证状态推送")
    public PullReportResponse verifyPullReport_reAgain(@ModelAttribute PullReportRequest request) {
        try {
            //region 处理数据
            SendStatusReportByAgainRequest sendStatusReportRequest = new SendStatusReportByAgainRequest();
            try {
                var mallId = Long.parseLong(request.getMallId());
                sendStatusReportRequest.setMallId(mallId);
            } catch (Exception ex) {
                sendStatusReportRequest.setMallId(0);
            }
            sendStatusReportRequest.setMobile(request.getMobile());
            sendStatusReportRequest.setSupplier("创蓝");
            sendStatusReportRequest.setThirdMsgId(request.getMsgid());
            sendStatusReportRequest.setUid(request.getUid());
            sendStatusReportRequest.setLength(request.getLength());
            sendStatusReportRequest.setSuccess(request.getStatus().equals("DELIVRD"));
            sendStatusReportRequest.setErrorMessage(request.getStatusDesc());
            sendStatusReportRequest.setMsgId(request.getMessageCenter_MsgId());
            sendStatusReportRequest.setRePush(true);
            try {
                DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyMMddHHmmss");
                sendStatusReportRequest.setReceiveTime(LocalDateTime.parse(request.getNotifyTime(), formatter));
            } catch (Exception ex) {
            }
            sendStatusReportRequest.setType(1);
            sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
            //endregion
            sendRecordService.SendStatusReport_Again(sendStatusReportRequest);
            return new PullReportResponse();
        } catch (Exception ex) {
            if (ex instanceof AllowException) {
                return new PullReportResponse();
            }
            //返回111111会重推
            return new PullReportResponse("111111");
        }
    }

    @GetMapping("/reAgain/marketing/pull/report")
    @ApiOperation("创蓝验证状态推送")
    public PullReportResponse marketingPullReport_reAgain(@ModelAttribute PullReportRequest request) {
        try {
            //region 处理数据
            SendStatusReportByAgainRequest sendStatusReportRequest = new SendStatusReportByAgainRequest();
            try {
                var mallId = Long.parseLong(request.getMallId());
                sendStatusReportRequest.setMallId(mallId);
            } catch (Exception ex) {
                sendStatusReportRequest.setMallId(0);
            }
            sendStatusReportRequest.setMobile(request.getMobile());
            sendStatusReportRequest.setSupplier("创蓝");
            sendStatusReportRequest.setThirdMsgId(request.getMsgid());
            sendStatusReportRequest.setUid(request.getUid());
            sendStatusReportRequest.setLength(request.getLength());
            sendStatusReportRequest.setSuccess(request.getStatus().equals("DELIVRD"));
            sendStatusReportRequest.setErrorMessage(request.getStatusDesc());
            sendStatusReportRequest.setMsgId(request.getMessageCenter_MsgId());
            sendStatusReportRequest.setRePush(true);
            try {
                DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyMMddHHmmss");
                sendStatusReportRequest.setReceiveTime(LocalDateTime.parse(request.getNotifyTime(), formatter));
            } catch (Exception ex) {
            }
            sendStatusReportRequest.setType(2);
            sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
            //endregion
            sendRecordService.SendStatusReport_Again(sendStatusReportRequest);
            return new PullReportResponse();
        } catch (Exception ex) {
            if (ex instanceof AllowException) {
                return new PullReportResponse();
            }
            //返回111111会重推
            return new PullReportResponse("111111");
        }
    }

    @PostMapping("/reAgain/video/pull/report")
    @ApiOperation("创蓝视频彩信状态推送")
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
                    sendStatusReportRequest.setMobile(request.getPhone());
                    sendStatusReportRequest.setSupplier("创蓝");
                    sendStatusReportRequest.setThirdMsgId(request.getBatchId());
                    sendStatusReportRequest.setLength(1);
                    sendStatusReportRequest.setSuccess(request.getDeliveryStatus().equals("1"));
                    sendStatusReportRequest.setMsgId(request.getMessageCenter_MsgId());
                    sendStatusReportRequest.setRePush(true);
                    if (clErrorCode.containsKey(request.getClErrorCode())) {
                        sendStatusReportRequest.setErrorMessage(clErrorCode.get(request.getClErrorCode()));
                    }
                    try {
                        // 将时间戳转换为Instant对象
                        Instant instant = Instant.ofEpochMilli(request.getCreateTime());

                        // 将Instant转换为LocalDateTime
                        LocalDateTime localDateTime = LocalDateTime.ofInstant(instant, ZoneId.systemDefault());

                        sendStatusReportRequest.setReceiveTime(localDateTime);
                    } catch (Exception ex) {
                    }
                    sendStatusReportRequest.setType(3);
                    sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
                    //endregion
                    sendRecordService.SendStatusReport_Again(sendStatusReportRequest);
                }
            });
            return "ok";
        } catch (Exception ex) {
            if (ex instanceof AllowException) {
                return ex.getMessage();
            }
            return ex.getMessage();
        }
    }

    //region 特殊返回值判断
    private Map<String, String> clErrorCode = new ConcurrentHashMap<>() {
        {
            put("CL_0000", "成功");
            put("CL_1000", "失败");
            put("CL_1001", "黑名单");
            put("CL_1002", "通道错误");
            put("CL_1003", "超频");
            put("CL_1004", "内容存在敏感词或不符合规则");
            put("CL_1010", "短链获取失败");
            put("CL_1012", "平台黑名单");
            put("CL_1013", "平台通道错误");
            put("CL_1015", "平台地区屏蔽");
            put("CL_1016", "风险号码屏蔽");
            put("CL_1020", "禁用签名拦截");
            put("CL_1021", "反投诉策略拦截");
            put("CL_1023", "无效变量，变量字符不能大于20且变量中不能包含链接");
        }
    };
    //endregion
}
