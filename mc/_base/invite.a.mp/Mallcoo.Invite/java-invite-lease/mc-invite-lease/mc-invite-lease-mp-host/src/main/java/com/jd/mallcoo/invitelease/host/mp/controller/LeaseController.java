package com.jd.mallcoo.invitelease.host.mp.controller;

import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.invitelease.common.enums.lease.*;
import com.jd.mallcoo.invitelease.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invitelease.host.mp.Permission;
import com.jd.mallcoo.invitelease.mp.contract.base.*;
import com.jd.mallcoo.invitelease.mp.contract.request.lease.*;
import com.jd.mallcoo.invitelease.mp.contract.response.lease.*;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.LeaseConfigModel;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import com.jd.mallcoo.invitelease.mp.core.service.LeaseService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * 物品租借后台管理控制器
 * 对应 C# Mc.Invite.MP.Controllers.LeaseController
 */
@RestController
@RequestMapping("/Lease")
public class LeaseController extends BaseController {

    @Autowired
    private LeaseService leaseService;

    /**
     * 获取配置
     * 对应 C# Config
     */
    @PostMapping("/Config")
    @Operation(summary = "获取租借配置")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_CONFIG_EDIT)
    public ResponseModel<LeaseConfigModel> config(@RequestBody BaseMallIdRequest request) {
        return leaseService.getConfig(request);
    }

    /**
     * 保存配置
     * 对应 C# ConfigSave
     */
    @PostMapping("/ConfigSave")
    @Operation(summary = "保存租借配置")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_CONFIG_EDIT)
    public ResponseModel<Void> configSave(@RequestBody LeaseConfigSaveRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.configSave(request, user);
    }

    /**
     * 获取配置物品领取点
     * 对应 C# ItemList
     */
    @PostMapping("/AddressList")
    @Operation(summary = "获取配置物品领取点")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_LIST)
    public ResponseModel<GetStocksModel> AddressList(@RequestBody BaseMallIdRequest request) {
        return leaseService.getAddressList(request);
    }

    /**
     * 获取物品列表数据
     * 对应 C# ItemListView
     */
    @PostMapping("/ItemListView")
    @Operation(summary = "获取物品列表数据")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_LIST)
    public ResponseModel<Pager<LeaseItemInfoModel>> itemListView(@RequestBody ItemListRequest request) {
        return leaseService.getItemListView(request);
    }

    /**
     * 物品详情
     * 对应 C# ItemDetail
     */
    @PostMapping("/ItemDetail")
    @Operation(summary = "获取物品详情")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_LIST)
    public ResponseModel<ItemDetailDataModel> itemDetail(@RequestBody ItemDetailRequest request) {
        return leaseService.getItemDetail(request);
    }

    /**
     * 物品编辑
     * 对应 C# ItemEdit
     */
    @PostMapping("/ItemEdit")
    @Operation(summary = "编辑物品")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_EDIT)
    public ResponseModel<ItemDetailDataModel> itemEdit(@RequestBody ItemDetailRequest request) {
        return leaseService.getItemEdit(request);
    }

    /**
     * 保存物品
     * 对应 C# ItemSave
     */
    @PostMapping("/ItemSave")
    @Operation(summary = "保存物品")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_EDIT)
    public ResponseModel<Void> itemSave(@RequestBody ItemSaveRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.itemSave(request, user);
    }

    /**
     * 上架物品
     * 对应 C# ItemOnShelves
     */
    @PostMapping("/ItemOnShelves")
    @Operation(summary = "上架物品")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_EDIT)
    public ResponseModel<Void> itemOnShelves(@RequestBody ItemStatusRequest request) {
        CMSUserDTO user = getCurrUser();
        request.setStatus(LeaseItemStatus.OnShelves.getValue());
        return leaseService.itemChangeStatus(request, user);
    }

    /**
     * 下架物品
     * 对应 C# ItemOutShelves
     */
    @PostMapping("/ItemOutShelves")
    @Operation(summary = "下架物品")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_EDIT)
    public ResponseModel<Void> itemOutShelves(@RequestBody ItemStatusRequest request) {
        CMSUserDTO user = getCurrUser();
        request.setStatus(LeaseItemStatus.OutShelves.getValue());
        return leaseService.itemChangeStatus(request, user);
    }

    /**
     * 删除物品
     * 对应 C# ItemDelete
     */
    @PostMapping("/ItemDelete")
    @Operation(summary = "删除物品")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_EDIT)
    public ResponseModel<Void> itemDelete(@RequestBody ItemStatusRequest request) {
        CMSUserDTO user = getCurrUser();
        request.setStatus(LeaseItemStatus.Delete.getValue());
        return leaseService.itemChangeStatus(request, user);
    }

    /**
     * 修改排序
     * 对应 C# ItemChangeRank
     */
    @PostMapping("/ItemChangeRank")
    @Operation(summary = "修改物品排序")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_EDIT)
    public ResponseModel<Void> itemChangeRank(@RequestBody ItemChangeRankRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.itemChangeRank(request, user);
    }

    /**
     * 修改库存
     * 对应 C# ItemChangeInventory
     */
    @PostMapping("/ItemChangeInventory")
    @Operation(summary = "修改物品库存")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_EDIT)
    public ResponseModel<Void> itemChangeInventory(@RequestBody ItemChangeInventoryRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.itemChangeInventory(request, user);
    }

    /**
     * 修改领取点库存
     * 对应 C# ItemChangeStockAddressInventory
     */
    @PostMapping("/ItemChangeStockAddressInventory")
    @Operation(summary = "修改领取点库存")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_EDIT)
    public ResponseModel<Void> itemChangeStockAddressInventory(@RequestBody ItemChangeStockAddressInventoryRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.itemChangeStockAddressInventory(request, user);
    }

    /**
     * 订单列表页面
     * 对应 C# OrderList
     */
    @PostMapping("/GetAddressList")
    @Operation(summary = "获取商场物品地址列表")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ITEM_LIST)
    public ResponseModel<OrderListDataModel> GetAddressList(@RequestBody BaseMallIdRequest request) {
        return leaseService.GetAddressList(request);
    }

    /**
     * 获取订单列表数据
     * 对应 C# OrderListView
     */
    @PostMapping("/OrderListView")
    @Operation(summary = "获取订单列表数据")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ORDER_LIST)
    public ResponseModel<Pager<OrderListViewDataModel>> orderListView(@RequestBody OrderListRequest request) {
        return leaseService.getOrderListView(request);
    }

    /**
     * 订单日志
     * 对应 C# OrderLog
     */
    @PostMapping("/OrderLog")
    @Operation(summary = "获取订单日志")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ORDER_LIST)
    public ResponseModel<List<LeaseOrderRecordLogModel>> orderLog(@RequestBody OrderLogRequest request) {
        return leaseService.getOrderLog(request);
    }

    /**
     * 获取指定物品ID的库存地点
     * 对应 C# GetLeaseItemStockAddress
     */
    @PostMapping("/GetLeaseItemStockAddress")
    @Operation(summary = "获取指定物品ID的库存地点")
    @IgnoreResponseBodyAdvice
    public ResponseModel<List<StockAddressModel>> getLeaseItemStockAddress(@RequestBody BaseIDRequest request) {
        return leaseService.getLeaseItemStockAddress(request.getID());
    }

    /**
     * 获取订单物品库存地点
     * 对应 C# GetLeaseItemOrderStockAddress
     */
    @PostMapping("/GetLeaseItemOrderStockAddress")
    @Operation(summary = "获取订单物品库存地点")
    @IgnoreResponseBodyAdvice
    public ResponseModel<List<StockAddressModel>> getLeaseItemOrderStockAddress(@RequestBody GetLeaseItemOrderStockAddressRequest request) {
        return leaseService.getLeaseItemOrderStockAddress(request);
    }

    /**
     * 确认出借
     * 对应 C# LeaseItem
     */
    @PostMapping("/LeaseItem")
    @Operation(summary = "确认出借")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ORDER_EDIT)
    public ResponseModel<Void> leaseItem(@RequestBody LeaseItemRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.leaseItem(request, user);
    }

    /**
     * 验证出借
     * 对应 C# CheckLeaseItem
     */
    @PostMapping("/CheckLeaseItem")
    @Operation(summary = "验证出借")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ORDER_EDIT)
    public ResponseModel<CheckLeaseItemModel> checkLeaseItem(@RequestBody CheckLeaseItemRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.checkLeaseItem(request, user);
    }

    /**
     * 确认归还
     * 对应 C# RemandItem
     */
    @PostMapping("/RemandItem")
    @Operation(summary = "确认归还")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ORDER_EDIT)
    public ResponseModel<String> remandItem(@RequestBody RemandItemRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.remandItem(request, user);
    }

    /**
     * 强制归还
     * 对应 C# OverItem
     */
    @PostMapping("/OverItem")
    @Operation(summary = "强制归还")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ORDER_EDIT)
    public ResponseModel<Void> overItem(@RequestBody OverItemRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.overItem(request, user);
    }

    /**
     * 物品遗失
     * 对应 C# LossItem
     */
    @PostMapping("/LossItem")
    @Operation(summary = "物品遗失")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ORDER_EDIT)
    public ResponseModel<Void> lossItem(@RequestBody LossItemRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.lossItem(request, user);
    }

    /**
     * 手动退款
     * 对应 C# Refund
     */
    @PostMapping("/Refund")
    @Operation(summary = "手动退款")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ORDER_EDIT)
    public ResponseModel<Void> refund(@RequestBody ManualRefundRequest request) {
        CMSUserDTO user = getCurrUser();
        return leaseService.refund(request, user);
    }

    /**
     * 导出订单列表
     * 对应 C# ExportOrderList
     */
    @GetMapping("/ExportOrderList")
    @Operation(summary = "导出订单列表")
    @IgnoreResponseBodyAdvice
    @CheckPermission(Permission.LEASE_ORDER_LIST)
    public ResponseEntity<byte[]> exportOrderList(OrderListRequest request) throws Exception {
        // 暂时返回空数据列表，方法待实现
        request.setPageIndex(0);
        var dataList = leaseService.getOrderListView(request).getData();
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy_MM_dd_HH_mm_ss");
        String fileName = "物品租借订单 " + LocalDateTime.now().format(formatter) + ".xlsx";
        var result = ModelConverterUtil.toVos(dataList.getData(), OrderExportModel.class);
        return easyExcelExport(result, OrderExportModel.class, fileName);
//
//        try {
//            if(dataList != null && dataList.getData() != null){
//
//            }
//        } catch (Exception e) {
//        }
//        return ResponseEntity.internalServerError().build();
    }

    /**
     * 获取会员卡配置
     * 对应 C# GetResult
     */
    @PostMapping("/GetResult")
    @Operation(summary = "获取会员卡配置")
    @IgnoreResponseBodyAdvice
    public ResponseModel<List<MemberCardConfigModel>> getResult(@RequestBody BaseMallIdRequest request) {
        return leaseService.getResult(request);
    }

    /**
     * 检查物品地址
     * 对应 C# CheckItemAddress
     */
    @PostMapping("/CheckItemAddress")
    @Operation(summary = "检查物品地址")
    @IgnoreResponseBodyAdvice
    public ResponseModel<String> checkItemAddress(@RequestBody CheckItemAddressRequest request) {
        return leaseService.checkItemAddress(request);
    }

}