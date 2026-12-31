package com.jd.mallcoo.custom.contract.response.brand;

public class ExchangeResponse {
    // 积分变更订单号
    private String orderId;

    // 该用户目前的积分，精确到两位小数
    private float scoreBalance;

    // 会员id
    private String vipId;

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public float getScoreBalance() {
        return scoreBalance;
    }

    public void setScoreBalance(float scoreBalance) {
        this.scoreBalance = scoreBalance;
    }

    public String getVipId() {
        return vipId;
    }

    public void setVipId(String vipId) {
        this.vipId = vipId;
    }
}
