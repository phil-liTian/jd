package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * 查询商户已配置图片请求
 */
@ApiModel(value = "查询商户图片请求")
public class HJMerchantImageQueryRequest extends BaseMallIDRequest {

    /**
     * 商户ID（ShopID）
     */
    @ApiModelProperty(value = "商户ID", name = "ShopID", required = true)
    @JsonProperty("ShopID")
    @NotBlank(message = "商户ID不能为空")
    private Long shopID;

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }
}