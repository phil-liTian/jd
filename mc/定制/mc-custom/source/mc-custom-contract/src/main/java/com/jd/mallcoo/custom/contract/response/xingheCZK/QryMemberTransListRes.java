package com.jd.mallcoo.custom.contract.response.xingheCZK;

import java.util.List;

/**
 * 直接返回 json 卡内容，不是全部json 不用继承
 */
public class QryMemberTransListRes {

    /**
     * 订单总数量
     */
    private String total;

    /**
     * 订单详情列表
     */
    private List<OrderDate> orderDates;

    public String getTotal() {
        return total;
    }

    public void setTotal(String total) {
        this.total = total;
    }

    public List<OrderDate> getOrderDates() {
        return orderDates;
    }

    public void setOrderDates(List<OrderDate> orderDates) {
        this.orderDates = orderDates;
    }

    public static class OrderDate {
        /**
         * 订单明细列表
         */
        private List<CardTxnDetail> cardTxnDetails;

        /**
         * 商户号
         */
        private String issuerId;

        /**
         * 门店号
         */
        private String merId;

        /**
         * 门店名称
         */
        private String merName;

        /**
         * 手机号
         */
        private String mobile;

        /**
         * 订单金额，单位元
         */
        private String orderAmount;

        /**
         * 订单号
         */
        private String orderId;

        /**
         * 消费条码
         */
        private String tranId;

        /**
         * 订单支付金额，单位元
         */
        private String payAmount;

        /**
         * 订单类型
         */
        private String tradeType;

        /**
         * 订单类型名称
         */
        private String tradeTypeName;

        /**
         * 订单交易时间，格式为yyyy-MM-dd HH:mm:ss
         */
        private String tranDate;

        // getters and setters...

        public List<CardTxnDetail> getCardTxnDetails() {
            return cardTxnDetails;
        }

        public void setCardTxnDetails(List<CardTxnDetail> cardTxnDetails) {
            this.cardTxnDetails = cardTxnDetails;
        }

        public String getIssuerId() {
            return issuerId;
        }

        public void setIssuerId(String issuerId) {
            this.issuerId = issuerId;
        }

        public String getMerId() {
            return merId;
        }

        public void setMerId(String merId) {
            this.merId = merId;
        }

        public String getMerName() {
            return merName;
        }

        public void setMerName(String merName) {
            this.merName = merName;
        }

        public String getMobile() {
            return mobile;
        }

        public void setMobile(String mobile) {
            this.mobile = mobile;
        }

        public String getOrderAmount() {
            return orderAmount;
        }

        public void setOrderAmount(String orderAmount) {
            this.orderAmount = orderAmount;
        }

        public String getOrderId() {
            return orderId;
        }

        public void setOrderId(String orderId) {
            this.orderId = orderId;
        }

        public String getTranId() {
            return tranId;
        }

        public void setTranId(String tranId) {
            this.tranId = tranId;
        }

        public String getPayAmount() {
            return payAmount;
        }

        public void setPayAmount(String payAmount) {
            this.payAmount = payAmount;
        }

        public String getTradeType() {
            return tradeType;
        }

        public void setTradeType(String tradeType) {
            this.tradeType = tradeType;
        }

        public String getTradeTypeName() {
            return tradeTypeName;
        }

        public void setTradeTypeName(String tradeTypeName) {
            this.tradeTypeName = tradeTypeName;
        }

        public String getTranDate() {
            return tranDate;
        }

        public void setTranDate(String tranDate) {
            this.tranDate = tranDate;
        }
    }

    public static class CardTxnDetail {
        /**
         * 卡号
         */
        private String cardNo;

        /**
         * 金额，单位元
         */
        private String amount;

        // getters and setters...


        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public String getAmount() {
            return amount;
        }

        public void setAmount(String amount) {
            this.amount = amount;
        }
    }



}
