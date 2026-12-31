package com.jd.mallcoo.custom.contract.request.taikoo;


import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;


public class GetDeskBasicInfoOrderRequest extends BaseMallIDRequest {
    /**
     * 桌面id
     */
    private String deskId;
    /**
     * 用户ID
     */
    private Long userId;

    public String getDeskId() {
        return deskId;
    }

    public void setDeskId(String deskId) {
        this.deskId = deskId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
