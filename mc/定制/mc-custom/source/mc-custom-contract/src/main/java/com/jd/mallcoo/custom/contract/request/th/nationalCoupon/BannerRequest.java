package com.jd.mallcoo.custom.contract.request.th.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025/9/2
 */
public class BannerRequest extends BaseMallIDRequest {
    /**
     * 分类id
     */
    @JsonProperty("CategoryId")
    @ApiModelProperty(value = "分类id",name = "CategoryId")
    private  long categoryId;


    @JsonProperty("MiniOpenId")
    @ApiModelProperty(value = "openid",name = "MiniOpenId")
    private  String openId;

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }
}
