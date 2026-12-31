package com.jd.mallcoo.custom.contract.response.hjConsent;

public class ConsentRes {

    //true： ； false:
    private Boolean agreed;
    //无法创建订单原因 ，如果可以创建 ，此字段为空
    private String createTime;

    public Boolean getAgreed() {
        return agreed;
    }

    public void setAgreed(Boolean agreed) {
        this.agreed = agreed;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }
}
