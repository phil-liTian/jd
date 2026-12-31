package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.GetCouponInfoByUseState_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * 获取当前用户在特点商户下指定使用状态的券列表接口回参
 */
@ApiModel("获取当前用户在特点商户下指定使用状态的券列表接口回参")
public class GetCouponByUseStateModel {

    @ApiModelProperty(value = "券详情集合", required = false)
    private List<GetCouponInfoByUseState_Out> CouponInfoList;

    @ApiModelProperty(value = "当前查询条件下的数据总数量", required = false)
    private int Count;

    public GetCouponByUseStateModel() {
        CouponInfoList = new ArrayList<>();
    }

    public List<GetCouponInfoByUseState_Out> getCouponInfoList() {
        return CouponInfoList;
    }

    public void setCouponInfoList(List<GetCouponInfoByUseState_Out> couponInfoList) {
        CouponInfoList = couponInfoList;
    }

    public int getCount() {
        return Count;
    }

    public void setCount(int count) {
        Count = count;
    }
}
