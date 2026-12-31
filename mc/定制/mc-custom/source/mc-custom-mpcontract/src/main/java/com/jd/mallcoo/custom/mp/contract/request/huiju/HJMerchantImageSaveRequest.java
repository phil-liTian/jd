package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * 商户图片保存请求
 */
public class HJMerchantImageSaveRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "记录ID（新增时不传，更新时必传）")
    private Long id;

    @NotNull(message = "商户ID不能为空")
    @ApiModelProperty(value = "商户ID", required = true)
    private Long shopID;

    @NotBlank(message = "商户名称不能为空")
    @ApiModelProperty(value = "商户名称", required = true)
    private String shopName;

    @NotBlank(message = "图片地址不能为空")
    @ApiModelProperty(value = "图片URL", required = true)
    private String imageUrl;

    @ApiModelProperty(value = "备注")
    private String remark;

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

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}