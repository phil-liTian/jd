package com.jd.mallcoo.sms.center.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.mp.contract.base.IdStringBaseRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.*;
import com.jd.mallcoo.sms.center.mp.contract.response.BaseSmsSettingDto;
import com.jd.mallcoo.sms.center.mp.contract.response.SmsSettingDto;
import com.jd.mallcoo.sms.center.mp.core.service.SmsSettingService;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.security.NoSuchAlgorithmException;

/**
 * @author lxq
 * @date 2023-04-25
 */
@RestController
@Api(tags = "短信配置")
@RequestMapping("SmsSetting")
public class SmsSettingController {
    @Autowired
    private SmsSettingService smsSettingService;

    /**
     * 分页获取短信配置
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetSmsSettingPage", method = RequestMethod.POST)
    @ApiOperation("分页获取短信配置")
    @CheckPermission(value = "SmsSetting")
    public BizResult<Pager<BaseSmsSettingDto>> getSmsSettingPage(@RequestBody SmsSettingPageRequest request){
        return  smsSettingService.getSmsSettingPage(request);
    }

    /**
     * 获取短信配置详情
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetSmsSetting", method = RequestMethod.POST)
    @ApiOperation("获取短信配置详情")
    public BizResult<SmsSettingDto> getSmsSetting(@RequestBody IdStringBaseRequest request){
        return  smsSettingService.getSmsSetting(request);
    }

    /**
     * 更新短信配置
     * @param request
     * @return
     */
    @RequestMapping(value = "/UpdateSmsSetting", method = RequestMethod.POST)
    @ApiOperation("更新短信配置")
    @CheckPermission(value = "ManageSmsSetting")
    public BizResult updateSmsSetting(@RequestBody UpdateSmsSettingRequest request){
        return  smsSettingService.updateSmsSetting(request);
    }

    /**
     * 更新短信配置状态
     * @return
     */
    @RequestMapping(value = "/UpdateSmsSettingStatus", method = RequestMethod.POST)
    @ApiOperation("更新状态")
    @CheckPermission(value = "ManageSmsSetting")
    public BizResult updateSmsSettingStatus(@RequestBody UpdateSmsSettingStatusRequest request){
        return  smsSettingService.updateSmsSettingStatus(request);
    }

    /**
     * 快捷配置
     * @return
     */
    @RequestMapping(value = "/UpdateShortcutSmsSetting", method = RequestMethod.POST)
    @ApiOperation("快捷配置")
    @CheckPermission(value = "ManageSmsSetting")
    public BizResult updateShortcutSmsSetting(@RequestBody UpdateShortcutSmsSettingRequest request) throws NoSuchAlgorithmException {
        return  smsSettingService.updateShortcutSmsSetting(request);
    }


    @RequestMapping(value = "/BrushingData", method = RequestMethod.POST)
    @ApiOperation("批量刷数据")
    public SmsSetting brushingData(@RequestBody  BrushingDataRequest request){
        return  smsSettingService.brushingData(request);
    }
}
