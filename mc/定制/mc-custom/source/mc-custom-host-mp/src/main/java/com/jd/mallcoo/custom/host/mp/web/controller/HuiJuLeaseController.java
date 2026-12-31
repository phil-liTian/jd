package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.hjlease.*;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseItemDetailResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseItemResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseOrderResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.HuiJuLeaseService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@RestController
@RequestMapping("/HJLease")
@Api(tags = "荟聚物品租借MP相关定制接口")
public class HuiJuLeaseController extends BaseController{

    @Autowired
    private HuiJuLeaseService huiJuLeaseService;


    //region 物品配置
    @ApiOperation("查询租借物品列表")
    @RequestMapping(value = "/GetLeaseItemList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_LEASE_LIST)
    public BizResult<Pager<GetLeaseItemResponse>> getLeaseItemList(@RequestBody GetLeaseItemListRequest request){
        return getResult(x -> huiJuLeaseService.getLeaseItemList(x), request);
    }

    @ApiOperation("获取物品详情")
    @RequestMapping(value = "/GetLeaseItemDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_LEASE_LIST)
    public BizResult<GetLeaseItemDetailResponse> getLeaseItemDetail(@RequestBody IdRequest request){
        return getResult(x -> huiJuLeaseService.getLeaseItemDetail(x), request);
    }

    @ApiOperation("修改物品状态")
    @RequestMapping(value = "/ChangeLeaseItemStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_LEASE_ITEM)
    public BizResult<Boolean> changeLeaseItemStatus(@RequestBody UpdateLeaseItemStatusRequest request){
        return getResult(x -> huiJuLeaseService.changeLeaseItemStatus(x), request);
    }

    @ApiOperation("保存/更新物品详情")
    @RequestMapping(value = "/UpdateLeaseItem", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_LEASE_ITEM)
    public BizResult<Boolean> updateLeaseItem(@RequestBody UpdateLeaseItemRequest request){
        return getResult(x -> huiJuLeaseService.updateLeaseItem(x), request);
    }
    //endregion


    //region 订单 管理
    @ApiOperation("获取租借订单列表")
    @RequestMapping(value = "/GetLeaseOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_LEASE_ITEM_ORDER)
    public BizResult<Pager<GetLeaseOrderResponse>> getLeaseOrderList(@RequestBody GetLeaseOrderListRequest request){
        return getResult(x -> huiJuLeaseService.getLeaseOrderList(x), request);
    }


    @ApiOperation("管理员-操作物品遗失")
    @RequestMapping(value = "/LossByAdmin", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_LEASE_ITEM_ORDER_LOSS)
    public BizResult<Boolean> lossByAdmin(@RequestBody IdRequest request){
        return getResult(x -> huiJuLeaseService.lossByAdmin(x), request);
    }


    /**
     * 待出借、 已出借待归还，可管理员操作结单；
     */
    @ApiOperation("管理员-操作归还结单")
    @RequestMapping(value = "/RemandByAdmin", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_LEASE_ITEM_ORDER_REMAND)
    public BizResult<Boolean> remandByAdmin(@RequestBody RemandByAdminRequest request){
        return getResult(x -> huiJuLeaseService.remandByAdmin(x), request);
    }

    @ApiOperation("导出订单列表")
    @GetMapping("/ExportLeaseOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.HJ_LEASE_ITEM_ORDER_EXPORT)
    public ResponseEntity<byte[]> exportLeaseOrderList(GetLeaseOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = huiJuLeaseService.getLeaseOrderList(request).getData();
        String fileName = "物品租借订单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, GetLeaseOrderResponse.class, fileName);
    }

    @ApiOperation("获取订单日志")
    @RequestMapping(value = "/GetLeaseOrderLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_LEASE_ITEM_ORDER)
    public BizResult<List<OperateLogDto>> getLeaseOrderLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> huiJuLeaseService.getLeaseOrderLogs(x), request);
    }


    //endregion

    //region test
    @ApiOperation("订单信息")
    @RequestMapping(value = "/QueryLeaseOrderInfo", method = RequestMethod.POST)
    @CheckPermission(PermissionList.HJ_LEASE_ITEM_ORDER)
    public BizResult<Boolean> updateLeaseOrderInfo(@RequestBody UpdateLeaseOrderRequest request)
    {
        return getResult(x -> huiJuLeaseService.updateLeaseOrderInfo(x), request);
    }
    //endregion



}
