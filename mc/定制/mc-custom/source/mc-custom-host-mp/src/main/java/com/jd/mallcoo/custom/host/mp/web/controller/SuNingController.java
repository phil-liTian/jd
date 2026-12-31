package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.ChangeStatusRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.suning.MemberTradeRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.suning.RecordOpLogDto;
import com.jd.mallcoo.custom.mp.contract.dto.suning.StackingCouponConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.suning.*;
import com.jd.mallcoo.custom.mpcore.service.custom.SuNingService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("SuNing")
@Api(tags = "苏宁集团相关定制")
public class SuNingController extends BaseController {

    @Autowired
    private SuNingService suNingService;

    @ApiOperation("券叠加配置列表")
    @RequestMapping(value = "/getStackingCouponConfigList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SuNing_StackingCouponConfig)
    public BizResult<Pager<StackingCouponConfigDto>> getStackingCouponConfigList(@RequestBody GetStackingCouponConfigListRequest request) {
        return getResult(x -> suNingService.getStackingCouponConfigList(x), request);
    }

    @ApiOperation("券叠加配置")
    @RequestMapping(value = "/getStackingCouponConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SuNing_StackingCouponConfig)
    public BizResult<StackingCouponConfigDto> getStackingCouponConfig(@RequestBody IdRequest request) {
        return getResult(x -> suNingService.getStackingCouponConfig(x), request);
    }

    @ApiOperation("保存券叠加配置")
    @RequestMapping(value = "/saveStackingCouponConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SuNing_StackingCouponConfig)
    public BizResult saveStackingCouponConfig(@RequestBody SaveStackingCouponConfigRequest request) {
        return suNingService.saveStackingCouponConfig(request);
    }

    @ApiOperation("修改券叠加配置状态")
    @RequestMapping(value = "/changeStackingCouponConfigStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SuNing_StackingCouponConfig)
    public BizResult changeStackingCouponConfigStatus(@RequestBody ChangeStatusRequest request) {
        return suNingService.changeStackingCouponConfigStatus(request);
    }

    @ApiOperation("会员消费记录")
    @RequestMapping(value = "/getMemberTradeRecordList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SuNing_MemberTradeRecord)
    public BizResult<Pager<MemberTradeRecordDto>> getMemberTradeRecordList(@RequestBody GetMemberTradeRecordListRequest request) {
        return getResult(x -> suNingService.getMemberTradeRecordList(x), request);
    }


    @ApiOperation("设置直接可退")
    @RequestMapping(value = "/setDirectRefund", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SuNing_MemberTradeRecord)
    public BizResult setDirectRefund(@RequestBody SetDirectRefundRequest request) {
        return suNingService.setDirectRefund(request);
    }

    @ApiOperation("订单日志")
    @RequestMapping(value = "/recordOpLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.SuNing_MemberTradeRecord)
    public BizResult<List<RecordOpLogDto>> recordOpLogs(@RequestBody RecordOpLogRequest request) {
        return suNingService.recordOpLogs(request);
    }
}
