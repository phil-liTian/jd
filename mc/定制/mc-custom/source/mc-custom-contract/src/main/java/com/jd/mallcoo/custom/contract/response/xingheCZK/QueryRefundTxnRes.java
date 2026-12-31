package com.jd.mallcoo.custom.contract.response.xingheCZK;


import java.util.List;

/**
 * 直接返回 json 卡内容，不是全部json 不用继承
 */
public class QueryRefundTxnRes {

    /**
     * 退货总数量
     */
    private String total;

    /**
     * 退货详情列表
     */
    private List<RefundDetail> list;

    // getters and setters...


    public String getTotal() {
        return total;
    }

    public void setTotal(String total) {
        this.total = total;
    }

    public List<RefundDetail> getList() {
        return list;
    }

    public void setList(List<RefundDetail> list) {
        this.list = list;
    }

    public static class RefundDetail {
        /**
         * 原交易流水
         */
        private String txnId;

        /**
         * 原交易订单号
         */
        private String orderId;

        /**
         * 原交易条码
         */
        private String tranId;

        /**
         * 原交易订单金额
         */
        private String orderAmount;

        /**
         * 原交易实付金额
         */
        private String tradeAmount;

        /**
         * 退货金额
         */
        private String refundAmount;

        /**
         * 门店号
         */
        private String merchantNo;

        /**
         * 门店名称
         */
        private String merchantName;

        /**
         * 交易名称
         */
        private String txnName;

        /**
         * 退货时间
         */
        private String refundDate;

        /**
         * 退货状态
         */
        private String refundStatus;

        /**
         * 退货卡号详情列表
         */
        private List<RefundCardDetail> refundDetails;

        // getters and setters...

        public String getTxnId() {
            return txnId;
        }

        public void setTxnId(String txnId) {
            this.txnId = txnId;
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

        public String getOrderAmount() {
            return orderAmount;
        }

        public void setOrderAmount(String orderAmount) {
            this.orderAmount = orderAmount;
        }

        public String getTradeAmount() {
            return tradeAmount;
        }

        public void setTradeAmount(String tradeAmount) {
            this.tradeAmount = tradeAmount;
        }

        public String getRefundAmount() {
            return refundAmount;
        }

        public void setRefundAmount(String refundAmount) {
            this.refundAmount = refundAmount;
        }

        public String getMerchantNo() {
            return merchantNo;
        }

        public void setMerchantNo(String merchantNo) {
            this.merchantNo = merchantNo;
        }

        public String getMerchantName() {
            return merchantName;
        }

        public void setMerchantName(String merchantName) {
            this.merchantName = merchantName;
        }

        public String getTxnName() {
            return txnName;
        }

        public void setTxnName(String txnName) {
            this.txnName = txnName;
        }

        public String getRefundDate() {
            return refundDate;
        }

        public void setRefundDate(String refundDate) {
            this.refundDate = refundDate;
        }

        public String getRefundStatus() {
            return refundStatus;
        }

        public void setRefundStatus(String refundStatus) {
            this.refundStatus = refundStatus;
        }

        public List<RefundCardDetail> getRefundDetails() {
            return refundDetails;
        }

        public void setRefundDetails(List<RefundCardDetail> refundDetails) {
            this.refundDetails = refundDetails;
        }
    }

    public static class RefundCardDetail {
        /**
         * 卡号
         */
        private String cardNo;

        /**
         * 退货金额
         */
        private String transAmount;

        // getters and setters...

        public String getCardNo() {
            return cardNo;
        }

        public void setCardNo(String cardNo) {
            this.cardNo = cardNo;
        }

        public String getTransAmount() {
            return transAmount;
        }

        public void setTransAmount(String transAmount) {
            this.transAmount = transAmount;
        }
    }
}
