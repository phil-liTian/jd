package com.jd.mallcoo.sms.center.host.service.controller;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.headerContext.HeaderContext;
import com.jd.mallcoo.sms.center.common.headerContext.HeaderContextUtil;
import com.jd.mallcoo.sms.center.service.contract.request.*;
import com.jd.mallcoo.sms.center.service.contract.response.*;
import com.jd.mallcoo.sms.center.service.core.service.SmsService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @author lxq
 * @date 2023-05-25
 */
@RestController
@Api(tags = "发送信息")
public class SmsController {
    @Autowired
    private SmsService smsService;


    /**
     * 发送验证短信
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/Send", method = RequestMethod.POST)
    @ApiOperation("发送验证短信")
    public SendResponse send(@RequestBody SendRequest request) {
        try {
            request.setSmsSendType(0);
            smsService.send(request,request.getSmsSendType());
            return new SendResponse();
        } catch (Exception ex) {
            try {
                if (ex instanceof AllowException || request.getE() == 1) {
                    return new SendResponse().SetException(ex);
                } else {
                    return new SendResponse().SetException("短信发送失败");
                }
            }catch (Exception subEx)
            {

            }

        }
        return new SendResponse().SetException("短信发送失败");
    }
    /**
     * 发送营销短信--单发营销通道
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/SendMu", method = RequestMethod.POST)
    @ApiOperation(" 发送营销短信--单发营销通道")
    public SendResponse sendMu(@RequestBody SendRequest request) {
        try {
            request.setSmsSendType(2);
            smsService.send(request,2);
            return new SendResponse();
        } catch (Exception ex) {
            try {
                if (ex instanceof AllowException || request.getE() == 1) {
                    return new SendResponse().SetException(ex);
                } else {
                    return new SendResponse().SetException("短信发送失败");
                }
            }catch (Exception subEx)
            {

            }

        }
        return new SendResponse().SetException("短信发送失败");
    }
    /**
     * 发送营销短信--营销短信通道
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/Sends", method = RequestMethod.POST)
    @ApiOperation("发送营销短信--营销短信通道")
    public SendResponse sends(@RequestBody SendRequest request)
    {
        try
        {
            smsService.sends(request);
            return new SendResponse();
        }
        catch (Exception ex)
        {
            try
            {
                //日志
                if (ex instanceof AllowException || request.getE() == 1)
                {
                    return new SendResponse().SetException(ex);
                }
                    else
                {
                    return new SendResponse().SetException("短信发送失败");
                }
            }
            catch (Exception subEx)
            {
                //日志
            }
        }
        return new SendResponse().SetException("短信发送失败");
    }

    /**
     * 发送彩信
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/SendMMS", method = RequestMethod.POST)
    @ApiOperation("发送彩信")
    public SendResponse SendMMS(@RequestBody MMSRequest request){
        try
        {
            smsService.SendMMS(request);
            return new SendResponse();
        }
        catch (Exception ex)
        {
            try
            {
                //日志
                if (ex instanceof AllowException || request.getE() == 1)
                {
                    return new SendResponse().SetException(ex);
                }
                else
                {
                    return new SendResponse().SetException("彩信发送失败");
                }
            }
            catch (Exception subEx)
            {
                //日志
            }
        }
        return new SendResponse().SetException("彩信发送失败");
    }
    /**
     * 获取营销短信配置列表
     * @return
     */
    @RequestMapping(value = "Sms/MulSettings", method = RequestMethod.POST)
    @ApiOperation("获取营销短信配置列表")
    public SendResponse mulSettings(){
        return smsService.mulSettings();
    }

    //region 视频彩信

    /**
     * 创建彩信模板
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/v3/CreateMMSTemplate", method = RequestMethod.POST)
    @ApiOperation("创建视频彩信模板")
    public MMSV2Response<CreateMMSTemplateResult> CreateMMSTemplateV3(@RequestBody CreateMMSTemplateRequest request)
    {
        if (CollectionUtils.isEmpty(request.getAttachments()))
        {
            return new MMSV2Response<CreateMMSTemplateResult>(0,"模板内容不能为空");
        }
        try
        {
            return smsService.CreateMMSTemplateV3(request);
        }
        catch (Exception ex)
        {
            return new MMSV2Response<CreateMMSTemplateResult>(0, ex.getMessage());
        }
    }

    /**
     * 发送视频彩信
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/v3/SendMMS", method = RequestMethod.POST)
    @ApiOperation("发送视频彩信")
    public  MMSV2Response<MMSV2SendResult> SendMMSV3(@RequestBody  MMSV2Request request)
    {
        try
        {
            return smsService.SendMMSV3(request);
        }
        catch (Exception ex)
        {
            return new MMSV2Response<MMSV2SendResult>(0, ex.getMessage());
        }
    }

    /**
     * 查询视频彩信模板状态
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/FindMMSTemplateStatus", method = RequestMethod.POST)
    @ApiOperation("查询视频彩信模板状态")
    public MMSV2Response<FindMMSTemplateStatusResult> FindMMSTemplateStatus(@RequestBody  FindMMSTemplateStatusRequest request)
    {
        try
        {
            return smsService.FindMMSTemplateStatus(request);
        }
        catch (Exception ex)
        {
            return new MMSV2Response<FindMMSTemplateStatusResult>(0, ex.getMessage());
        }
    }
    //endregion

    /**
     * 获取商场配置
     * @return
     */
    @RequestMapping(value = "Sms/GetMallSetting", method = RequestMethod.POST)
    @ApiOperation("获取某个商场的所有可用的短信配置")
    public SendResponse<MallSettingResult>  getMallSetting(@RequestBody MallSettingRequest request){
        return smsService.getMallSetting(request);
    }

    /**
     * 发送验证码
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/SendByAccount", method = RequestMethod.POST)
    @ApiOperation("选择账号发送短信")
    public  SendResponse sendByAccount(@RequestBody SendByAccountRequest request) {
        try {
            if(StringUtils.isEmpty(HeaderContextUtil.getProjectType())&&!StringUtils.isEmpty(request.getProjectType())){
                HeaderContext headerContext=HeaderContextUtil.getContext();
                headerContext.setProjectType(request.getProjectType());
                HeaderContextUtil.setContext(headerContext);
            }
            smsService.sendByAccount(request);
            return new SendResponse();
        } catch (Exception ex) {
            try {
                if (ex instanceof AllowException || request.getE() == 1) {
                    return new SendResponse().SetException(ex);
                } else {
                    return new SendResponse().SetException("短信发送失败");
                }
            }catch (Exception subEx)
            {

            }

        }
        return new SendResponse().SetException("短信发送失败");
    }

    //region tsp
    /**
     * tsp调用
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/Tsp/Send", method = RequestMethod.POST)
    @ApiOperation("tsp调用")
    public  SendResponse sendByTsp(@RequestBody SendByTspRequest request) {
        try {
            smsService.sendByTsp(request);
            return new SendResponse();
        } catch (Exception ex) {
            return new SendResponse().SetException(ex);
        }
    }

    /**
     * tsp调用(按照账号ID)
     *
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/Tsp/SendByAccount", method = RequestMethod.POST)
    @ApiOperation("tsp调用")
    public  SendResponse sendByAccountToTsp(@RequestBody SendByTspRequest request) {
        try {
            smsService.sendByAccountToTsp(request);
            return new SendResponse();
        } catch (Exception ex) {
            return new SendResponse().SetException(ex);
        }
    }

    /**
     *来源tsp的调用(彩信接入)
     */
    @RequestMapping(value = "Sms/Tsp/SendMMSV3", method = RequestMethod.POST)
    @ApiOperation("tsp调用")
    public  SendResponse  sendMMSV3ByTsp(@RequestBody SendByTspRequest request){
        try {
            smsService.SendMMSV3ByTsp(request);
            return new SendResponse();
        } catch (Exception ex) {
            return new SendResponse().SetException(ex);
        }
    }
    //endregion
    /**
     * 发送告警信息
     */
    @RequestMapping(value = "Sms/SendAlarm", method = RequestMethod.POST)
    @ApiOperation("发送告警信息")
    public   SendResponse  sendAlarm(@RequestBody SendAlarmRequest request){
        try {
            smsService.sendAlarm(request);
            return new SendResponse();
        } catch (Exception ex) {
            return new SendResponse().SetException(ex);
        }
    }

    /**
     *发送告警信息
     * @param request
     * @return
     */
    @RequestMapping(value = "Sms/sendAlarms", method = RequestMethod.POST)
    @ApiOperation("发送告警信息(批量)")
    public   SendResponse  sendAlarms(@RequestBody SendAlarmsRequest request){
        try {
            smsService.sendAlarms(request);
            return new SendResponse();
        } catch (Exception ex) {
            return new SendResponse().SetException(ex);
        }
    }
}
