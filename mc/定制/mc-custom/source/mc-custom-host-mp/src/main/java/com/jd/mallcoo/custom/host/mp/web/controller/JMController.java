package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.jm.*;
import com.jd.mallcoo.custom.mp.contract.request.huiju.GetReceiveAggregationRequest;
import com.jd.mallcoo.custom.mp.contract.response.huiju.ServiceAggregationResponse;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoToPeopleRes;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYCarOwnerInfoRes;
import com.jd.mallcoo.custom.mpcore.service.custom.HuiJuService;
import com.jd.mallcoo.custom.mpcore.service.custom.JinMaoService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;

@RestController
@RequestMapping("/JM")
@Api(tags = "金茂相关定制接口")
public class JMController extends BaseController {

    @Autowired
    private JinMaoService jinMaoService;

    @ApiOperation("查询配置日期")
    @PostMapping(value = "/getActivationTime")
    @CheckPermission(PermissionList.JM_JBConfig)
    public BizResult<ActivationTimeResponse> getActivationTime(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> jinMaoService.getActivationTime(x), request);
    }


    @ApiOperation("保存配置日期")
    @PostMapping(value = "/saveActivationTime")
    @CheckPermission(PermissionList.JM_JBConfig)
    public BizResult<Boolean> saveActivationTime(@RequestBody SaveActivationTimeRequest request) {
        return getResult(x -> jinMaoService.saveActivationTime(x), request);
    }


    @ApiOperation("转换记录")
    @PostMapping(value = "/bonusConvertRecord")
    @CheckPermission(PermissionList.JM_ConvertRecord)
    public BizResult<Pager<BonusConvertRecordResponse>> bonusConvertRecord(@RequestBody BonusConvertRecordRequest request) {
        return getResult(x -> jinMaoService.bonusConvertRecord(x), request);
    }

    @ApiOperation("导出转换记录")
    @GetMapping(value = "/ExportbonusConvertRecord")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.JM_ConvertRecord)
    public ResponseEntity<byte[]> ExportbonusConvertRecord(BonusConvertRecordRequest request) throws Exception {
        request.cancelPage();
        var data = jinMaoService.bonusConvertRecord(request).getData();
        String mallname = "";
        if (data.size() > 0) {
            mallname = data.get(0).getMallName();
        }
        return export(data, BonusConvertRecordResponse.class, String.format("%s-积分转换金贝记录", mallname));
    }


    @ApiOperation("积分动作枚举映射")
    @PostMapping(value = "/jmBounActionMappingList")
    @CheckPermission(PermissionList.JM_BonusActionMapping)
    public BizResult<Pager<JmBounActionMappingListResponse>> jmBounActionMappingList(@RequestBody JmBounActionMappingListRequest request) {
        return getResult(x -> jinMaoService.jmBounActionMappingList(x), request);
    }

    @ApiOperation("导出积分动作枚举映射")
    @GetMapping(value = "/jmBounActionMappingListExport")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.JM_BonusActionMapping)
    public ResponseEntity<byte[]> jmBounActionMappingListExport(JmBounActionMappingListRequest request) throws Exception {
        request.cancelPage();
        var data = jinMaoService.jmBounActionMappingList(request).getData();
        return export(data, JmBounActionMappingListResponse.class, String.format("猫酷积分动作映射"));
    }

    @ApiOperation("保存映射")
    @PostMapping(value = "/saveBounActionMapping")
    @CheckPermission(PermissionList.JM_BonusActionMapping)
    public BizResult<Boolean> saveBounActionMapping(@RequestBody SaveBounActionMappingRequest request) {
        return getResult(x -> jinMaoService.saveBounActionMapping(x), request);
    }

    @ApiOperation("添加枚举配置")
    @PostMapping(value = "/addBounActionMapping")
    @CheckPermission(PermissionList.JM_AddBonusActionMapping)
    public BizResult<Boolean> addBounActionMapping(@RequestBody AddBounActionMappingRequest request) {
        return getResult(x -> jinMaoService.addBounActionMapping(x), request);
    }


    @PostMapping(value = "/ctegoryMappingList")
//    @CheckPermission(PermissionList.JM_AddBonusActionMapping)
    public BizResult<com.jd.mallcoo.contract.Pager<CtegoryMappingListResponse>> ctegoryMappingList(@RequestBody CtegoryMappingListRequest request) {
        return getResult(x -> jinMaoService.ctegoryMappingList(x), request);
    }

    @PostMapping(value = "/changeCtegoryMapping")
//    @CheckPermission(PermissionList.JM_AddBonusActionMapping)
    public BizResult<Boolean> changeCtegoryMapping(@RequestBody ChangeCtegoryMappingRequest request) {
        return getResult(x -> jinMaoService.changeCtegoryMapping(x), request);
    }

    @PostMapping(value = "/delJMCategoryMap")
//    @CheckPermission(PermissionList.JM_AddBonusActionMapping)
    public BizResult<Boolean> delJMCategoryMap(@RequestBody IdRequest request) {
        return getResult(x -> jinMaoService.delJMCategoryMap(x), request);
    }
}
