package com.jd.mallcoo.service.inner.contract.v1.coupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券合并 内部接口返回参数
 */
@ApiModel("券合并 内部接口返回参数")
public class InnerMergeModel {
    /**
     * 合并的券数量
     */
    @ApiModelProperty(value = "合并的券数量", required = false)
    private int Count;

    /**
     * 新用户关联ID【微信OpenID、支付宝OpenID、……】
     */
    @ApiModelProperty(value = "新用户关联ID【微信OpenID、支付宝OpenID、……】", required = false)
    private String NewUserRefID;

    public int getCount() {
        return Count;
    }

    public void setCount(int Count) {
        this.Count = Count;
    }

    public String getNewUserRefID() {
        return NewUserRefID;
    }

    public void setNewUserRefID(String NewUserRefID) {
        this.NewUserRefID = NewUserRefID;
    }
}
