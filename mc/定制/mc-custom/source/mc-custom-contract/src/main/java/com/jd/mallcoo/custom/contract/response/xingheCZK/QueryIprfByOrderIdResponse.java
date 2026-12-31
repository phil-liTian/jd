package com.jd.mallcoo.custom.contract.response.xingheCZK;

import java.util.List;

/**
 * 退货订单查询接口
 */
public class QueryIprfByOrderIdResponse {
    private IprfData iprfData;

    public IprfData getIprfData() {
        return iprfData;
    }

    public void setIprfData(IprfData iprfData) {
        this.iprfData = iprfData;
    }

    public static class IprfData{
        private OrderData orderData;
        private List<RefundData> refundDatas;

        public OrderData getOrderData() {
            return orderData;
        }

        public void setOrderData(OrderData orderData) {
            this.orderData = orderData;
        }

        public List<RefundData> getRefundDatas() {
            return refundDatas;
        }

        public void setRefundDatas(List<RefundData> refundDatas) {
            this.refundDatas = refundDatas;
        }
    }

    public static class OrderData{
        private String issuerId;
        private String txnId;
        private String orderId;
        private String tranId;
        private String merId;
        private String merName;
        private String tranDate;
        private String mobile;
        private String status;
        private String orderAmount;
        private String payAmount;
        private String gatewayTxnId;
        private List<CardTxtDetail> cardTxnDetails;

        public String getIssuerId() {
            return issuerId;
        }

        public void setIssuerId(String issuerId) {
            this.issuerId = issuerId;
        }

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

        public String getTranDate() {
            return tranDate;
        }

        public void setTranDate(String tranDate) {
            this.tranDate = tranDate;
        }

        public String getMobile() {
            return mobile;
        }

        public void setMobile(String mobile) {
            this.mobile = mobile;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }

        public String getOrderAmount() {
            return orderAmount;
        }

        public void setOrderAmount(String orderAmount) {
            this.orderAmount = orderAmount;
        }

        public String getPayAmount() {
            return payAmount;
        }

        public void setPayAmount(String payAmount) {
            this.payAmount = payAmount;
        }

        public String getGatewayTxnId() {
            return gatewayTxnId;
        }

        public void setGatewayTxnId(String gatewayTxnId) {
            this.gatewayTxnId = gatewayTxnId;
        }

        public List<CardTxtDetail> getCardTxnDetails() {
            return cardTxnDetails;
        }

        public void setCardTxnDetails(List<CardTxtDetail> cardTxnDetails) {
            this.cardTxnDetails = cardTxnDetails;
        }
    }

    public static class CardTxtDetail{
        private String cardNo;
        private String amount;
        private String resId;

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

        public String getResId() {
            return resId;
        }

        public void setResId(String resId) {
            this.resId = resId;
        }
    }

    public static class RefundData{
        private String merId;
        private String merName;
        private String status;
        private String refundAmount;
        private List<CardTxtDetail> cardTxnDetails;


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

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }

        public String getRefundAmount() {
            return refundAmount;
        }

        public void setRefundAmount(String refundAmount) {
            this.refundAmount = refundAmount;
        }

        public List<CardTxtDetail> getCardTxnDetails() {
            return cardTxnDetails;
        }

        public void setCardTxnDetails(List<CardTxtDetail> cardTxnDetails) {
            this.cardTxnDetails = cardTxnDetails;
        }
    }

}
