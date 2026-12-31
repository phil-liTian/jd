package com.jd.mallcoo.tuan.host.service.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.service.contract.dto.OrderPayNotify;
import com.jd.mallcoo.tuan.service.contract.dto.QueryOrderDetail;
import com.jd.mallcoo.tuan.service.contract.request.*;
import com.jd.mallcoo.tuan.service.contract.response.OrderDetailResponse;
import com.jd.mallcoo.tuan.service.contract.response.OrderListModel;
import com.jd.mallcoo.tuan.service.contract.response.OrderListResponse;
import com.jd.mallcoo.tuan.service.contract.response.QueryOrderResponse;
import com.jd.mallcoo.tuan.service.core.service.OrderCommonService;
import com.jd.mallcoo.tuan.service.core.service.OrderPayService;
import com.jd.mallcoo.tuan.service.core.service.OrderRefundService;
import com.jd.mallcoo.tuan.service.core.service.RefundFlowService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/Order/")
@Tag(name = "订单管理")
public class OrderController {

    @Autowired
    private OrderPayService orderPayService;

    @Autowired
    private RefundFlowService refundFlowService;

    @Autowired
    private OrderCommonService orderCommonService;

    @Autowired
    private OrderRefundService orderRefundService;

    /**
     * 支付回调
     *
     * @param channel   支付渠道
     * @param orderId   订单号
     * @param payNumber 第三方支付单号
     * @param fee       钱
     * @param payTime   支付时间
     * @return 回调结果
     */
/*
    @GetMapping("PayCallback")
    @Operation(summary = "支付回调")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Void> payCallback(@RequestParam Integer channel,
                                           @RequestParam String orderId,
                                           @RequestParam String payNumber,
                                           @RequestParam BigDecimal fee,
                                           @RequestParam LocalDateTime payTime) {
        return orderPayService.paySuccessCallback(channel, orderId, payNumber, fee, payTime);
    }
*/

    /**
     * 支付中心支付回调
     *
     * @param notify 支付通知
     * @return 回调结果
     */
    @PostMapping("PayCallbackNew")
    @Operation(summary = "支付中心支付回调")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Void> payCallbackNew(@RequestBody AppPayNewNotify notify) {
        String orderId = notify.getOrderNo();
        String transactionId = notify.getTransactionId();

        if (notify.getOrderPayNotify() != null && !notify.getOrderPayNotify().isEmpty()) {
            OrderPayNotify orderPayNotify = notify.getOrderPayNotify().stream()
                    .filter(p -> p.getOrderNo().equals(orderId))
                    .findFirst()
                    .orElse(null);
            if (orderPayNotify != null) {
                transactionId = orderPayNotify.getTransactionId();
            }
        }
        return orderPayService.paySuccessCallbackForPayCenter(notify.getPayChannel(), orderId, transactionId, notify.getAmount(), notify.getPaymentTime());
    }

    /**
     * 退款回调
     *
     * @param notify 退款通知
     * @return 回调结果
     */
    @PostMapping("RefundCallback")
    @Operation(summary = "退款回调")
    @IgnoreResponseBodyAdvice
    public ResponseModel<Void> refundCallback(@RequestBody AppRefundNotify notify) throws Throwable {
        if (notify.getSuccess()) {
            return refundFlowService.refundSuccess2(notify.getRefundNo(), notify.getRefundId(), notify.getRefundTime());
        } else {
            return refundFlowService.refundFailed2(notify.getRefundNo(), notify.getRefundId(), notify.getErrMsg());
        }
    }

    @PostMapping("CouponExpiredNotify")
    @Operation(summary = "优惠券过期通知")
    public ResultVO<Void> couponExpiredNotify(@RequestBody CouponExpiredNotify notify) {
        return orderRefundService.couponExpiredNotify(notify.getBussinessId(), notify.getCouponId(), notify.getExpiredTime());
    }

    /**
     * 查询订单列表
     *
     * @param request 请求参数
     * @return 订单列表
     */
    @PostMapping("OrderList")
    @Operation(summary = "查询订单列表")
    @IgnoreResponseBodyAdvice
    public ResponseModel<OrderListModel> orderList(@RequestBody OrderListParam request) {
        return orderCommonService.orderList(request);
    }

    /**
     * 查询团购订单明细
     *
     * @param request 请求参数
     * @return 订单明细
     */
    @PostMapping("QueryOrderDetail")
    @Operation(summary = "查询团购订单明细")
    @IgnoreResponseBodyAdvice
    public ResponseModel<OrderDetailResponse> queryOrderDetail(@RequestBody OrderDetailParam request) {
        return orderCommonService.queryOrderDetail(request);
    }

    /**
     * 查询订单信息
     *
     * @param request 请求参数
     * @return 订单信息
     */
    @PostMapping("QueryOrder")
    @Operation(summary = "查询订单信息")
    @IgnoreResponseBodyAdvice
    public ResponseModel<QueryOrderResponse> queryOrder(@RequestBody QueryOrderParam request) {
        List<OrderItem> list = orderCommonService.getOrderItems(request.getOrderId());
        Order order = orderCommonService.getOrder(request.getOrderId());
        if (!Objects.equals(order.getUserId(), request.getUserId())
                || !Objects.equals(order.getMallId(), request.getMallId())) {
            return new ResponseModel<>(CodeEnum.UserIdError, new QueryOrderResponse());
        }

        QueryOrderResponse response = new QueryOrderResponse();
        response.setMallId(request.getMallId());
        response.setOrderId(request.getOrderId());
        response.setTuanId(order.getTuanId());
        response.setTuanName(order.getTuanName());
        response.setTuanType(order.getTuanType());
        response.setPayCash(order.getPayCash());
        response.setUsedScore(order.getUsedScore());
        response.setOrderDetailList(list.stream()
                .map(l -> {
                    QueryOrderDetail detail = new QueryOrderDetail();
                    detail.setOrderDetailId(l.getId());
                    return detail;
                })
                .collect(Collectors.toList()));

        return new ResponseModel<>(response);
    }

    /**
     * 查询商场列表数据
     *
     * @param request 请求参数
     * @return 订单列表
     */
    @PostMapping("GetOrderList")
    @Operation(summary = "查询商场列表数据")
    @IgnoreResponseBodyAdvice
    public ResponseModel<OrderListResponse> getOrderList(@RequestBody GetOrderListParam request) {
        return orderCommonService.getOrderList(request);
    }
}
