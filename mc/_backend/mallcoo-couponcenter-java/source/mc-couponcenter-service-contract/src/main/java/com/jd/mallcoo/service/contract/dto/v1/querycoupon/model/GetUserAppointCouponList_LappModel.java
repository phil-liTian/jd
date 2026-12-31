package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.GetUserAppointCouponList_Lapp_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取某商场下用户指定的券 出参
 */
@ApiModel("获取某商场下用户指定的券 出参")
public class GetUserAppointCouponList_LappModel {

    @ApiModelProperty(value = "实体集合", required = false)
    private List<GetUserAppointCouponList_Lapp_Out> GetUserAppointCoupon_LappOutList;

    public List<GetUserAppointCouponList_Lapp_Out> getGetUserAppointCoupon_LappOutList() {
        return GetUserAppointCoupon_LappOutList;
    }

    public void setGetUserAppointCoupon_LappOutList(List<GetUserAppointCouponList_Lapp_Out> getUserAppointCoupon_LappOutList) {
        GetUserAppointCoupon_LappOutList = getUserAppointCoupon_LappOutList;
    }
}
