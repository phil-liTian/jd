package com.jd.mallcoo.open.api.web.model.coupon.param;

import com.jd.mallcoo.open.api.web.model.coupon.entity.CancelUseIn;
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
public class CancelUseParam {

    /**
     * 待撤销券集合[必填]
     */
    @JsonProperty("CouponInfoList")
    private List<CancelUseIn> couponInfoList = new ArrayList<>();

    /**
     * 变更平台[必填] 1:Web端 2:IOS 3:Android 4:微信 5:其它
     */
    @JsonProperty("ChangePlatform")
    private Integer changePlatform;
}
