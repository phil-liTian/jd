package com.jd.mallcoo.custom.contract.request.brand;

public class GetInfoRequest {
    // 渠道
    private String channel;

    // 手机号与会员id不能同时为空
    private String mobile;

    // 请求流水号，唯一，可以用作幂等保障
    private String requestId;

    // 第三方的店铺id
    private String storeNo;

    // 会员id
    private String vipId;

    public String getChannel() {
        return channel;
    }

    public void setChannel(String channel) {
        this.channel = channel;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getRequestId() {
        return requestId;
    }

    public void setRequestId(String requestId) {
        this.requestId = requestId;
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
