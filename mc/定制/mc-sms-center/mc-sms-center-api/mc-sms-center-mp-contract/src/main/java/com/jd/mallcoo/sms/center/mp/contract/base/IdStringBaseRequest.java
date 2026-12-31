package com.jd.mallcoo.sms.center.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author lxq
 * @date 2023-05-18
 */
public class IdStringBaseRequest {

    @JsonProperty("Id")
    private String id;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }
}
