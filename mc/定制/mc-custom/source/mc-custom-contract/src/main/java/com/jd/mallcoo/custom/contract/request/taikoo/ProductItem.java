package com.jd.mallcoo.custom.contract.request.taikoo;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 商品明细项
 */
public class ProductItem {
    @ApiModelProperty(value = "商品id", required = true)
    private Long productId;

    @ApiModelProperty(value = "商品名称", required = true)
    private String storeName;

    @ApiModelProperty(value = "分类id", required = true)
    private Long cateId;

    @ApiModelProperty(value = "价格", required = true)
    private BigDecimal price;
    @ApiModelProperty(value = "规格值", required = true)
    private String sku;

    @ApiModelProperty(value = "数量", required = true)
    private Integer number;

    public Long getProductId() {
        return productId;
    }

    public void setProductId(Long productId) {
        this.productId = productId;
    }
    public String getSku() {
        return sku;
    }

    public void setSku(String sku) {
        this.sku = sku;
    }

    public Integer getNumber() {
        return number;
    }

    public void setNumber(Integer number) {
        this.number = number;
    }

    public String getStoreName() {
        return storeName;
    }

    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }

    public Long getCateId() {
        return cateId;
    }

    public void setCateId(Long cateId) {
        this.cateId = cateId;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }
}
