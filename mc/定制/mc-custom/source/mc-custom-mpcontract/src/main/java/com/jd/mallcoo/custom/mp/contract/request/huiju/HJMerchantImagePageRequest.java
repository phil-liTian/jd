package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商户图片记录分页查询请求
 */
public class HJMerchantImagePageRequest extends BasePageRequest {

    @ApiModelProperty(value = "商户名称（模糊搜索）")
    private String shopName;

    @ApiModelProperty(value = "状态过滤：1=正常, 0=冻结")
    private Integer status;

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}