package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardRefundOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.RefundByAdminRequest;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.*;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryInvoicingConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.SaveInvoicingConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.yubei.UpdateDrawLotsStatusRequest;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.*;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryInvoicingConfigRes;
import com.jd.mallcoo.custom.mpcore.service.custom.XingHeCZKService;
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
@Api(tags = "星河集团MP接口")
@RequestMapping("XingHe")
public class XingHeCZKController extends BaseController{

    @Autowired
    private XingHeCZKService xingHeCZKService;

    @ApiOperation("获取提货卡配置")
    @RequestMapping(value = "/GetStoredCardConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardConfig)
    public BizResult<GetStoredCardConfigResponse> getStoredCardConfig(@RequestBody BaseMallIDRequest request){
        return getResult(x -> xingHeCZKService.getStoredCardConfig(x), request);
    }

    @ApiOperation("保存提货卡配置")
    @RequestMapping(value = "/SaveStoredCardConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardConfig)
    public BizResult<Boolean> saveStoredCardConfig(@RequestBody SaveStoredCardConfigRequest request){
        return getResult(x -> xingHeCZKService.saveStoredCardConfig(x), request);
    }


    //region 提货卡列表

    @ApiOperation("获取提货卡列表")
    @RequestMapping(value = "/GetStoredCardList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardList)
    public BizResult<Pager<ShoppingCardResponse>> getStoredCardList(@RequestBody GetShoppingCardListRequest request){
        return getResult(x -> xingHeCZKService.getStoredCardList(x), request);
    }

    @ApiOperation("导出提货卡列表")
    @GetMapping("/ExportStoredCardList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.XH_StoreCardExport)
    public ResponseEntity<byte[]> exportStoredCardList(GetShoppingCardListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = xingHeCZKService.getStoredCardList(request).getData();
        String fileName = "提货卡列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, ShoppingCardResponse.class, fileName);
    }

    @ApiOperation("获取提货卡详情")
    @RequestMapping(value = "/GetStoredCardDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardEdit)
    public BizResult<ShoppingCardResponse> getStoredCardDetail(@RequestBody BaseIdRequest request){
        return getResult(x -> xingHeCZKService.getStoredCardDetail(x), request);
    }

    @ApiOperation("更新提货卡权重")
    @RequestMapping(value = "/UpdateStoredCardRank", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardChangeRank)
    public BizResult<Boolean> updateStoredCardRank(@RequestBody UpdateShoppingCardStatusRequest request){
        return getResult(x -> xingHeCZKService.updateStoredCardRank(x), request);
    }

    @ApiOperation("复制提货卡")
    @RequestMapping(value = "/CopyStoredCardByID", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardCopy)
    public BizResult<Long> copyStoredCardByID(@RequestBody @Valid IdRequest request){
        return getResult(x -> xingHeCZKService.copyStoredCardByID(x), request);
    }

    @ApiOperation("修改提货卡状态")
    @RequestMapping(value = "/ChangeStoredCardStatus", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardChangeStatus)
    public BizResult<Boolean> changeStoredCardStatus(@RequestBody @Valid UpdateShoppingCardStatusRequest request){
        return getResult(x -> xingHeCZKService.changeStoredCardStatus(x), request);
    }

    @ApiOperation("修改提货卡图片规则-Test")
    @RequestMapping(value = "/ChangeStoredCardUsageRules", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardChangeStatus)
    @Deprecated
    public BizResult<Boolean> changeStoredCardUsageRules(@RequestBody @Valid UpdateShoppingCardRequest request){
        return getResult(x -> xingHeCZKService.changeStoredCardUsageRules(x), request);
    }

    @PostMapping(value = "UpdateStoredCardListStatus")
    @ApiOperation("批量修改提货卡状态")
    @CheckPermission(PermissionList.XH_StoreCardBatchChangeStatus)
    public BizResult<Boolean> UpdateStoredCardListStatus(@RequestBody UpdateDrawLotsStatusRequest request) {
        return getResult(x -> xingHeCZKService.updateStoredCardListStatus(x), request);
    }

    @ApiOperation("保存/更新提货卡详情")
    @RequestMapping(value = "/UpdateStoredCard", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardAdd)
    public BizResult<Boolean> updateStoredCard(@RequestBody UpdateShoppingCardRequest request){
        return getResult(x -> xingHeCZKService.updateStoredCard(x), request);
    }


    //endregion


    //region 充值订单、购卡订单 管理

    @ApiOperation("获取提货卡订单列表")
    @RequestMapping(value = "/GetStoredCardOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardOrder)
    public BizResult<Pager<ShoppingCardOrderResponse>> getStoredCardOrderList(@RequestBody GetShoppingCardOrderListRequest request){
        return getResult(x -> xingHeCZKService.getStoredCardOrderList(x), request);
    }


    @ApiOperation("管理员后台退款")
    @RequestMapping(value = "/RefundByAdmin", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardOrderRefund)
    public BizResult<Boolean> refundByAdmin(@RequestBody RefundByAdminRequest request){
        return getResult(x -> xingHeCZKService.refundByAdmin(x), request);
    }

    @ApiOperation("导出订单列表")
    @GetMapping("/ExportStoredCardOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.XH_StoreCardOrderExport)
    public ResponseEntity<byte[]> exportStoredCardOrderList(GetShoppingCardOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = xingHeCZKService.getStoredCardOrderList(request).getData();
        String fileName = "提货卡订单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, ShoppingCardOrderResponse.class, fileName);
    }


    @ApiOperation("导出订单列表")
    @PostMapping("/ExportStoredCardOrderListV2")
    @CheckPermission(PermissionList.XH_StoreCardOrderExport)
    public BizResult<String> exportStoredCardOrderListV2(@RequestBody GetShoppingCardOrderListRequest request) {
        return xingHeCZKService.exportStoredCardOrderListV2(request);
    }


    @ApiOperation("获取提货卡订单日志")
    @RequestMapping(value = "/GetStoredCardOrderLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardOrder)
    public BizResult<List<OperateLogDto>> getStoredCardOrderLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> xingHeCZKService.getStoredCardOrderLogs(x), request);
    }

    @ApiOperation("获取订单抵扣记录")
    @RequestMapping(value = "/GetOrderDeductionLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardOrder)
    public BizResult<List<DeductionRecordDTO>> GetOrderDeductionLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> xingHeCZKService.getOrderDeductionLogs(x), request);
    }


    @ApiOperation("获取订单奖励记录")
    @RequestMapping(value = "/GetOrderRewardLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardOrder)
    public BizResult<List<RewardRecordDTO>> GetOrderRewardLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> xingHeCZKService.getOrderRewardLogs(x), request);
    }


    @ApiOperation("获取提货卡退款单列表")
    @RequestMapping(value = "/GetStoredCardRefundOrderList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardOrder)
    public BizResult<Pager<ShoppingCardRefundOrderResponse>> getStoredCardRefundOrderList(@RequestBody GetStoredCardRefundOrderListRequest request){
        return getResult(x -> xingHeCZKService.getStoredCardRefundOrderList(x), request);
    }


    @ApiOperation("导出退款单列表")
    @GetMapping("/ExportStoredCardRefundOrderList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.XH_StoreCardOrderExport)
    public ResponseEntity<byte[]> exportStoredCardRefundOrderList(GetStoredCardRefundOrderListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = xingHeCZKService.getStoredCardRefundOrderList(request).getData();
        String fileName = "提货卡退款单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, ShoppingCardRefundOrderResponse.class, fileName);

    }

    @ApiOperation("获取提货卡退款单日志")
    @RequestMapping(value = "/GetStoredCardRefundOrderLogs", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardOrder)
    public BizResult<List<OperateLogDto>> getStoredCardRefundOrderLogs(@RequestBody IdRequest request)
    {
        return getResult(x -> xingHeCZKService.getStoredCardRefundOrderLogs(x), request);
    }

    @RequestMapping(value = "/GetInvoicingConfig", method = RequestMethod.POST)
    @ApiOperation("查询开票配置")
    @CheckPermission(PermissionList.XH_StoreCardOrderInvoice)
    public BizResult<QryInvoicingConfigRes> getInvoicingConfig(@RequestBody QryInvoicingConfigReq request){
        return xingHeCZKService.qryInvoicingConfig(request);
    }

    @RequestMapping(value = "/SaveInvoicingConfig", method = RequestMethod.POST)
    @ApiOperation("开票配置保存")
    @CheckPermission(PermissionList.XH_StoreCardOrderInvoice)
    public BizResult<Boolean> saveInvoicingConfig(@RequestBody @Valid SaveInvoicingConfigReq request){
        return xingHeCZKService.saveInvoicingConfig(request);
    }

    //endregion

    //region 退款数据手动处理
    //手动触发 提货款支付订单 超限次 退款失败订单
    @PostMapping(value = "/RefundOrderRetryTask")
    @ApiOperation("退款订单重试操作")
    @CheckPermission(PermissionList.XH_StoreCardPaymentRefundOrderRetryTask)
    public BizResult<Boolean> RefundOrderTask(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xingHeCZKService.refundOrderTask(x), request);

    }

    //endregion


    //region 奖励数据明细

    @ApiOperation("获取奖励数据列表")
    @RequestMapping(value = "/GetStoredOrderRewardList", method = RequestMethod.POST)
    @CheckPermission(PermissionList.XH_StoreCardOrderReward)
    public BizResult<Pager<GetStoredOrderRewardListResponse>> getStoredOrderRewardList(@RequestBody GetStoredOrderRewardListRequest request){
        return getResult(x -> xingHeCZKService.getStoredOrderRewardList(x), request);
    }

    @ApiOperation("导出奖励数据列表")
    @GetMapping("/ExportStoredOrderRewardList")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionList.XH_StoreCardOrderRewardExport)
    public ResponseEntity<byte[]> exportStoredOrderRewardList(GetStoredOrderRewardListRequest request) throws Exception {
        request.setPageIndex(0);
        var data = xingHeCZKService.getStoredOrderRewardList(request).getData();
        String fileName = "提货卡奖励数据列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";
        return easyExcelExport(data, GetStoredOrderRewardListResponse.class, fileName);
    }

    @RequestMapping(value = "/UpdateStoreOrderRewardInfo", method = RequestMethod.POST)
    @ApiOperation("更新奖励数据明细")
    @CheckPermission(PermissionList.XH_StoreCardOrder)
    public BizResult<Boolean> updateStoreOrderRewardInfo(@RequestBody @Valid GetShoppingCardListRequest request){
        xingHeCZKService.updateStoreOrderRewardInfo(request);

        return BizResultUtil.success();
    }
    //endregion


    //region 提货卡 统计数据 初始化
    @RequestMapping(value = "/UpdateUserStatisticsData", method = RequestMethod.POST)
    @ApiOperation("处理 用户统计 数据")
    public BizResult<Boolean> UpdateUserStatisticsData(@RequestBody IdRequest request){
        return xingHeCZKService.updateUserStatisticsData(request);
    }
    @RequestMapping(value = "/UpdatePresentStatisticsData", method = RequestMethod.POST)
    @ApiOperation("处理 用户转增 数据")
    public BizResult<Boolean> UpdatePresentStatisticsData(@RequestBody IdRequest request){
        return xingHeCZKService.updatePresentStatisticsData(request);
    }
    //endregion


}

