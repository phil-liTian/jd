package com.jd.paas.custom.service.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/6 16:53
 * @Desc TODO
 */
@Data
public class CancelVerifyParam {
    @JsonProperty("isAllowCouponConfig")
    private boolean isAllowCouponConfig;
    private int changeChannel = 19;
    private long changePeopleID;
    private String changePeople;
    private int changePlatform = 2;
    private List<CancelVerifyCoupon> couponInfoList;

    @Data
    public static class CancelVerifyCoupon{
        private long mallID;
        private Long shopID;
        private Long userID;
        private String vCode;
        private List<Integer> cancelTypeList;
        private String cancelDesc;
    }
}
