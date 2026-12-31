package com.jd.mallcoo.sms.center.host.mp.controller;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.common.Pager;
import com.jd.mallcoo.sms.center.mp.contract.base.IdLongBaseRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.BrushingDataSmsBalanceNoticeRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.SmsBalanceNoticePageRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.UpdateBalanceNoticeRequest;
import com.jd.mallcoo.sms.center.mp.contract.request.UpdateNoticeStatusRequest;
import com.jd.mallcoo.sms.center.mp.contract.response.SmsBalanceNoticeDto;
import com.jd.mallcoo.sms.center.mp.core.client.mall.dto.GroupModel;
import com.jd.mallcoo.sms.center.mp.core.service.SmsBalanceNoticeService;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsBalanceNotice;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-01-23
 * 余额提醒
 */
@RestController
@Api(tags = "余额提醒")
@RequestMapping("SmsBalanceNotice")
public class SmsBalanceNoticeController {
    @Autowired
    private SmsBalanceNoticeService smsBalanceNoticeService;

    @RequestMapping(value = "/BrushingData", method = RequestMethod.POST)
    @ApiOperation("批量刷数据")
    public SmsBalanceNotice brushingData(@RequestBody BrushingDataSmsBalanceNoticeRequest request){
        return  smsBalanceNoticeService.brushingData(request);
    }

    /**
     * 获取余额提醒配置
     * @param request
     * @return
     */
    @RequestMapping(value = "/GetSmsBalanceNoticePage", method = RequestMethod.POST)
    @ApiOperation("获取余额提醒配置")
    public BizResult<Pager<SmsBalanceNoticeDto>> getSmsBalanceNoticePage(@RequestBody SmsBalanceNoticePageRequest request){
        return  smsBalanceNoticeService.getSmsBalanceNoticePage(request);
    }

    /**
     * 获取可余额通知的项目
     * @return
     */
    @RequestMapping(value = "/GetAllGroupMallList", method = RequestMethod.POST)
    @ApiOperation("获取可余额通知的项目")
    public BizResult<List<GroupModel>> getAllGroupMallList() {
        return  smsBalanceNoticeService.getAllGroupMallList();
    }


    @RequestMapping(value = "/UpdateSmsBalanceNoticeStatus", method = RequestMethod.POST)
    @ApiOperation("变更状态")
    public BizResult updateSmsBalanceNoticeStatus(@RequestBody UpdateNoticeStatusRequest request){
        return  smsBalanceNoticeService.updateSmsBalanceNoticeStatus(request);
    }

    /**
     * 获取通知详情
     * @return
     */

    @RequestMapping(value = "/GetBalanceNotice", method = RequestMethod.POST)
    @ApiOperation("获取通知详情")
    public BizResult<SmsBalanceNoticeDto> getBalanceNotice(@RequestBody IdLongBaseRequest request){
        return  smsBalanceNoticeService.getBalanceNotice(request);
    }

    /**
     * 更新通知配置
     * @param request
     * @return
     */
    @RequestMapping(value = "/UpdateBalanceNotice", method = RequestMethod.POST)
    @ApiOperation("更新通知配置")
    public BizResult updateBalanceNotice(@RequestBody UpdateBalanceNoticeRequest request){
        return  smsBalanceNoticeService.updateBalanceNotice(request);
    }
}
