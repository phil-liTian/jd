package com.jd.mallcoo.custom.contract.request.brand;

public class ExchangeRequest {
    // 渠道
    private String channel;

    // 订单号，有可能与requestId 相同
    private String outOrderId;

    // 积分变动的原因
    private String reason;

    // 请求流水号，唯一，可以用作幂等保障
    private String requestId;

    // 变动的积分, 精确到两位小数
    private float scoreAmount;

    // 约定的积分使用类型；固定值， AMAP_COUPON_CHANGE
    private String scoreType;

    // 第三方店铺id
    private String storeNo;

    // 会员id
    private String vipId;

    public String getChannel() {
        return channel;
    }

    public void setChannel(String channel) {
        this.channel = channel;
    }

    public String getOutOrderId() {
        return outOrderId;
    }

    public void setOutOrderId(String outOrderId) {
        this.outOrderId = outOrderId;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getRequestId() {
        return requestId;
    }

    public void setRequestId(String requestId) {
        this.requestId = requestId;
    }

    public float getScoreAmount() {
        return scoreAmount;
    }

    public void setScoreAmount(float scoreAmount) {
        this.scoreAmount = scoreAmount;
    }

    public String getScoreType() {
        return scoreType;
    }

    public void setScoreType(String scoreType) {
        this.scoreType = scoreType;
    }

    public String getStoreNo() {
        return storeNo;
    }

    public void setStoreNo(String storeNo) {
        this.storeNo = storeNo;
    }

    public String getVipId() {
        return vipId;
    }

    public void setVipId(String vipId) {
        this.vipId = vipId;
    }
}
