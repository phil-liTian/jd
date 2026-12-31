package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import io.swagger.annotations.ApiModelProperty;

/**
 * 精选商品
 */
public class GetProductInfoModel {

    //region 商品信息
    //商品Id
    @ApiModelProperty(value = "商品Id")
    private Long id;

    //商品名称
    @ApiModelProperty(value = "商品名称")
    private String name;

    //商品编码
    @ApiModelProperty(value = "商品编码")
    private String code;
    // 商户ID
    @ApiModelProperty(value = "ShopID")
    private Long shopID;

    //商户名称
    @ApiModelProperty(value = "ShopName")
    private String shopName;
    //endregion

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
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

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }
}
