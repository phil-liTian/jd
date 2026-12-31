package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model;

import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.UseCoupon_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * 券核销接口 返回结果
 */
@ApiModel("券核销接口 返回结果")
public class UseCouponModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "核销详情集合", required = false)
    private List<UseCoupon_Out> UseInfoList;

    public UseCouponModel() {
        UseInfoList = new ArrayList<>();
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public List<UseCoupon_Out> getUseInfoList() {
        return UseInfoList;
    }

    public void setUseInfoList(List<UseCoupon_Out> UseInfoList) {
        this.UseInfoList = UseInfoList;
    }
}
