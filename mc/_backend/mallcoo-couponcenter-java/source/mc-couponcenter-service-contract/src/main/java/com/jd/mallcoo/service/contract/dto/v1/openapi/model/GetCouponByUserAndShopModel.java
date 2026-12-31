package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.GetCouponByUserAndShop_CouponInfo;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * 获取当前用户在特点商户下可以核销的券列表接口[返回结果]
 */
@ApiModel("获取当前用户在特点商户下可以核销的券列表接口[返回结果]")
public class GetCouponByUserAndShopModel {

    @ApiModelProperty(value = "券详情集合", required = false)
    private List<GetCouponByUserAndShop_CouponInfo> CouponInfoList;

    @ApiModelProperty(value = "当前查询条件下的数据总数量", required = false)
    private int Count;

    public GetCouponByUserAndShopModel() {
        CouponInfoList = new ArrayList<>();
    }

    public List<GetCouponByUserAndShop_CouponInfo> getCouponInfoList() {
        return CouponInfoList;
    }

    public void setCouponInfoList(List<GetCouponByUserAndShop_CouponInfo> couponInfoList) {
        CouponInfoList = couponInfoList;
    }

    public int getCount() {
        return Count;
    }

    public void setCount(int count) {
        Count = count;
    }
}
