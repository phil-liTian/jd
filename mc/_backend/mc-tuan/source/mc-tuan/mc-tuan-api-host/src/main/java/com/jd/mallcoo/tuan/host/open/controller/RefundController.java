package com.jd.mallcoo.tuan.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.RefundOrderDto;
import com.jd.mallcoo.tuan.api.contract.dto.RefundOrderItemInfo;
import com.jd.mallcoo.tuan.api.contract.request.ApplyDetailRequest;
import com.jd.mallcoo.tuan.api.contract.request.ApplyRequest;
import com.jd.mallcoo.tuan.api.contract.request.CancelRequest;
import com.jd.mallcoo.tuan.api.contract.request.DetailRequest;
import com.jd.mallcoo.tuan.api.contract.response.ApplyDetailModel;
import com.jd.mallcoo.tuan.api.contract.response.RefundDetailModel;
import com.jd.mallcoo.tuan.api.core.client.MallApiClient;
import com.jd.mallcoo.tuan.api.core.client.dto.GetCouponListByBusinessIDsOut;
import com.jd.mallcoo.tuan.api.core.client.request.GetMallInfoRequest;
import com.jd.mallcoo.tuan.api.core.service.Coupon2Service;
import com.jd.mallcoo.tuan.api.core.service.OrderCommonService;
import com.jd.mallcoo.tuan.api.core.service.OrderRefundService;
import com.jd.mallcoo.tuan.api.core.service.TuanQueryService;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.utils.ResponseUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrder;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrderItem;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.LoginUtil;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/Refund/")
@Tag(name = "退款管理")
public class RefundController {

    @Autowired
    private OrderRefundService refundService;
    @Autowired
    private OrderCommonService orderCommonService;
    @Autowired
    private Coupon2Service coupon2Service;
    @Autowired
    private TuanQueryService tuanQueryService;
    @Autowired
    private MallApiClient mallApiClient;
    @Autowired
    private OrderRefundService orderRefundService;

    @PostMapping("Detail")
    @Operation(summary = "退款详情")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<RefundDetailModel> detail(@RequestBody DetailRequest request) {
        if (request == null)
            return ResultVOUtil.fail(CodeEnum.UserIdEmpty);
        request.setUserId(LoginUtil.getUserId());
        if (StringUtils.isEmpty(request.getOrderId()))
            return ResultVOUtil.fail(CodeEnum.OrderIdEmpty);
        Order order = orderCommonService.getOrder(request.getOrderId());
        if (order == null)
            return ResultVOUtil.fail(CodeEnum.OrderNotFound);
        if (order.getMallId() != request.getMallId())
            return ResultVOUtil.fail(CodeEnum.ErrorMall);
        if (order.getUserId() != request.getUserId())
            return ResultVOUtil.fail(CodeEnum.UserIdError);
        var orderItems = orderCommonService.getOrderItems(request.getOrderId());
        if (orderItems == null || orderItems.isEmpty())
            return ResultVOUtil.fail(CodeEnum.OrderItemNotFound);

        var orderItem = orderItems.get(0);
        RefundOrder refundOrder = refundService.getRefundOrder(orderItem.getRefundOrderId());
        //获取订单扩展表
        OrderExtend orderExtend = orderCommonService.getOrderExtend(request.getOrderId());
        //获取订单相关数据
        var detailDto = tuanQueryService.convertToDetailDto(orderItem, order, orderExtend);
        var mallIsEffect = true;
        try {
            var malEn = mallApiClient.getMallInfo(new GetMallInfoRequest(order.getMallId()));
            if (!ResponseUtil.isSuccess(malEn) || malEn.data.getMallID() != order.getMallId()) {
                mallIsEffect = false;
            }
        } catch (Exception ignored) {
        }

        //分页获取所有订单项对应的券数据
        final int pageSize = 10;
        List<String> orderItemIds = orderItems.stream().map(OrderItem::getId).toList();
        var total = orderItemIds.size();
        var curPage = 1;
        var totalPage = 0;
        if (total % pageSize == 0) {
            totalPage = total / pageSize;
        } else {
            totalPage = (total / pageSize) + 1;
        }

        var allCoupons = new HashMap<String, List<GetCouponListByBusinessIDsOut>>();

        while (curPage <= totalPage) {
            var coupons = coupon2Service.getCouponList(order.getMallId(), LoginUtil.getUserId(), orderItemIds.stream().skip((long) pageSize * (curPage - 1)).limit(pageSize).collect(Collectors.toList()));
            if (coupons != null && !coupons.isEmpty()) {
                allCoupons.putAll(coupons);
            }
            curPage++;
        }
        //计算可退款订单项数量
        var refundOrderItemCount = 0;
        //可退款订单项详情
        List<RefundOrderItemInfo> refundOrderItemList = new ArrayList<>();

        var orderGoods = orderCommonService.getOrderGoodsInfosByOrderItemIds(orderItems.stream().map(OrderItem::getId).collect(Collectors.toList()));
        if (orderGoods == null || orderGoods.isEmpty())
            return ResultVOUtil.fail(CodeEnum.NoGoodsInfos);

        for (var item : orderItems) {
            if (!allCoupons.containsKey(item.getId())) continue;
            //找到订单项下边的所有券列表
            var couponList = allCoupons.get(item.getId());
            if (couponList == null || couponList.size() <= 0) continue;
            var isRefund = (item.getRefundStatus() == OrderRefundStatus.Auditing.getCode() ||
                    item.getRefundStatus() == OrderRefundStatus.Refunded.getCode() ||
                    item.getRefundStatus() == OrderRefundStatus.AuditSuccess.getCode() ||
                    item.getRefundStatus() == OrderRefundStatus.WaitRefund.getCode() ||
                    item.getRefundStatus() == OrderRefundStatus.ManualRefund.getCode());
            var isAllNormal = couponList.stream().allMatch(x -> (x.getUseState() == UseCouponState.Normal.getCode() || x.getUseState() == UseCouponState.Expire.getCode()) && x.getState() == CouponStatusEnum.NORMAL.getCode());

            var orderItemGoods = orderGoods.stream().filter(p -> p.getOrderItemId().equals(item.getId())).toList();
            if (isAllNormal && !isRefund && !orderItemGoods.isEmpty() && couponList.size() == orderItemGoods.size()) {
                refundOrderItemCount++;
                RefundOrderItemInfo info = new RefundOrderItemInfo();
                info.setItemCash(item.getItemCash());
                info.setItemScore(item.getItemScore());
                info.setId(item.getId());
                refundOrderItemList.add(info);
            }
        }
        if (mallIsEffect) {
            detailDto.setRefundOrderItemCount(refundOrderItemCount);
        } else {
            detailDto.setRefundOrderItemCount(0);
        }
        detailDto.setRefundOrderItemList(refundOrderItemList);

        var data = new RefundDetailModel();
        data.setOrderItemDetail(detailDto);
        data.setRefundOrder(refundOrder != null ? tuanQueryService.convertDto(refundOrder) : null);
        data.setPayOrderCreated(order.isPayOrderCreated());

        return ResultVOUtil.success(data);
    }

    @PostMapping("Apply")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @Operation(summary = "退款申请")
    public ResultVO<String> apply(@RequestBody ApplyRequest request) {
        request.setUserId(LoginUtil.getUserId());
        request.setRefundReason(request.getRefundReason());
        ResultVO<RefundOrder> vo = refundService.applyRefundOrderItem(request.getMallId(), LoginUtil.getUserId(), request.getOrderId(), request.getRefundNum(), request.getRefundReason(), OrderRefundStatus.RefundApplying);
        if (ResponseUtil.isSuccess(vo)) {
            return ResultVOUtil.success(vo.data.getId());
        } else {
            return ResultVOUtil.fail((int) vo.code, vo.msg);
        }
    }

    @PostMapping("ApplyDetail")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @Operation(summary = "退款申请详情")
    public ResultVO<ApplyDetailModel> applyDetail(@RequestBody ApplyDetailRequest request) {
        if (request == null) {
            return ResultVOUtil.fail(CodeEnum.UserIdEmpty);
        }
        request.setUserId(LoginUtil.getUserId());
        if (StringUtils.isEmpty(request.getOrderId())) {
            return ResultVOUtil.fail(CodeEnum.OrderIdEmpty);
        }
        Order order = orderCommonService.getOrder(request.getOrderId());
        List<OrderItem> orderItems = orderCommonService.getOrderItemsByRefundOrderIds(request.getOrderId(), request.getRefundOrderId());
        if (orderItems == null || orderItems.isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.OrderItemNotFound);
        }
        if (orderItems.stream().anyMatch(x -> x.getRefundStatus() == OrderRefundStatus.None.getCode())) {
            return ResultVOUtil.success();
        }
        RefundOrder refundOrder = refundService.getRefundOrder(request.getRefundOrderId());
        RefundOrderDto refundDto = null;
        if (refundOrder != null) {
            refundDto = tuanQueryService.convertDto(refundOrder);
        }
        int refundNum = 0;
        List<RefundOrderItem> refundOrderItemList = orderRefundService.getRefundOrderItemListByRefundOrderId(request.getRefundOrderId());
        if (refundOrderItemList != null) {
            refundNum = refundOrderItemList.size();
        }
        OrderExtend orderExtend = orderCommonService.getOrderExtend(request.getOrderId());
        ApplyDetailModel data = new ApplyDetailModel();
        data.setRefundOrder(refundDto);
        data.setTuanBigImage(order.getTuanBigImage());
        data.setTuanSmallImage(order.getTuanSmallImage());
        data.setTuanName(order.getTuanName());
        data.setTuanPrice(order.getTuanPrice());
        data.setOrderItemCount(order.getBuyCount());
        data.setOrderTotalPrice(order.getTotalPrice());
        data.setRefundNum(refundNum);
        data.setGroupId(order.getGroupId());
        data.setGroupPrice(order.getGroupPrice());
        data.setUsedScore(order.getUsedScore());
        data.setScorePrice(order.getScorePrice());
        data.setTuanType(order.getTuanType());
        data.setMemberDiscountPrice(orderExtend != null ? orderExtend.getMemberDiscountPrice() : BigDecimal.ZERO);
        data.setPaidMemberDiscountPrice(orderExtend != null ? orderExtend.getPaidMemberDiscountPrice() : BigDecimal.ZERO);
        return ResultVOUtil.success(data);
    }

    @PostMapping("ResetApply")
    @Operation(summary = "重置退款申请")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<Integer> resetApply(@RequestBody ApplyRequest request) {
        if (request == null) {
            return ResultVOUtil.fail(CodeEnum.UserIdEmpty);
        }
        request.setUserId(LoginUtil.getUserId());
        return refundService.resetApply(request.getMallId(), request.getUserId(), request.getOrderId(), request.getRefundOrderId());
    }

    @Operation(summary = "取消退款")
    @PostMapping("Cancel")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<Integer> cancel(@RequestBody CancelRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return refundService.cancelRefundOrderItem(request.getMallId(), request.getUserId(), request.getOrderItemId());
    }
}