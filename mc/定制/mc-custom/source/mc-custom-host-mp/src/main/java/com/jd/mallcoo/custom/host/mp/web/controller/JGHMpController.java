package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.*;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.*;
import com.jd.mallcoo.custom.mpcore.service.custom.JGHMpService;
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
import java.util.List;

@RestController
@RequestMapping("/JGH")
@Api(tags = "金光华后台接口")
public class JGHMpController extends BaseController{

    @Autowired
    private JGHMpService jghMpService;

    //region 基础配置

    @ApiOperation("查询储值卡基础配置")
    @RequestMapping(value = "/GetStoredCardConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardConfig)
    public BizResult<StoredCardConfigResponse> getStoredCardConfig(@RequestBody BaseMallIDRequest request){
        return getResult(x -> jghMpService.getStoredCardConfig(x), request);
    }


    @ApiOperation("保存储值卡基础配置")
    @RequestMapping(value = "/SaveStoredCardConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardConfig)
    public BizResult<Boolean> saveStoredCardConfig(@RequestBody SaveStoredCardConfigRequest request){
        return getResult(x -> jghMpService.saveStoredCardConfig(x), request);
    }

    @ApiOperation("保存储值卡分类配置")
    @RequestMapping(value = "/SaveStoredCardCategoryConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardConfig)
    public BizResult<Boolean> saveStoredCardCategoryConfig(@RequestBody SaveStoredCardConfigRequest request){
        return getResult(x -> jghMpService.saveStoredCardCategoryConfig(x), request);
    }

    //endregion

    //region 储值卡列表

    @ApiOperation("获取储值卡列表")
    @RequestMapping(value = "/GetStoredCardList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardEdit)
    public BizResult<Pager<StoredCardResponse>> getStoredCardList(@RequestBody GetStoredCardListRequest request){
        return getResult(x -> jghMpService.getStoredCardList(x), request);
    }

    @ApiOperation("更新储值卡权重")
    @RequestMapping(value = "/UpdateStoredCardRank", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardEdit)
    public BizResult<Boolean> updateStoredCardRank(@RequestBody UpdateStoredCardStatusRequest request){
        return getResult(x -> jghMpService.updateStoredCardRank(x), request);
    }

    @ApiOperation("修改储值卡状态")
    @RequestMapping(value = "/ChangeStoredCardStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardEdit)
    public BizResult<Boolean> changeStoredCardStatus(@RequestBody @Valid UpdateStoredCardStatusRequest request){
        return getResult(x -> jghMpService.changeStoredCardStatus(x), request);
    }

    @ApiOperation("获取储值卡详情")
    @RequestMapping(value = "/GetStoredCardDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardEdit)
    public BizResult<StoredCardResponse> getStoredCardDetail(@RequestBody BaseIdRequest request){
        return getResult(x -> jghMpService.getStoredCardDetail(x), request);
    }

    @ApiOperation("获取储值卡修改记录")
    @RequestMapping(value = "/GetStoredCardLog", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardEdit)
    public BizResult<List<StoredCardLogResponse>> getStoredCardLog(@RequestBody IdRequest request){
        return getResult(x -> jghMpService.getStoredCardLog(x), request);
    }

    @ApiOperation("保存/更新储值卡详情")
    @RequestMapping(value = "/UpdateStoredCard", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardEdit)
    public BizResult<Boolean> updateStoredCard(@RequestBody UpdateStoredCardRequest request){
        return getResult(x -> jghMpService.updateStoredCard(x), request);
    }

    //endregion

    //region 订单
    @ApiOperation("获取储值卡订单列表")
    @RequestMapping(value = "/GetStoredCardOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardOrder)
    public BizResult<Pager<StoredCardOrderResponse>> getStoredCardOrderList(@RequestBody GetStoredCardOrderListRequest request){
        return getResult(x -> jghMpService.getStoredCardOrderList(x), request);
    }


    @ApiOperation("储值卡制卡查询")
    @RequestMapping(value = "/StoreSaleQuery", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardOrder)
    public BizResult<Boolean> storeSaleQuery(@RequestBody IdRequest request){
        return getResult(x -> jghMpService.storeSaleQuery(x), request);
    }


    @ApiOperation("导出订单列表")
    @GetMapping("/ExportStoredCardOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.JGH_StoreCardExport)
    public ResponseEntity<byte[]> exportStoredCardOrderList(GetStoredCardOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        Pager<StoredCardOrderResponse> data = jghMpService.getStoredCardOrderList(request);
        return export(data.getData(), StoredCardOrderResponse.class, "储值卡订单记录" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")));
    }

    @ApiOperation("获取储值卡订单日志")
    @RequestMapping(value = "/GetStoredCardOrderLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardOrder)
    public BizResult<List<OperateLogDto>> getStoredCardOrderLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> jghMpService.getStoredCardOrderLogs(x), request);
    }

    //endregion

    //region 退款单
    @ApiOperation("获取储值卡退款单列表")
    @RequestMapping(value = "/GetStoredCardRefundOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardOrder)
    public BizResult<Pager<StoredCardRefundOrderResponse>> getStoredCardRefundOrderList(@RequestBody GetStoredCardRefundOrderListRequest request){
        return getResult(x -> jghMpService.getStoredCardRefundOrderList(x), request);
    }

//    @ApiOperation("管理员手动退卡")
//    @RequestMapping(value = "/GetStoredFallByRefundOrderID", method = RequestMethod.POST)
//    @CheckPermission(PermissionList.JGH_StoreCardEdit)
//    public BizResult<Boolean> getStoredFallByRefundOrderID(@RequestBody IdRequest request){
//        return getResult(x -> jghMpService.getStoredFallByRefundOrderID(x), request);
//    }

    /**
     * 管理员发起退款 //支付成功 制卡失败 //退卡成功，退款失败 or 创建退款单失败
     * @param request
     * @return
     */
    @ApiOperation("管理员后台退款")
    @RequestMapping(value = "/RefundByAdmin", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardEdit)
    public BizResult<Boolean> refundByAdmin(@RequestBody RefundByAdminRequest request){
        return getResult(x -> jghMpService.refundByAdmin(x), request);
    }

    /**
     * 管理员退款审核
     * @param request
     * @return
     */
    @ApiOperation("管理员后台退款审核")
    @RequestMapping(value = "/RefundAuditByAdmin", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardEdit)
    public BizResult<Boolean> refundAuditByAdmin(@RequestBody RefundAuditByAdminRequest request){
        return getResult(x -> jghMpService.refundAuditByAdmin(x), request);
    }


    @ApiOperation("导出退款单列表")
    @GetMapping("/ExportStoredCardRefundOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.JGH_StoreCardExport)
    public ResponseEntity<byte[]> exportStoredCardRefundOrderList(GetStoredCardRefundOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        Pager<StoredCardRefundOrderResponse> data = jghMpService.getStoredCardRefundOrderList(request);
        return export(data.getData(), StoredCardRefundOrderResponse.class, "储值卡订单记录" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")));
    }

    @ApiOperation("获取储值卡退款单日志")
    @RequestMapping(value = "/GetStoredCardRefundOrderLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardOrder)
    public BizResult<List<OperateLogDto>> getStoredCardRefundOrderLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> jghMpService.getStoredCardRefundOrderLogs(x), request);
    }

    @ApiOperation("退款单号，状态修改")
    @RequestMapping(value = "/UpdateStoredCardRefundOrderStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardOrder)
    public BizResult<List<OperateLogDto>> updateStoredCardRefundOrderStatus(@RequestBody RefundAuditByAdminRequest request)
    {
        return getResult(x -> jghMpService.updateStoredCardRefundOrderStatus(x), request);
    }


    //endregion

    //region 刷数据
    @RequestMapping(value = "/UpdateOrderStoredCard", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardOrder)
    public BizResult<List<String>> updateOrderStoredCard(@RequestBody UpdateOrderStoreCardRequest request)
    {
        return getResult(x -> jghMpService.updateOrderStoredCard(x), request);
    }

    @RequestMapping(value = "/UpdateOrderStoredCardByFileUrl", method = RequestMethod.POST)
    @CheckPermission(PermissionList.JGH_StoreCardOrder)
    public BizResult<List<String>> updateOrderStoredCardByFileUrl(@RequestBody UpdateOrderStoreCardByFileUrlRequest request)
    {
        return getResult(x -> jghMpService.updateOrderStoredCardByFileUrl(x), request);
    }

    //endregion

}
