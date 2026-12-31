package com.jd.mallcoo.custom.contract.request.xingheCZK;

/**
 * 查询订单交易接口
 */
public class QueryOrderTxnRequest {
    private Long mallId;
    /**
     * 订单号
     */
    private String orderId;
    /**
     * 用户id
     */
    private String uid;

    private String loginId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public String getUid() {
        return uid;
    }

    public void setUid(String uid) {
        this.uid = uid;
    }

    public String getLoginId() {
        return loginId;
    }

    public void setLoginId(String loginId) {
        this.loginId = loginId;
    }
}
