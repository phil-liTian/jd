package com.jd.mallcoo.custom.contract.dto.sanlitun;

import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

/**
 * @author jiangzhiwei15
 */
public class OrderStateQueryResponse extends sanlitunPaymentBase {
    /**
     * 合单订单号
     */
    private String combinePayOrderId;

    /**
     * 合单子单信息
     */
    private List<SubPayOrderStatus> SubPayOrderStatus;

    public String getCombinePayOrderId() {
        return combinePayOrderId;
    }

    public void setCombinePayOrderId(String combinePayOrderId) {
        this.combinePayOrderId = combinePayOrderId;
    }

    public List<OrderStateQueryResponse.SubPayOrderStatus> getSubPayOrderStatus() {
        return SubPayOrderStatus;
    }

    public void setSubPayOrderStatus(List<OrderStateQueryResponse.SubPayOrderStatus> subPayOrderStatus) {
        SubPayOrderStatus = subPayOrderStatus;
    }

    public static class SubPayOrderStatus{
        /**
         * 支付单ID
         */
        private String payOrderId;

        /**
         * 0:None
         * 1:待支付
         * 2:支付中
         * 3:支付完成
         * 4:交易关闭
         * 5:免密提交成功
         * 6:免密扣款失败
         */
        private int payOrderState;
        /**
         * 支付金额
         */
        private BigDecimal payOrderAmount;
        /**
         * 支付结束时间
         */
        private String expireTime;

        private int channel;
        /**
         * 第三方支付单号
         */
        private String transactionId;
        /**
         * 支付完成时间
         */
        private String paymentTime;
        /**
         * 支付人ID
         */
        private String buyer;
        /**
         * 小程序的appid
         */
        private String appId;

        public String getPayOrderId() {
            return payOrderId;
        }

        public void setPayOrderId(String payOrderId) {
            this.payOrderId = payOrderId;
        }

        public int getPayOrderState() {
            return payOrderState;
        }

        public void setPayOrderState(int payOrderState) {
            this.payOrderState = payOrderState;
        }

        public BigDecimal getPayOrderAmount() {
            return payOrderAmount;
        }

        public void setPayOrderAmount(BigDecimal payOrderAmount) {
            this.payOrderAmount = payOrderAmount;
        }

        public String getExpireTime() {
            return expireTime;
        }

        public void setExpireTime(String expireTime) {
            this.expireTime = expireTime;
        }

        public int getChannel() {
            return channel;
        }

        public void setChannel(int channel) {
            this.channel = channel;
        }

        public String getTransactionId() {
            return transactionId;
        }

        public void setTransactionId(String transactionId) {
            this.transactionId = transactionId;
        }

        public String getPaymentTime() {
            return paymentTime;
        }

        public void setPaymentTime(String paymentTime) {
            this.paymentTime = paymentTime;
        }

        public String getBuyer() {
            return buyer;
        }

        public void setBuyer(String buyer) {
            this.buyer = buyer;
        }

        public String getAppId() {
            return appId;
        }

        public void setAppId(String appId) {
            this.appId = appId;
        }
    }


}
