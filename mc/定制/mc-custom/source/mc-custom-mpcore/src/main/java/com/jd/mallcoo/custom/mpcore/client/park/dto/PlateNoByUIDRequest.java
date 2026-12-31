package com.jd.mallcoo.custom.mpcore.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-04-11
 */
public class PlateNoByUIDRequest {

    /**
     * 用户id
     */
    @JsonProperty("UID")
    private long uid;
    /**
     *
     */
    @JsonProperty("MallID")
    private long mallID;

    public long getUid() {
        return uid;
    }

    public void setUid(long uid) {
        this.uid = uid;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
