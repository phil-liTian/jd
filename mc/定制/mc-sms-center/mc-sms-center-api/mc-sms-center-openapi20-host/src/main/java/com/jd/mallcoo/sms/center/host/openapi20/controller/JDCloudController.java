package com.jd.mallcoo.sms.center.host.openapi20.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.openapi20.contract.request.jdcloub.PullReportRequest;
import com.jd.mallcoo.sms.center.service.contract.request.SendStatusReportByAgainRequest;
import com.jd.mallcoo.sms.center.service.contract.request.SendStatusReportRequest;
import com.jd.mallcoo.sms.center.service.core.service.SendRecordService;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author liuxiaoqing45
 * @date 2024-06-27
 */
@RestController
@RequestMapping("jdCloud")
public class JDCloudController extends BaseController {
    @Autowired
    private SendRecordService sendRecordService;
    /**
     * 京东云短信状态推送
     * @param request
     * @return
     */
    @PostMapping("/pull/report")
    @ApiOperation("京东云短信状态推送")
    public ResultVO pullReport(@RequestBody PullReportRequest request){
        try {
            //region 处理数据
            SendStatusReportRequest sendStatusReportRequest = new SendStatusReportRequest();
            if(request.getMallId()==null){
                sendStatusReportRequest.setMallId(0);
            }else{
                sendStatusReportRequest.setMallId(request.getMallId());
            }
            sendStatusReportRequest.setMobile(request.getPhone());
            sendStatusReportRequest.setSupplier("京东短信云");
            sendStatusReportRequest.setThirdMsgId(request.getReqID());
            sendStatusReportRequest.setUid("");
            sendStatusReportRequest.setLength(1);
            sendStatusReportRequest.setSuccess(request.getResult()==1);
            sendStatusReportRequest.setErrorMessage(request.getResultMsg());
            sendStatusReportRequest.setReceiveTime(request.getReceiveTime());
            if(request.getSmsType()==1||request.getSmsType()==3){
                sendStatusReportRequest.setType(1);
                return new ResultVO(1,"验证短信不需要回调");
            }else if(request.getSmsType()==2||request.getSmsType()==4){
                sendStatusReportRequest.setType(2);
            }else if(request.getSmsType()==5){
                sendStatusReportRequest.setType(3);
            }
            //endregion
            sendRecordService.SendStatusReport(sendStatusReportRequest);
            return new ResultVO();
        } catch (Exception ex) {
            return new ResultVO();
        }
    }

    /**
     * 京东云短信状态推送
     * @param request
     * @return
     */
    @PostMapping("/reAgain/pull/report")
    @ApiOperation("京东云短信状态推送")
    public ResultVO pullReport_reAgain(@RequestBody PullReportRequest request){
        try {
            //region 处理数据
            SendStatusReportByAgainRequest sendStatusReportRequest = new SendStatusReportByAgainRequest();
            if(request.getMallId()==null){
                sendStatusReportRequest.setMallId(0);
            }else{
                sendStatusReportRequest.setMallId(request.getMallId());
            }
            sendStatusReportRequest.setMobile(request.getPhone());
            sendStatusReportRequest.setSupplier("京东短信云");
            sendStatusReportRequest.setThirdMsgId(request.getReqID());
            sendStatusReportRequest.setUid("");
            sendStatusReportRequest.setLength(1);
            sendStatusReportRequest.setSuccess(request.getResult()==1);
            sendStatusReportRequest.setErrorMessage(request.getResultMsg());
            sendStatusReportRequest.setReceiveTime(request.getReceiveTime());
            if(request.getSmsType()==1||request.getSmsType()==3){
                sendStatusReportRequest.setType(1);
                return new ResultVO(1,"验证短信不需要回调");
            }else if(request.getSmsType()==2||request.getSmsType()==4){
                sendStatusReportRequest.setType(2);
            }else if(request.getSmsType()==5){
                sendStatusReportRequest.setType(3);
            }
            sendStatusReportRequest.setMsgId(request.getMessageCenter_MsgId());
            sendStatusReportRequest.setRePush(true);
            sendStatusReportRequest.setThirdParameter(JsonUtil.obj2String(request));
            //endregion
            sendRecordService.SendStatusReport_Again(sendStatusReportRequest);
            return new ResultVO();
        } catch (Exception ex) {
            return new ResultVO();
        }
    }
}
