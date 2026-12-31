package com.jd.mallcoo.custom.contract.request.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商品分类请求
 */
public class ProductCategoryRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "分类名称")
    private String name;

    @ApiModelProperty(value = "店铺名称")
    private String shopName;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }
}