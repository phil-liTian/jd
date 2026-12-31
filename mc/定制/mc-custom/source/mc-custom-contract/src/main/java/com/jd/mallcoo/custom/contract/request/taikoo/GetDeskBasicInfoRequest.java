package com.jd.mallcoo.custom.contract.request.taikoo;


import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;


public class GetDeskBasicInfoRequest extends BaseMallIDRequest {
    /**
     * 桌面id
     */
    private String deskId;

    public String getDeskId() {
        return deskId;
    }

    public void setDeskId(String deskId) {
        this.deskId = deskId;
    }
}
