package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.ChangeStatusRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.message.*;
import com.jd.mallcoo.custom.mp.contract.request.message.*;
import com.jd.mallcoo.custom.mpcore.service.message.MessageService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("Message")
@Api(tags = "消息推送相关定制")
public class MessageController extends BaseController {
    @Autowired
    private MessageService messageService;


    @ApiOperation("客户经理通知列表")
    @RequestMapping(value = "/getAMNotifySettingList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XingHe_AMNotifySettingView)
    public BizResult<Pager<AMNotifySettingDto>> getAMNotifySettingList(@RequestBody getAMNotifySettingListRequest request) {
        return getResult(x -> messageService.getAMNotifySettingList(x), request);
    }

    @ApiOperation("查询客户经理通知")
    @RequestMapping(value = "/getAMNotifySetting", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XingHe_AMNotifySettingView)
    public BizResult<AMNotifySettingEditDto> getAMNotifySetting(@RequestBody IdRequest request) {
        return messageService.getAMNotifySetting(request);
    }

    @ApiOperation("修改客户经理通知状态")
    @RequestMapping(value = "/changeAMNotifySettingStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XingHe_AMNotifySettingManage)
    public BizResult changeAMNotifySettingStatus(@RequestBody ChangeStatusRequest request) {
        return messageService.changeAMNotifySettingStatus(request);
    }

    @ApiOperation("新增客户经理通知")
    @PostMapping(value = "/postAMNotifySetting")
    @CheckPermission(PermissionList.XingHe_AMNotifySettingManage)
    public BizResult postAMNotifySetting(@RequestBody postAMNotifySettingRequest request) {
        return messageService.postAMNotifySetting(request);
    }

    @ApiOperation("删除通知对象")
    @PostMapping(value = "/delNotifyRecipient")
    @CheckPermission(PermissionList.XingHe_AMNotifySettingManage)
    public BizResult delNotifyRecipient(@RequestBody delNotifyRecipientRequest request) {
        return messageService.delNotifyRecipient(request);
    }

    @ApiOperation("查询客服经理")
    @RequestMapping(value = "/getAccountManagers", method = RequestMethod.POST)
    public BizResult<List<AccountManagerDto>> getAccountManagers(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> messageService.getAccountManagers(x), request);
    }

    @ApiOperation("查询企微账号")
    @RequestMapping(value = "/getWeComAccounts", method = RequestMethod.POST)
    public BizResult<List<WeComAccountDto>> getWeComAccounts(@RequestBody getWeComAccountRequest request) {
        return getResult(x -> messageService.getWeComAccounts(x), request);
    }

    @ApiOperation("页面初始化数据")
    @RequestMapping(value = "/getInitSettingData", method = RequestMethod.POST)
    public BizResult<InitSettingDataDto> getInitSettingData(@RequestBody BaseMallIDRequest request) {
        return messageService.getInitSettingData(request);
    }

    @ApiOperation("通知记录")
    @RequestMapping(value = "/getNotifyRecordList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XingHe_AMNotifyRecord)
    public BizResult<Pager<NotifyRecordDto>> getNotifyRecordList(@RequestBody getNotifyRecordListRequest request) {
        return getResult(x -> messageService.getNotifyRecordList(x), request);
    }
}
