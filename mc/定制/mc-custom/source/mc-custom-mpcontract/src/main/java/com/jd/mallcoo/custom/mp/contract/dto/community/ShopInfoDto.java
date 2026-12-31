package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ShopInfoDto {
    /**
     * 商户ID
     */
    @JsonProperty(value = "Id")
    private long id;
    /**
     * 商户名称
     */
    @JsonProperty(value = "Name")
    private String name;

    public ShopInfoDto(long id, String name) {
        this.id = id;
        this.name = name;
    }

    public ShopInfoDto() {
    }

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
