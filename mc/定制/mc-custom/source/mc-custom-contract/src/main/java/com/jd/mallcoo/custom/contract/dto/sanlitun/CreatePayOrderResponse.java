package com.jd.mallcoo.custom.contract.dto.sanlitun;

import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author jiangzhiwei15
 */
public class CreatePayOrderResponse extends sanlitunPaymentBase {
    /**
     * 合单号
     */
    private String combineOrderId;
    /**
     * 支付子单，请按照店铺进行合并
     */
    private List<SubPaymentOrderResponse> PaymentOrderList;

    public String getCombineOrderId() {
        return combineOrderId;
    }

    public void setCombineOrderId(String combineOrderId) {
        this.combineOrderId = combineOrderId;
    }

    public List<SubPaymentOrderResponse> getPaymentOrderList() {
        return PaymentOrderList;
    }

    public void setPaymentOrderList(List<SubPaymentOrderResponse> paymentOrderList) {
        PaymentOrderList = paymentOrderList;
    }

    public static class SubPaymentOrderResponse {
        /**
         * 支付单ID
         */
        private String payOrderId;

        /**
         * 订单号
         */
        private String orderNo;

        public String getPayOrderId() {
            return payOrderId;
        }

        public void setPayOrderId(String payOrderId) {
            this.payOrderId = payOrderId;
        }

        public String getOrderNo() {
            return orderNo;
        }

        public void setOrderNo(String orderNo) {
            this.orderNo = orderNo;
        }
    }
}
