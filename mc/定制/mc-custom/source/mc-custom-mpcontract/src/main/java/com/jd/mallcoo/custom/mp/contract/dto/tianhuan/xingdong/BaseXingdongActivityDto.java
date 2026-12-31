package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2026-01-13
 */
public class BaseXingdongActivityDto {
    /**
     * 活动ID
     */
    @JsonProperty("Id")
    private long id;

    /**
     * 活动名称
     */
    @JsonProperty("Name")
    private String name;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
