package com.jd.mallcoo.custom.mp.contract.base;

import io.swagger.annotations.ApiModelProperty;

/**
 * 商户信息
 * @author liuxiaoqing45
 * @date 2022-09-08
 * @description 商户信息
 */
public class ShopInfoV2 {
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

    @ApiModelProperty(value = "商户Code")
    private String code;

    @ApiModelProperty(value = "分类ID")
    private long typeID;

    @ApiModelProperty(value = "分类名称")
    private String typeName;

    public ShopInfoV2(long id, String name, String code) {
        this.id = id;
        this.name = name;
        this.code = code;
    }

    public ShopInfoV2() {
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

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public long getTypeID() {
        return typeID;
    }

    public void setTypeID(long typeID) {
        this.typeID = typeID;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }
}
