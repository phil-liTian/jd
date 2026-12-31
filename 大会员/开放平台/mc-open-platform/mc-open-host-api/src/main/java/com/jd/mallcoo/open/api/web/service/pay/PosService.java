package com.jd.mallcoo.open.api.web.service.pay;

import com.jd.mallcoo.open.api.web.client.paycenter.PayCenterClient;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.api.web.client.paycenter.request.*;
import com.jd.mallcoo.open.api.web.client.paycenter.response.*;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import java.util.stream.Collectors;

/**
 * POS服务 - 拉卡拉POS支付服务
 * 转换自 C# PosService
 */
@Slf4j
@Service
public class PosService {

    @Autowired
    private PayCenterClient payCenterClient;

    // #region 1.创建订单【OrderAdd】

    /**
     * 生成拉卡拉订单
     * 一天2300次
     *
     * @param request 订单参数
     * @return POS订单模型
     */
    public APIResponse<PosOrderModel> orderAdd(PosOrderParam request) {
        try {
            CreateOrderRequest createRequest = new CreateOrderRequest();
            createRequest.setAmount(request.getAmount());
            createRequest.setPosId(request.getPosID());
            createRequest.setCashierId(request.getCashierID());
            createRequest.setDevelopShopId(request.getDevShopID());
            createRequest.setMallCardNo(request.getMallCardNo());
            createRequest.setPosOrderId(request.getPosOrderID());
            createRequest.setMallId(request.getMallID());

            LaResponseData<CreateOrderResponse> payResponse = payCenterClient.lakalaCreate(createRequest);

            if (payResponse == null || !payResponse.isSuccess() || payResponse.getData() == null) {
                int code = payResponse != null ? payResponse.getCode() : ClientCode.FAIL.getCode();
                String msg = payResponse != null ? payResponse.getMessage() : "调用支付中心失败";
                return new APIResponse<>(code, msg, null);
            }

            PosOrderModel result = new PosOrderModel();
            result.setCreatedTime(payResponse.getData().getCreateTime());
            result.setOrderID(payResponse.getData().getOrderId());
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("创建拉卡拉订单失败", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 2.订单同步【OrderSync】

    /**
     * 同步订单信息
     * 一天2000次
     *
     * @param request 同步订单参数
     * @return APIResponse
     */
    public APIResponse<Void> orderSync(SyncOrderParam request) {
        try {
            List<SyncOrderRequest.Coupon> couponList = null;
            if (request.getCouponList() != null && !request.getCouponList().isEmpty()) {
                couponList = request.getCouponList().stream()
                    .map(item -> {
                        SyncOrderRequest.Coupon coupon = new SyncOrderRequest.Coupon();
                        coupon.setDiscount(item.getDiscount());
                        coupon.setVCode(item.getVCode());
                        return coupon;
                    })
                    .collect(Collectors.toList());
            }

            SyncOrderRequest syncRequest = new SyncOrderRequest();
            syncRequest.setCoupons(couponList);
            syncRequest.setOrderId(request.getOrderID());
            syncRequest.setPayableAmount(request.getPayableAmount());
            syncRequest.setTotalDiscount(request.getTotalDiscount());

            LaResponse payResponse = payCenterClient.lakalaSyncOrder(syncRequest);
            if (payResponse == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "调用支付中心失败");
            }
            if (!payResponse.isSuccess()) {
                return new APIResponse<>(payResponse.getCode(), payResponse.getMessage(), null);
            }
            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("同步订单信息失败", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 3.订单支付结果通知【OrderInform】

    /**
     * 订单支付结果通知
     * 一天2000次
     *
     * @param request 支付结果参数
     * @return APIResponse
     */
    public APIResponse<Void> orderInform(OrderInformParam request) {
        try {
            SyncPayResultRequest syncRequest = new SyncPayResultRequest();
            syncRequest.setOrderId(request.getOrderID());
            syncRequest.setPaymentAmount(request.getPaymentAmount());
            syncRequest.setPayMethod(parseInteger(request.getPayMethod()));
            syncRequest.setPayTime(parseDate(request.getPayTime()));
            syncRequest.setPayType(parseInteger(request.getPayType()));
            syncRequest.setTradeSerialNo(request.getTradeSerialNo());

            LaResponse payResponse = payCenterClient.lakalaSyncPayResult(syncRequest);
            if (payResponse == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "调用支付中心失败");
            }
            if (!payResponse.isSuccess()) {
                return new APIResponse<>(payResponse.getCode(), payResponse.getMessage(), null);
            }
            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("订单支付结果通知失败", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 4.订单查询【OrderRecords】

    /**
     * 订单查询
     * 一天500次
     *
     * @param request 查询参数
     * @return 订单信息响应模型
     */
    public APIResponse<OrderInfoResponseModel> orderRecords(OrderRecordsParam request) {
        try {
            OrderQueryRequest queryRequest = new OrderQueryRequest();
            queryRequest.setDevelopShopId(request.getDevShopID());
            queryRequest.setMinId(request.getMinID() != null ? String.valueOf(request.getMinID()) : null);
            queryRequest.setTradeSerialNo(request.getTradeSerialNo());
            queryRequest.setOrderId(request.getOrderID());
            queryRequest.setPageSize(request.getPageSize());
            queryRequest.setPayEndTime(parseDate(request.getPayEndTime()));
            queryRequest.setPayMethod(parseInteger(request.getPayMethod()));
            queryRequest.setPayStartTime(parseDate(request.getPayStartTime()));
            queryRequest.setPosId(request.getPosID());
            queryRequest.setSearchEndTime(parseDate(request.getSearchEndTime()));
            queryRequest.setSearchStartTime(parseDate(request.getSearchStartTime()));
            queryRequest.setStatues(request.getStatus());
            queryRequest.setPayType(parseInteger(request.getPayType()));

            LaResponseData<OrderQueryResponse> payResponse = payCenterClient.lakalaOrderQuery(queryRequest);

            if (payResponse == null || !payResponse.isSuccess()) {
                int code = payResponse != null ? payResponse.getCode() : ClientCode.FAIL.getCode();
                String msg = payResponse != null ? payResponse.getMessage() : "调用支付中心失败";
                return new APIResponse<>(code, msg, null);
            }

            OrderInfoResponseModel model = new OrderInfoResponseModel();
            if (payResponse.getData() == null || payResponse.getData().getData() == null
                    || payResponse.getData().getData().isEmpty()) {
                model.setCount(0);
                model.setOrderInfoList(new ArrayList<>());
                return new APIResponse<>(ClientCode.SUCCESS.getCode(), "暂无数据！", model);
            }

            model.setCount(payResponse.getData().getCount());
            model.setOrderInfoList(payResponse.getData().getData().stream()
                .map(this::convertToOrderInfoModel)
                .collect(Collectors.toList()));

            return ResponseBuilder.success(model);
        } catch (Exception ex) {
            log.error("订单查询失败", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 5.退款单创建【RefundAdd】

    /**
     * 退款单创建
     * 一天10次
     *
     * @param request 退款参数
     * @return 退款模型
     */
    public APIResponse<RefundModel> refundAdd(RefundParam request) {
        try {
            RefundRequest refundRequest = new RefundRequest();
            refundRequest.setCashierId(request.getCashierID());
            refundRequest.setDevelopShopId(request.getDevShopID());
            refundRequest.setOrderId(request.getOrderID());
            refundRequest.setOutRefundId(request.getOutRefundID());
            refundRequest.setPosId(request.getPosID());
            refundRequest.setReturnAmount(request.getReturnAmount());
            refundRequest.setReturnMethod(parseInteger(request.getReturnMethod()));
            refundRequest.setMallId(request.getMallID());

            LaResponseData<RefundResponse> payResponse = payCenterClient.lakalaRefund(refundRequest);

            if (payResponse == null || !payResponse.isSuccess() || payResponse.getData() == null) {
                int code = payResponse != null ? payResponse.getCode() : ClientCode.FAIL.getCode();
                String msg = payResponse != null ? payResponse.getMessage() : "调用支付中心失败";
                return new APIResponse<>(code, msg, null);
            }

            RefundModel result = new RefundModel();
            result.setCreateTime(payResponse.getData().getCreateTime());
            result.setRefundID(payResponse.getData().getRefundId());
            return ResponseBuilder.success(result);
        } catch (Exception ex) {
            log.error("退款单创建失败", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 6.退款单退款结果通知【RefundInform】

    /**
     * 退款单退款结果通知
     * 一天10次
     *
     * @param request 退款结果参数
     * @return APIResponse
     */
    public APIResponse<Void> refundInform(RefundResultParam request) {
        try {
            RefundResultRequest resultRequest = new RefundResultRequest();
            resultRequest.setRefundId(request.getRefundID());
            resultRequest.setRefundOrderId(request.getRefundOrderID());
            resultRequest.setStatues(request.getStatus());

            LaResponse payResponse = payCenterClient.lakalaSyncRefundResult(resultRequest);
            if (payResponse == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "调用支付中心失败");
            }
            if (!payResponse.isSuccess()) {
                return new APIResponse<>(payResponse.getCode(), payResponse.getMessage(), null);
            }
            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("退款结果通知失败", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 7.退款单查询【RefundRecords】

    /**
     * 退款单查询
     * 一天10次
     *
     * @param request 退款查询参数
     * @return 退款信息响应模型
     */
    public APIResponse<RefundInfoResponseModel> refundRecords(RefundQueryParam request) {
        try {
            RefundQueryRequest queryRequest = new RefundQueryRequest();
            queryRequest.setRefundId(request.getRefundID());
            queryRequest.setDevlopShopId(request.getDevShopID());
            queryRequest.setMinId(request.getMinID() != null ? String.valueOf(request.getMinID()) : null);
            queryRequest.setPageSize(request.getPageSize());
            queryRequest.setPosId(request.getPosID());
            queryRequest.setReturnId(request.getReturnID());
            queryRequest.setSearchEndTime(parseDate(request.getSearchEndTime()));
            queryRequest.setSearchStartTime(parseDate(request.getSearchStartTime()));
            queryRequest.setStatues(request.getStatus());

            LaResponseData<RefundQueryResponse> payResponse = payCenterClient.lakalaRefundQuery(queryRequest);

            if (payResponse == null || !payResponse.isSuccess()) {
                int code = payResponse != null ? payResponse.getCode() : ClientCode.FAIL.getCode();
                String msg = payResponse != null ? payResponse.getMessage() : "调用支付中心失败";
                return new APIResponse<>(code, msg, null);
            }

            RefundInfoResponseModel model = new RefundInfoResponseModel();
            if (payResponse.getData() == null || payResponse.getData().getData() == null
                    || payResponse.getData().getData().isEmpty()) {
                model.setCount(0);
                model.setOrderInfoList(new ArrayList<>());
                return new APIResponse<>(ClientCode.SUCCESS.getCode(), "暂无数据！", model);
            }

            model.setCount(payResponse.getData().getCount());
            model.setOrderInfoList(payResponse.getData().getData().stream()
                .map(this::convertToRefundInfoModel)
                .collect(Collectors.toList()));

            return ResponseBuilder.success(model);
        } catch (Exception ex) {
            log.error("退款单查询失败", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // #region 8.订单取消

    /**
     * 订单取消
     * 一天200次
     *
     * @param request 取消订单参数
     * @return APIResponse
     */
    public APIResponse<Void> orderCancel(OrderCancelParam request) {
        try {
            CancelOrderRequest cancelRequest = new CancelOrderRequest();
            cancelRequest.setOrderId(request.getOrderID());

            LaResponse payResponse = payCenterClient.lakalaCancelOrder(cancelRequest);
            if (payResponse == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "调用支付中心失败");
            }
            if (!payResponse.isSuccess()) {
                return new APIResponse<>(payResponse.getCode(), payResponse.getMessage(), null);
            }
            return ResponseBuilder.success();
        } catch (Exception ex) {
            log.error("订单取消失败", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    // #endregion

    // ========== 转换方法 ==========

    private OrderInfoModel convertToOrderInfoModel(OrderInfo info) {
        OrderInfoModel model = new OrderInfoModel();
        model.setDevShopID(info.getDevelopShopId());
        model.setAmount(info.getAmount());
        model.setCashierID(info.getCashierId());
        model.setCreatTime(info.getCreatTime());
        model.setMallCardNo(info.getMallCardNo());
        model.setOrderID(info.getOrderId());
        model.setPayableAmount(info.getPayableAmount());
        model.setPaymentAmount(info.getPaymentAmount());
        model.setPayMethod(info.getPayMethod() != null ? String.valueOf(info.getPayMethod()) : null);
        model.setPayTime(formatDate(info.getPayTime()));
        model.setPayType(info.getPayType() != null ? String.valueOf(info.getPayType()) : null);
        model.setPosOrderID(info.getPosOrderId());
        model.setPostID(info.getPostId());
        model.setStatus(info.getStatues());
        model.setTotalDiscount(info.getTotalDiscount());
        model.setTradeSerialNo(info.getTradeSerialNo());

        if (info.getCoupons() != null) {
            model.setCouponList(info.getCoupons().stream()
                .map(c -> {
                    Coupon coupon = new Coupon();
                    coupon.setDiscount(c.getDiscount());
                    coupon.setVCode(c.getVCode());
                    return coupon;
                })
                .collect(Collectors.toList()));
        }
        return model;
    }

    private RefundInfoModel convertToRefundInfoModel(RefundInfo info) {
        RefundInfoModel model = new RefundInfoModel();
        model.setStatus(info.getStatues());
        model.setReturnID(info.getReturnId());
        model.setPosID(info.getPosId());
        model.setCashierID(info.getCashierId());
        model.setCreateTime(info.getCreateTime());
        model.setDevShopID(info.getDevlopShopId());
        model.setOutRefundID(info.getOutRefundId());
        model.setRefundAmount(info.getRefundAmount());
        model.setRefundOrderID(info.getRefundOrderId());
        model.setReturnMethod(info.getReturnMethod() != null ? String.valueOf(info.getReturnMethod()) : null);
        return model;
    }

    // ========== 工具方法 ==========

    private Integer parseInteger(String value) {
        if (value == null || value.isEmpty()) {
            return null;
        }
        try {
            return Integer.parseInt(value);
        } catch (NumberFormatException e) {
            return null;
        }
    }

    private Date parseDate(String value) {
        if (value == null || value.isEmpty()) {
            return null;
        }
        try {
            SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
            return sdf.parse(value);
        } catch (ParseException e) {
            return null;
        }
    }

    private String formatDate(Date date) {
        if (date == null) {
            return null;
        }
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        return sdf.format(date);
    }

    // ========== 内部模型类 ==========

    /**
     * POS订单参数
     */
    @Data
    public static class PosOrderParam {
        @JsonProperty("Amount")
        private Integer amount;         // 金额
        @JsonProperty("PosID")
        private String posID;            // POS设备ID
        @JsonProperty("CashierID")
        private String cashierID;        // 收银员ID
        @JsonProperty("DevShopID")
        private String devShopID;        // 开发商店铺ID
        @JsonProperty("MallCardNo")
        private String mallCardNo;       // 会员卡号
        @JsonProperty("PosOrderID")
        private String posOrderID;       // POS订单ID
        @JsonProperty("MallID")
        private Long mallID;             // 商场ID
    }

    /**
     * POS订单模型
     */
    @Data
    public static class PosOrderModel {
        private Date createdTime;        // 创建时间
        private String orderID;          // 订单ID
    }

    /**
     * 同步订单参数
     */
    @Data
    public static class SyncOrderParam {
        @JsonProperty("CouponList")
        private List<Coupon> couponList; // 优惠券列表
        @JsonProperty("OrderID")
        private String orderID;          // 订单ID
        @JsonProperty("PayableAmount")
        private Integer payableAmount;   // 应付金额
        @JsonProperty("TotalDiscount")
        private Integer totalDiscount;   // 总折扣
    }

    /**
     * 优惠券
     */
    @Data
    public static class Coupon {
        @JsonProperty("Discount")
        private Integer discount;        // 折扣
        @JsonProperty("VCode")
        private String vCode;            // 券码
    }

    /**
     * 订单支付结果参数
     */
    @Data
    public static class OrderInformParam {
        @JsonProperty("OrderID")
        private String orderID;          // 订单ID
        @JsonProperty("PaymentAmount")
        private Integer paymentAmount;   // 支付金额
        @JsonProperty("PayMethod")
        private String payMethod;        // 支付方式
        @JsonProperty("PayTime")
        private String payTime;          // 支付时间
        @JsonProperty("PayType")
        private String payType;          // 支付类型
        @JsonProperty("TradeSerialNo")
        private String tradeSerialNo;    // 交易流水号
    }

    /**
     * 订单查询参数
     */
    @Data
    public static class OrderRecordsParam {
        @JsonProperty("DevShopID")
        private String devShopID;        // 开发商店铺ID
        @JsonProperty("MinID")
        private Long minID;              // 最小ID
        @JsonProperty("TradeSerialNo")
        private String tradeSerialNo;    // 交易流水号
        @JsonProperty("OrderID")
        private String orderID;          // 订单ID
        @JsonProperty("PageSize")
        private Integer pageSize;        // 页大小
        @JsonProperty("PayEndTime")
        private String payEndTime;       // 支付结束时间
        @JsonProperty("PayMethod")
        private String payMethod;        // 支付方式
        @JsonProperty("PayStartTime")
        private String payStartTime;     // 支付开始时间
        @JsonProperty("PosID")
        private String posID;            // POS设备ID
        @JsonProperty("SearchEndTime")
        private String searchEndTime;    // 查询结束时间
        @JsonProperty("SearchStartTime")
        private String searchStartTime;  // 查询开始时间
        @JsonProperty("Status")
        private Integer status;          // 状态
        @JsonProperty("PayType")
        private String payType;          // 支付类型
    }

    /**
     * 订单信息响应模型
     */
    @Data
    public static class OrderInfoResponseModel {
        private Integer count;                      // 总数
        private List<OrderInfoModel> orderInfoList; // 订单信息列表
    }

    /**
     * 订单信息模型
     */
    @Data
    public static class OrderInfoModel {
        private String devShopID;        // 开发商店铺ID
        private Integer amount;          // 金额
        private String cashierID;        // 收银员ID
        private List<Coupon> couponList; // 优惠券列表
        private Date creatTime;          // 创建时间
        private String mallCardNo;       // 会员卡号
        private String orderID;          // 订单ID
        private Integer payableAmount;   // 应付金额
        private Integer paymentAmount;   // 支付金额
        private String payMethod;        // 支付方式
        private String payTime;          // 支付时间
        private String payType;          // 支付类型
        private String posOrderID;       // POS订单ID
        private String postID;           // POS设备ID
        private Integer status;          // 状态
        private Integer totalDiscount;   // 总折扣
        private String tradeSerialNo;    // 交易流水号
    }

    /**
     * 退款参数
     */
    @Data
    public static class RefundParam {
        @JsonProperty("CashierID")
        private String cashierID;        // 收银员ID
        @JsonProperty("DevShopID")
        private String devShopID;        // 开发商店铺ID
        @JsonProperty("OrderID")
        private String orderID;          // 订单ID
        @JsonProperty("OutRefundID")
        private String outRefundID;      // 外部退款ID
        @JsonProperty("PosID")
        private String posID;            // POS设备ID
        @JsonProperty("ReturnAmount")
        private Integer returnAmount;    // 退款金额
        @JsonProperty("ReturnMethod")
        private String returnMethod;     // 退款方式
        @JsonProperty("MallID")
        private Long mallID;             // 商场ID
    }

    /**
     * 退款模型
     */
    @Data
    public static class RefundModel {
        private Date createTime;         // 创建时间
        private String refundID;         // 退款ID
    }

    /**
     * 退款结果参数
     */
    @Data
    public static class RefundResultParam {
        @JsonProperty("RefundID")
        private String refundID;         // 退款ID
        @JsonProperty("RefundOrderID")
        private String refundOrderID;    // 退款订单ID
        @JsonProperty("Status")
        private Integer status;          // 状态
    }

    /**
     * 退款查询参数
     */
    @Data
    public static class RefundQueryParam {
        @JsonProperty("RefundID")
        private String refundID;         // 退款ID
        @JsonProperty("DevShopID")
        private String devShopID;        // 开发商店铺ID
        @JsonProperty("MinID")
        private Long minID;              // 最小ID
        @JsonProperty("PageSize")
        private Integer pageSize;        // 页大小
        @JsonProperty("PosID")
        private String posID;            // POS设备ID
        @JsonProperty("ReturnID")
        private String returnID;         // 退款ID
        @JsonProperty("SearchEndTime")
        private String searchEndTime;    // 查询结束时间
        @JsonProperty("SearchStartTime")
        private String searchStartTime;  // 查询开始时间
        @JsonProperty("Status")
        private Integer status;          // 状态
    }

    /**
     * 退款信息响应模型
     */
    @Data
    public static class RefundInfoResponseModel {
        private Integer count;                        // 总数
        private List<RefundInfoModel> orderInfoList;  // 退款信息列表
    }

    /**
     * 退款信息模型
     */
    @Data
    public static class RefundInfoModel {
        private Integer status;          // 状态
        private String returnID;         // 退款ID
        private String posID;            // POS设备ID
        private String cashierID;        // 收银员ID
        private Date createTime;         // 创建时间
        private String devShopID;        // 开发商店铺ID
        private String outRefundID;      // 外部退款ID
        private Integer refundAmount;    // 退款金额
        private String refundOrderID;    // 退款订单ID
        private String returnMethod;     // 退款方式
    }

    /**
     * 订单取消参数
     */
    @Data
    public static class OrderCancelParam {
        @JsonProperty("OrderID")
        private String orderID;          // 订单ID
    }
}