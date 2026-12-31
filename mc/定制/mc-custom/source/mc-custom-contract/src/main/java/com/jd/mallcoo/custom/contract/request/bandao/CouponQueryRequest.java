package com.jd.mallcoo.custom.contract.request.bandao;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券查询请求
 */
public class CouponQueryRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "子分类ID", notes = "itemId和couponName至少提供一个，互斥")
    private String itemId;

    @ApiModelProperty(value = "券名称", notes = "itemId和couponName至少提供一个，互斥，支持模糊查询")
    private String couponName;

    @ApiModelProperty(value = "状态 0-可用券 1-历史券", notes = "可选参数")
    private Integer status = 0;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}