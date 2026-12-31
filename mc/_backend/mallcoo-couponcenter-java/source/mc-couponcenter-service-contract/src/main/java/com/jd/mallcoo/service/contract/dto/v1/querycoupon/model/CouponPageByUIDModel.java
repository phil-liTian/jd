package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.CouponPageByUID_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据UID查询该用户所有指定的券
 */
@ApiModel("根据UID查询该用户所有指定的券")
public class CouponPageByUIDModel {

    @ApiModelProperty(value = "实体集合", required = false)
    private List<CouponPageByUID_Out> CouponPageByUIDList;

    @ApiModelProperty(value = "符合当前查询条件的总条数", required = false)
    private long Count;

    // Getters and Setters
    public List<CouponPageByUID_Out> getCouponPageByUIDList() {
        return CouponPageByUIDList;
    }

    public void setCouponPageByUIDList(List<CouponPageByUID_Out> couponPageByUIDList) {
        CouponPageByUIDList = couponPageByUIDList;
    }

    public long getCount() {
        return Count;
    }

    public void setCount(long count) {
        Count = count;
    }
}
