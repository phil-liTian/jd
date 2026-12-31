package com.jd.mallcoo.sms.center.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-01-24
 */
public class IdLongBaseRequest {
    @JsonProperty("Id")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
