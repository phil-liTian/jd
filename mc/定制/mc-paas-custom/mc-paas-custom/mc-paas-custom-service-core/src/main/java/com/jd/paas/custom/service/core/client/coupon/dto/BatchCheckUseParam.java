package com.jd.paas.custom.service.core.client.coupon.dto;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/6 11:42
 * @Desc TODO
 */
@Data
public class BatchCheckUseParam {

    private Long mallId;
    private Long useShopID;
    private int changeChannel = 19;
    private List<CheckVCode> useInfoList;
    private double orderAmount;

    @Data
    @AllArgsConstructor
    @NoArgsConstructor
    public static class CheckVCode{
        private String vCode;
    }
}
