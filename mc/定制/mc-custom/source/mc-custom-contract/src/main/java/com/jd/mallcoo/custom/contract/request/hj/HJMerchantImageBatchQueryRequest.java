package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * 批量查询商户已配置图片请求
 */
@ApiModel(value = "批量查询商户图片请求")
public class HJMerchantImageBatchQueryRequest extends BaseMallIDRequest {

    /**
     * 商户ID列表（ShopIDs）
     */
    @ApiModelProperty(value = "商户ID列表", name = "ShopIDs", required = true)
    @JsonProperty("ShopIDs")
    @NotEmpty(message = "商户ID列表不能为空")
    private List<Long> shopIDs;

    public List<Long> getShopIDs() {
        return shopIDs;
    }

    public void setShopIDs(List<Long> shopIDs) {
        this.shopIDs = shopIDs;
    }
}