package com.jd.mallcoo.custom.mp.contract.request.hjlease;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import javax.validation.constraints.Min;

public class UpdateLeaseOrderRequest extends BaseMallIDRequest {

    @Min(0)
    private Long id;

    private Long userID;

    private String uuid;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

}
