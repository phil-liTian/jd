package com.jd.mallcoo.custom.mp.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
public class ShopInfoDto {
    /**
     * 商户ID
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "商户ID")
    private long id;
    /**
     * 商户名称
     */
    @JsonProperty(value = "Name")
    @ApiModelProperty(name = "Name",value = "商户名称")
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
