package com.jd.paas.custom.host.mp.controller;

import cn.hutool.core.date.DateTime;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.common.utils.EasyExcelUtils;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.host.mp.Permission;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import com.jd.paas.custom.mp.contract.request.*;
import com.jd.paas.custom.mp.contract.request.xadyc.MemberDiscountListRequest;
import com.jd.paas.custom.mp.contract.response.dto.*;
import com.jd.paas.custom.mp.core.service.DownloadService;
import com.jd.paas.custom.mp.core.service.PosService;
import com.jd.paas.custom.mp.core.service.ServiceUtil;
import com.jd.paas.custom.mp.core.service.dto.StudentVerifyRecordExportDto;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.collections4.CollectionUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.io.IOException;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/10 10:19
 * @Desc pos
 */
@RestController
@RequestMapping("/pos")
@Api(tags = "pos业务后台接口")
public class PosController {
    @Autowired
    private PosService posService;
    @Autowired
    private DownloadService downloadService;
    
    //region 券核销管理
    /**
     * 券核销规则列表
     * @param request
     * @return
     */
    @ApiOperation("券核销规则列表")
    @PostMapping(value = "/couponVerificationRuleList")
    @CheckPermission(Permission.COUPON_VERIFICATION_RULE_MANAGE)
    public BizResult<Pager<CouponVerificationRuleDto>> couponVerificationRuleList(@RequestBody CouponVerificationRuleListRequest request) {
        return posService.couponVerificationRuleList(request);
    }

    /**
     * 新增券核销规则
     * @param request
     * @return
     */
    @ApiOperation("新增券核销规则")
    @PostMapping(value = "/addCouponVerificationRule")
    @CheckPermission(Permission.COUPON_VERIFICATION_RULE_MANAGE)
    public BizResult addCouponVerificationRule(@RequestBody AddCouponVerificationRuleRequest request) {
        return posService.addCouponVerificationRule(request);
    }

    @ApiOperation("查询券核销规则列表")
    @PostMapping(value = "/getCouponVerificationRule")
    @CheckPermission(Permission.COUPON_VERIFICATION_RULE_MANAGE)
    public BizResult<CouponVerificationRuleDto> getCouponVerificationRule(@RequestBody GetByIdAndMallIdRequest request) {
        return posService.getCouponVerificationRule(request);
    }
    
    /**
     * 券核销管理列表
     * @param request
     * @return
     */
    @ApiOperation("券核销管理列表")
    @PostMapping(value = "/couponVerificationOrderList")
    @CheckPermission(Permission.COUPON_VERIFICATION_ORDER_LIST)
    public BizResult<Pager<CouponVerificationOrderDto>> couponVerificationOrderList(@RequestBody CouponVerificationOrderListRequest request) {
        return posService.couponVerificationOrderList(request);
    }

    /**
     * 券核销订单导出
     * @param request
     * @return
     * @throws Exception
     */
    @PostMapping("exportCouponVerificationOrderList")
    @CheckPermission(Permission.COUPON_VERIFICATION_ORDER_LIST)
    public BizResult exportCouponVerificationOrderList(@RequestBody CouponVerificationOrderListRequest request) throws Exception {
        request.setUsePage(false);
        BizResult<Pager<CouponVerificationOrderDto>> pagerBizResult = posService.couponVerificationOrderList(request);
        
        if (pagerBizResult == null || pagerBizResult.getData() == null) {
            return BizResultUtil.fail("获取券核销订单数据失败");
        }
        
        List<CouponVerificationOrderDto> dataList = pagerBizResult.getData().getData();
        if (dataList == null || dataList.isEmpty()) {
            return BizResultUtil.fail("没有可导出的券核销订单数据");
        }

        // 导出数据
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(AuthContextUtil.getCurrentUser().getId());
        addExportRequest.setUserName(AuthContextUtil.getCurrentUser().getName());
        addExportRequest.setMallID(request.getMallId());
        addExportRequest.setExportType(20076);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        downloadService.exportExcel(dataList,addExportRequest,"POS券核销订单" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx", CouponVerificationOrderDto.class);
        return BizResultUtil.success();
    }
    //endregion

    //region 退货补偿订单列表
    /**
     * 退货补偿订单列表
     * @param request
     * @return
     */
    @ApiOperation("退货补偿订单列表")
    @PostMapping(value = "/compensateOrderList")
    @CheckPermission(Permission.REFUND_COMPENSATION_ORDER_LIST_VIEW)
    public BizResult<Pager<RefundCompensateOrderDto>> compensateOrderList(@RequestBody CompensateOrderListRequest request) {
        return posService.compensateOrderList(request);
    }

    /**
     * 撤销退货补偿
     * @param request
     * @return
     */
    @ApiOperation("撤销退货补偿")
    @PostMapping(value = "/cancelCompensateOrder")
    @CheckPermission(Permission.REFUND_COMPENSATION_ORDER_CANCEL)
    public BizResult cancelCompensateOrder(@RequestBody CancelCompensateOrderRequest request) {
        return posService.cancelCompensateOrder(request);
    }

    /**
     * 订单日志
     * @param request
     * @return
     */
    @ApiOperation("订单日志")
    @PostMapping(value = "/compensateOrderLogList")
    @CheckPermission(Permission.REFUND_COMPENSATION_ORDER_LOG_VIEW)
    public BizResult<List<RefundCompensateOrderLogDto>> compensateOrderLogList(@RequestBody CompensateOrderLogListRequest request) {
        return posService.compensateOrderLogList(request);
    }

    /**
     * 退货补偿单详情
     * @param request
     * @return
     */
    @ApiOperation("退货补偿单详情")
    @PostMapping(value = "/compensateOrderDetail")
    @CheckPermission(Permission.REFUND_COMPENSATION_ORDER_DETAIL_VIEW)
    public BizResult<RefundCompensateOrderDetailDto> compensateOrderDetail(@RequestBody GetByIdAndMallIdRequest request) {
        return posService.compensateOrderDetail(request);
    }


    /**
     * 消费单检索
     * @param request
     * @return
     */
    @ApiOperation("消费单检索")
    @PostMapping(value = "/searchConsumeOrders")
    @CheckPermission(Permission.REFUND_COMPENSATION_ORDER_ADD)
    public BizResult<List<ConsumeOrderDto>> searchConsumeOrders(@RequestBody SearchConsumeOrdersRequest request) {
        return posService.searchConsumeOrders(request,true);
    }

    /**
     * 根据消费单查询满赠权益、积分账户额度、积分抵现
     * @param request
     * @return
     */
    @ApiOperation("根据消费单检索关联权益")
    @PostMapping(value = "/searchRightsByTrade")
    @CheckPermission(Permission.REFUND_COMPENSATION_ORDER_ADD)
    public BizResult<SearchRightsByTradeDto> searchRightsByTrade(@RequestBody SearchRightsByTradeRequest request) {
        return posService.searchRightsByTrade(request);
    }

    /**
     * 创建退货补偿单
     * @param request
     * @return
     */
    @ApiOperation("创建退货补偿单")
    @PostMapping(value = "/createCompensateOrder")
    @CheckPermission(Permission.REFUND_COMPENSATION_ORDER_ADD)
    public BizResult<String> createCompensateOrder(@RequestBody CreateCompensateOrderRequest request) {
        return posService.createCompensateOrder(request);
    }
    //endregion


}
