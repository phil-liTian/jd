package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetUserAppointCouponList_Lapp_Out;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 获取某商场下用户指定的券 出参
 */
@Data
@Schema(description = "获取某商场下用户指定的券出参")
public class GetUserAppointCouponListLappModel implements Serializable {

    private static final long serialVersionUID = 1L;

    @Schema(description = "券列表")
    @JsonProperty("CouponList")
    private List<GetUserAppointCouponList_Lapp_Out> couponList;
}
