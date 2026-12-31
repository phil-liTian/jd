package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.ifc.*;
import com.jd.mallcoo.custom.mp.contract.response.ifc.VenueModelResponse;
import com.jd.mallcoo.custom.mp.contract.response.ifc.VenueOrderModelResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.IFCService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

@RestController
@RequestMapping("/IFC")
@Api(tags = "IFC-MP接口")
public class IFCMPController extends BaseController {
    @Autowired
    private IFCService ifcService;

    //region 场馆配置
    @ApiOperation("VIC场馆列表")
    @RequestMapping(value = "/GetVenueList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFC_VenueList)
    public BizResult<Pager<VenueModelResponse>> getVenueList(@RequestBody GetVenueListRequest request) {
        return getResult(x -> ifcService.getVenueList(x), request);
    }

    @ApiOperation("VIC场馆详情")
    @RequestMapping(value = "/GetVenueDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFC_VenueList)
    public BizResult<VenueModelResponse> getVenueDetail(@RequestBody IdRequest request) {
        return getResult(x -> ifcService.getVenueDetail(x), request);
    }

    @ApiOperation("保存VIC场馆配置")
    @RequestMapping(value = "/SaveVenueConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFC_VenueList)
    public BizResult<Boolean> saveVenueConfig(@RequestBody SaveVenueDetailRequest request) {
        return getResult(x -> ifcService.saveVenueConfig(x), request);
    }

    @ApiOperation("更新场馆权重")
    @RequestMapping(value = "/UpdateVenueRank", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFC_VenueList)
    public BizResult<Boolean> updateVenueRank(@RequestBody UpdateVenueStatusRequest request){
        return getResult(x -> ifcService.updateVenueRank(x), request);
    }

    @ApiOperation("修改场馆状态")
    @RequestMapping(value = "/ChangeVenueStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFC_VenueList)
    public BizResult<Boolean> changeVenueStatus(@RequestBody @Valid UpdateVenueStatusRequest request){
        return getResult(x -> ifcService.changeVenueStatus(x), request);
    }

    //endregion

    //region 场馆订单
    @ApiOperation("VIC场馆订单列表")
    @RequestMapping(value = "/GetVenueOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFC_VenueOrderList)
    public BizResult<Pager<VenueOrderModelResponse>> getVenueOrderList(@RequestBody GetVenueOrderListRequest request) {
        return getResult(x -> ifcService.getVenueOrderList(x), request);
    }


    @ApiOperation("导出订单列表")
    @GetMapping("/ExportVenueOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.IFC_VenueOrderExport)
    public ResponseEntity<byte[]> exportVenueOrderList(GetVenueOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = ifcService.getVenueOrderList(request).getData();
        String fileName = "VIC场馆订单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, VenueOrderModelResponse.class, fileName);
    }

    @ApiOperation("查看订单备注")
    @RequestMapping(value = "/GetVenueOrderRemark", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFC_VenueOrderList)
    public BizResult<VenueOrderModelResponse> getVenueOrderRemark(@RequestBody IdRequest request) {
        return getResult(x -> ifcService.getVenueOrderRemark(x), request);
    }

    //订单审核驳回接口
    @ApiOperation("修改VIC场馆订单状态")
    @RequestMapping(value = "/ChangeVenueOrderStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFC_VenueOrderList)
    public BizResult<Boolean> changeVenueOrderStatus(@RequestBody UpdateVenueOrderStatusRequest request) {
        return getResult(x -> ifcService.changeVenueOrderStatus(x), request);
    }


    //endregion

    //region 北京IFC员工认证
    /**
     * 分页获取数据
     * @return
     */
    @ApiOperation("分页获取数据")
    @RequestMapping(value = "/GetStafferPageList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.IFC_StafferPageList)
    public BizResult getStafferPageList(@RequestBody StafferPageRequest request){
        return ifcService.getStafferPageList(request);
    }
    //endregion


}
