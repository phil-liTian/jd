package com.jd.mallcoo.custom.core.client.gift.dto;

public class GiftOrderDetailByRefIDRequest {
    /**
     * 商场id
     */
    private Long mallid;
    /**
     * 用户id
     */
    private Long userId;
    /**
     * refid
     */
    private String refId;
    /**
     * 1.积分变更
     */
    private Integer type;

    public Long getMallid() {
        return this.mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    public Long getUserId() {
        return this.userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getRefId() {
        return this.refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Integer getType() {
        return this.type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

}
