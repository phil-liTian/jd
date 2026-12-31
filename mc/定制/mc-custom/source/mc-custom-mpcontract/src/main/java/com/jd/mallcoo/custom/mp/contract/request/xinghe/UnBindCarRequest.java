package com.jd.mallcoo.custom.mp.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-11-22
 */
public class UnBindCarRequest  {

    /**
     * id
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 解绑备注
     */
    @JsonProperty("UnBindRemarks")
    private  String  unBindRemarks;

    public String getUnBindRemarks() {
        return unBindRemarks;
    }

    public void setUnBindRemarks(String unBindRemarks) {
        this.unBindRemarks = unBindRemarks;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
