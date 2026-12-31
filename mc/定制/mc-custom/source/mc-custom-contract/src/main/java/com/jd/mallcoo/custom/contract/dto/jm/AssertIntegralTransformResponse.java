package com.jd.mallcoo.custom.contract.dto.jm;

public class AssertIntegralTransformResponse {
    private String id;
    private String totalCoin;
    private String historyCoin;
    private String channelCode;
    private Boolean transform;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getTotalCoin() {
        return totalCoin;
    }

    public void setTotalCoin(String totalCoin) {
        this.totalCoin = totalCoin;
    }

    public String getHistoryCoin() {
        return historyCoin;
    }

    public void setHistoryCoin(String historyCoin) {
        this.historyCoin = historyCoin;
    }

    public String getChannelCode() {
        return channelCode;
    }

    public void setChannelCode(String channelCode) {
        this.channelCode = channelCode;
    }

    public Boolean getTransform() {
        return transform;
    }

    public void setTransform(Boolean transform) {
        this.transform = transform;
    }
}
