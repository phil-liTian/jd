package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 分账配置
 */
@Data
public class SharingConfigDto {

    /**
     * 是否支持分账
     */
    @JsonProperty("EnableShareProfit")
    private boolean enableShareProfit;

    /**
     * 支付中心商场抽佣账号Id
     */
    @JsonProperty("MallCommissionMchId")
    private long mallCommissionMchId;

    /**
     * 团购自动分账开始时间
     */
    @JsonProperty("AutoShareHours")
    private int autoShareHours;
}
