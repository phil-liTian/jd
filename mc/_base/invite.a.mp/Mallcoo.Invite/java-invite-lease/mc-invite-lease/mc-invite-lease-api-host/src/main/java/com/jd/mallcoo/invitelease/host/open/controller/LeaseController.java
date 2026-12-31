package com.jd.mallcoo.invitelease.host.open.controller;

import com.jd.mallcoo.invitelease.api.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.api.contract.base.lease.*;
import com.jd.mallcoo.invitelease.api.core.service.LeaseService;
import com.jd.mallcoo.invitelease.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.LoginUtil;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 物品租借
 */
@RestController
@RequestMapping("Lease/")
@Tag(name = "物品租借")
public class LeaseController extends BaseController {

    @Autowired
    private LeaseService leaseService;

    /**
     * 获取租借配置
     */
    @PostMapping("LeaseConfig")
    @Operation(summary = "获取租借配置")
    @IgnoreResponseBodyAdvice
    public LeaseConfigResponse leaseConfig(@RequestBody LeaseConfigRequest request) {
        return leaseService.getLeaseConfig(request);
    }

    /**
     * 租借物品信息
     */
    @PostMapping("LeaseItems")
    @Operation(summary = "租借物品信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public LeaseItemsResponse leaseItems(@RequestBody LeaseItemsRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.getLeaseItems(request, uid);
    }

    /**
     * 后端 获取租借物品信息
     */
    @PostMapping("LeaseItemList")
    @Operation(summary = "后端 获取租借物品信息")
    @IgnoreResponseBodyAdvice
    public LeaseTotalItemsResponse leaseItemList(@RequestBody LeaseItemsRequest request) {
        return leaseService.getLeaseItemList(request);
    }

    /**
     * 预约租借
     */
    @PostMapping("BookLease")
    @Operation(summary = "预约租借")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public ResponseModel<BookLeaseModel> bookLease(@RequestBody BookLeaseRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.bookLease(request, uid);
    }

    /**
     * 归还
     */
    @PostMapping("PayUseFee")
    @Operation(summary = "归还")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public ResponseModel<BookLeaseModel> payUseFee(@RequestBody PayUseFeeRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.payUseFee(request, uid);
    }

    /**
     * C端扫描猫管家二维码后，获取使用时间，超时，积分兑换
     * 使用费支付页面
     */
    @PostMapping("GetPayLeaseItemInfo")
    @Operation(summary = "获取支付租借物品信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public PayLeaseItemInfoResponse getPayLeaseItemInfo(@RequestBody GetPayLeaseInfoRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.getPayLeaseItemInfo(request, uid);
    }

    /**
     * 获取租借列表页的配置
     */
    @PostMapping("LeaseItemsConfig")
    @Operation(summary = "获取租借列表页的配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public LeaseItemsConfigResponse leaseItemsConfig(@RequestBody LeaseItemsConfigRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.getLeaseItemsConfig(request, uid);
    }

    /**
     * 订单信息
     */
    @PostMapping("LeaseOrders")
    @Operation(summary = "订单信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public LeaseOrdersResponse leaseOrders(@RequestBody LeaseOrdersRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.getLeaseOrders(request, uid);
    }

    /**
     * 订单结果信息
     */
    @PostMapping("LeaseResult")
    @Operation(summary = "订单结果信息")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public ResponseModel<LeaseResultModel> leaseResult(@RequestBody LeaseResultRequest request) {
        long uid = LoginUtil.getUserId();
        // 判断是否为ZJU订单
        if (request.getOrderNo() != null && request.getOrderNo().substring(0, 3).equals("ZJU")) {
            return leaseService.getZJULeaseResult(request, uid);
        }
        return leaseService.getLeaseResult(request, uid);
    }

    /**
     * 取消订单
     */
    @PostMapping("cancelOrder")
    @Operation(summary = "取消订单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public ResponseModel<LeaseOrdersModel> cancelOrder(@RequestBody CancelOrderRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.cancelOrder(request, uid);
    }

    /**
     * 取消使用费支付单
     */
    @PostMapping("CancelUFOrder")
    @Operation(summary = "取消使用费支付单")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public ResponseModel<LeaseOrdersModel> cancelUFOrder(@RequestBody CancelOrderRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.cancelUFOrder(request, uid);
    }

    // region 2.0 新版本6.4

    /**
     * 获取物品详情
     */
    @PostMapping("GetLeaseItemInfo")
    @Operation(summary = "获取物品详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public LeaseItemResponse getLeaseItemInfo(@RequestBody LeaseItemRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.getLeaseItemInfo(request, uid);
    }

    /**
     * 获取订单状态
     * 轮询查询
     * 20230831增加已归还待支付
     */
    @PostMapping("GetLeaseOrderStatus")
    @Operation(summary = "获取订单状态")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @IgnoreResponseBodyAdvice
    public ResponseModel<LeaseStatusModel> getLeaseOrderStatus(@RequestBody LeaseResultRequest request) {
        long uid = LoginUtil.getUserId();
        return leaseService.getLeaseOrderStatus(request, uid);
    }

    // endregion

    // region 租借数据-bookcount表，LID=0

    /**
     * 租借数据-bookcount表，LID=0
     */
    @PostMapping("UpdateBookStatisticsLID")
    @Operation(summary = "更新租借数据")
    @Deprecated
    @IgnoreResponseBodyAdvice
    public LeaseConfigResponse updateBookStatisticsLID(@RequestBody LeaseConfigRequest request) {
        return leaseService.updateBookStatisticsLID(request);
    }

    // endregion
}