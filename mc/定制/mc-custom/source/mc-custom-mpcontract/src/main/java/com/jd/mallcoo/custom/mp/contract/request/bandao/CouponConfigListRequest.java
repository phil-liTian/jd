package com.jd.mallcoo.custom.mp.contract.request.bandao;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券配置列表查询请求
 */
public class CouponConfigListRequest extends BasePageRequest {
    
    @ApiModelProperty(value = "券名称")
    private String couponName;
    
    @ApiModelProperty(value = "分类ID")
    private String categoryId;
    
    @ApiModelProperty(value = "区域ID")
    private String regionId;
    
    @ApiModelProperty(value = "状态 0-禁用 1-启用")
    private Integer status;

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getRegionId() {
        return regionId;
    }

    public void setRegionId(String regionId) {
        this.regionId = regionId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}