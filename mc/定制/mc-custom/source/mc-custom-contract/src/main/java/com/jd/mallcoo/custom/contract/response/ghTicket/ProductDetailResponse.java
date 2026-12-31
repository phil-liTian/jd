package com.jd.mallcoo.custom.contract.response.ghTicket;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class ProductDetailResponse extends ProductInfoResponse{

    /**
     * 产品配置信息
     */
    @ApiModelProperty(value = "产品配置信息")
    private ProductConfig productConfig;

    /**
     * 套票包含的基础票列表
     */
    @ApiModelProperty(value = "套票包含的基础票列表")
    private List<BasicProduct> basicProducts;

    public ProductConfig getProductConfig() {
        return productConfig;
    }

    public void setProductConfig(ProductConfig productConfig) {
        this.productConfig = productConfig;
    }

    public List<BasicProduct> getBasicProducts() {
        return basicProducts;
    }

    public void setBasicProducts(List<BasicProduct> basicProducts) {
        this.basicProducts = basicProducts;
    }
}
