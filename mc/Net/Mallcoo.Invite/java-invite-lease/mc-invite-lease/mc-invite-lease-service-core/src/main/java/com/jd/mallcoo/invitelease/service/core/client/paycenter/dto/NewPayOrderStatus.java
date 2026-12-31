package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

import java.util.List;

public class NewPayOrderStatus {
    /**
     * 合并支付单号
     */
    private String combinePayOrderId;

    /**
     * 子支付单号
     */
    private List<PayOrderStatus> SubPayOrderStatus;

    public String getCombinePayOrderId() {
        return combinePayOrderId;
    }

    public void setCombinePayOrderId(String combinePayOrderId) {
        this.combinePayOrderId = combinePayOrderId;
    }

    public List<PayOrderStatus> getSubPayOrderStatus() {
        return SubPayOrderStatus;
    }

    public void setSubPayOrderStatus(List<PayOrderStatus> subPayOrderStatus) {
        SubPayOrderStatus = subPayOrderStatus;
    }
}
