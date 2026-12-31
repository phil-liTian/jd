package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.jibao.*;
import com.jd.mallcoo.custom.mp.contract.dto.xadyc.MemberDiscountListRequest;
import com.jd.mallcoo.custom.mpcore.service.custom.JiBaoService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

@RestController
@RequestMapping("JiBao")
public class JiBaoController extends BaseController {
    @Autowired
    private JiBaoService jiBaoService;

    @PostMapping("TaskGetResult")
    @CheckPermission(PermissionList.JBTaskGetResult)
    public BizResult<Pager<TaskGetResultResponse>> TaskGetResult(@RequestBody TaskGetResultRequest request) {
        return getResult(x -> jiBaoService.TaskGetResult(x), request);
    }
    @PostMapping("WeChatStepResult")
    @CheckPermission(PermissionList.JBWeChatStepResult)
    public BizResult<Pager<WeChatStepResultResponse>> WeChatStepResult(@RequestBody WeChatStepResultRequest request) {
        return getResult(x -> jiBaoService.WeChatStepResult(x), request);
    }
    @PostMapping("NewEnergyResult")
    @CheckPermission(PermissionList.JBNewEnergyResult)
    public BizResult<Pager<NewEnergyResultResponse>> NewEnergyResult(@RequestBody NewEnergyResultRequest request) {
        return getResult(x -> jiBaoService.NewEnergyResult(x), request);
    }
    @PostMapping("CarbonBonusAwardResult")
    @CheckPermission(PermissionList.JBCarbonBonusAwardResult)
    public BizResult<Pager<CarbonBonusAwardResultResponse>> CarbonBonusAwardResult(@RequestBody CarbonBonusAwardResultRequest request) {
        return getResult(x -> jiBaoService.CarbonBonusAwardResult(x), request);
    }
    @GetMapping("exportCarbonBonusAwardResult")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> exportMemberDiscountList(CarbonBonusAwardResultRequest request) throws Exception {
        return export(x->jiBaoService.CarbonBonusAwardResult(x),request,"低碳积分奖励记录");
    }
    @PostMapping("BrowseReceiveResult")
    @CheckPermission(PermissionList.JBBrowseReceiveResult)
    public BizResult<Pager<BrowseReceiveResultResponse>> BrowseReceiveResult(@RequestBody BrowseReceiveResultRequest request) {
        return getResult(x -> jiBaoService.BrowseReceiveResult(x), request);
    }

    @GetMapping("exportBrowseReceiveResult")
    @IgnoreResponseBodyAdvice
    public ResponseEntity<byte[]> exportBrowseReceiveResult(BrowseReceiveResultRequest request) throws Exception {
        return export(x->jiBaoService.BrowseReceiveResult(x),request,"低碳积分奖励记录");
    }

}
