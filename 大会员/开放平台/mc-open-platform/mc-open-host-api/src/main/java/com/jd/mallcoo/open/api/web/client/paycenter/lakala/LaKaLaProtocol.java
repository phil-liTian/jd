package com.jd.mallcoo.open.api.web.client.paycenter.lakala;

import lombok.Data;

import java.util.Date;
import java.util.List;

/**
 * 拉卡拉POS支付协议类
 * 转换自 C# Mc.PayCenter.Protocol.LaKaLa
 */
public class LaKaLaProtocol {

    /**
     * 拉卡拉响应基类
     */
    @Data
    public static class LaResponse {
        private int code;
        private String message;

        public LaResponse() {
            this.code = 1;
            this.message = "ok";
        }

        public LaResponse(int code, String message) {
            this.code = code;
            this.message = message;
        }

        public boolean isSuccess() {
            return code == 1;
        }

        public static LaResponse error(int code, String msg) {
            return new LaResponse(code, msg);
        }
    }

    /**
     * 拉卡拉泛型响应
     */
    @Data
    public static class LaResponseData<T> extends LaResponse {
        private T data;

        public LaResponseData() {
            super();
        }

        public LaResponseData(int code, String message) {
            super(code, message);
        }

        public LaResponseData(T data) {
            super();
            this.data = data;
        }
    }

    /**
     * 优惠券信息
     */
    @Data
    public static class Coupon {
        /** 券码 */
        private String vCode;
        /** 券抵扣金额（分） */
        private Integer discount;
    }

    // ==================== 创建订单 ====================

    /**
     * 创建订单请求
     */
    @Data
    public static class CreateOrderRequest {
        /** 第三方商户号 */
        private String developShopId;
        /** 终端号（POS机号） */
        private String posId;
        /** 会员卡号 */
        private String mallCardNo;
        /** 外部订单号 */
        private String posOrderId;
        /** 收银员编号 */
        private String cashierId;
        /** 订单金额（单位：分） */
        private Integer amount;
        /** 商场ID */
        private Long mallId;
    }

    /**
     * 创建订单响应
     */
    @Data
    public static class CreateOrderResponse {
        /** 订单号 */
        private String orderId;
        /** 订单创建时间 */
        private Date createTime;
    }

    // ==================== 同步订单 ====================

    /**
     * 同步订单请求
     */
    @Data
    public static class SyncOrderRequest {
        /** 订单号 */
        private String orderId;
        /** 优惠金额（分） */
        private Integer totalDiscount;
        /** 使用券列表 */
        private List<Coupon> coupons;
        /** 应付金额（分） */
        private Integer payableAmount;
    }

    // ==================== 同步支付结果 ====================

    /**
     * 同步支付结果请求
     */
    @Data
    public static class SyncPayResultRequest {
        /** 订单号 */
        private String orderId;
        /** 支付金额（分） */
        private Integer paymentAmount;
        /** 支付时间 */
        private Date payTime;
        /** 支付渠道 1.支付宝 2.微信支付 3.会员付 4.预付卡 */
        private Integer payMethod;
        /** 交易流水号 */
        private String tradeSerialNo;
        /** 交易类型 1.银行卡 2.现金 3.扫码支付（收款码）4.扫码支付（扫一扫） */
        private Integer payType;
    }

    // ==================== 订单查询 ====================

    /**
     * 订单查询请求
     */
    @Data
    public static class OrderQueryRequest {
        /** 订单号 */
        private String orderId;
        /** 开始时间 */
        private Date searchStartTime;
        /** 结束时间 */
        private Date searchEndTime;
        /** 支付开始时间 */
        private Date payStartTime;
        /** 支付结束时间 */
        private Date payEndTime;
        /** 交易流水号 */
        private String tradeSerialNo;
        /** 商户号 */
        private String developShopId;
        /** 终端号 */
        private String posId;
        /** 支付状态 */
        private Integer statues;
        /** 最小ID */
        private String minId;
        /** 支付渠道 */
        private Integer payMethod;
        /** 交易类型 */
        private Integer payType;
        /** 每页条数 */
        private Integer pageSize;
    }

    /**
     * 订单查询响应
     */
    @Data
    public static class OrderQueryResponse {
        /** 总条数 */
        private Integer count;
        /** 订单数据 */
        private List<OrderInfo> data;
    }

    /**
     * 订单信息
     */
    @Data
    public static class OrderInfo {
        /** 订单号 */
        private String orderId;
        /** 创建时间 */
        private Date creatTime;
        /** 订单金额（分） */
        private Integer amount;
        /** 总优惠金额（分） */
        private Integer totalDiscount;
        /** 优惠券信息 */
        private List<Coupon> coupons;
        /** 商户号 */
        private String developShopId;
        /** 终端号 */
        private String postId;
        /** 会员卡号 */
        private String mallCardNo;
        /** 应付金额（分） */
        private Integer payableAmount;
        /** 支付状态 */
        private Integer statues;
        /** 外部订单号 */
        private String posOrderId;
        /** 支付金额（分） */
        private Integer paymentAmount;
        /** 支付时间 */
        private Date payTime;
        /** 支付方式 */
        private Integer payType;
        /** 支付渠道 */
        private Integer payMethod;
        /** 交易流水号 */
        private String tradeSerialNo;
        /** 收银员 */
        private String cashierId;
    }

    // ==================== 退款 ====================

    /**
     * 退款请求
     */
    @Data
    public static class RefundRequest {
        /** 订单号 */
        private String orderId;
        /** 外部退款单号 */
        private String outRefundId;
        /** 退款金额（分） */
        private Integer returnAmount;
        /** 终端号 */
        private String posId;
        /** 收银员 */
        private String cashierId;
        /** 退款方式 1.原路 2.现金 */
        private Integer returnMethod;
        /** 商户号 */
        private String developShopId;
        /** 商场ID */
        private Long mallId;
    }

    /**
     * 退款响应
     */
    @Data
    public static class RefundResponse {
        /** 退款单号 */
        private String refundId;
        /** 创建时间 */
        private Date createTime;
    }

    /**
     * 退款结果通知请求
     */
    @Data
    public static class RefundResultRequest {
        /** 退款单号 */
        private String refundId;
        /** 退款流水号 */
        private String refundOrderId;
        /** 状态 1.待退款 2.已退款 3.已取消 */
        private Integer statues;
    }

    // ==================== 退款查询 ====================

    /**
     * 退款查询请求
     */
    @Data
    public static class RefundQueryRequest {
        /** 退款单号 */
        private String refundId;
        /** 开始创建时间 */
        private Date searchStartTime;
        /** 结束创建时间 */
        private Date searchEndTime;
        /** 退款流水号 */
        private String returnId;
        /** 终端号 */
        private String posId;
        /** 商户号 */
        private String devlopShopId;
        /** 退款状态 1.待退款 2.已退款 3.已取消 */
        private Integer statues;
        /** 每页条数 */
        private Integer pageSize;
        /** 最小ID */
        private String minId;
    }

    /**
     * 退款查询响应
     */
    @Data
    public static class RefundQueryResponse {
        /** 总条数 */
        private Integer count;
        /** 数据列表 */
        private List<RefundInfo> data;
    }

    /**
     * 退款信息
     */
    @Data
    public static class RefundInfo {
        /** 退款单号 */
        private String refundOrderId;
        /** 外部退款单号 */
        private String outRefundId;
        /** 退款金额（分） */
        private Integer refundAmount;
        /** 创建时间 */
        private Date createTime;
        /** 退款流水号 */
        private String returnId;
        /** 终端号 */
        private String posId;
        /** 收银员 */
        private String cashierId;
        /** 退款方式 1.原路 2.现金 */
        private Integer returnMethod;
        /** 退款状态 1.待退款 2.已退款 3.已取消 */
        private Integer statues;
        /** 商户号 */
        private String devlopShopId;
    }

    // ==================== 取消订单 ====================

    /**
     * 取消订单请求
     */
    @Data
    public static class CancelOrderRequest {
        /** 订单号 */
        private String orderId;
    }
}
