package com.jd.mallcoo.custom.contract.base;

import io.swagger.annotations.ApiModelProperty;

public class ShopInfoV2Dto extends ShopInfoDto{

    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    private long id;
    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称")
    private String name;

    @ApiModelProperty(value = "Code")
    private String code;

    @Override
    public long getId() {
        return id;
    }

    @Override
    public void setId(long id) {
        this.id = id;
    }

    @Override
    public String getName() {
        return name;
    }

    @Override
    public void setName(String name) {
        this.name = name;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
