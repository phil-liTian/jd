package com.jd.mallcoo.open.api.web.model.coupon.v2.param;

import com.jd.mallcoo.open.api.web.model.coupon.v2.entity.CancelUseIn;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.List;

/**
 * 核销撤销接口[参数]
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CancelUseParamV2 {

    /**
     * 待撤销券集合[必填]
     */
    @JsonProperty("CouponInfoList")
    private List<CancelUseIn> couponInfoList = new ArrayList<>();
}
