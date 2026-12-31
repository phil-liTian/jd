package com.jd.mallcoo.service.inner.contract.v1.coupon.model;

import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerUseCoupon_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.ArrayList;
import java.util.List;

/**
 * 核销返回 内部接口
 */
@ApiModel("核销返回 内部接口")
public class InnerUseCouponModel {
    /**
     * 商场ID
     */
    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    /**
     * 核销详情集合
     */
    @ApiModelProperty(value = "核销详情集合", required = false)
    private List<InnerUseCoupon_Out> UseInfoList;

    /**
     * 默认构造函数
     */
    public InnerUseCouponModel() {
        UseInfoList = new ArrayList<>();
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public List<InnerUseCoupon_Out> getUseInfoList() {
        return UseInfoList;
    }

    public void setUseInfoList(List<InnerUseCoupon_Out> UseInfoList) {
        this.UseInfoList = UseInfoList;
    }
}
