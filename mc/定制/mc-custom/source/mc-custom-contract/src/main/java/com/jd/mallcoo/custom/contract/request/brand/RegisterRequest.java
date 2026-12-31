package com.jd.mallcoo.custom.contract.request.brand;

public class RegisterRequest {
    // 渠道
    private String channel;

    // 手机号
    private String mobile;

    // 会员姓名
    private String name;

    // 请求流水号，唯一，可以用作幂等保障
    private String requestId;

    // 三方cp的店铺id
    private String storeNo;

    // 会员注册类型
    private String source;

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

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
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

    public String getSource() {
        return source;
    }

    public void setSource(String source) {
        this.source = source;
    }
}
