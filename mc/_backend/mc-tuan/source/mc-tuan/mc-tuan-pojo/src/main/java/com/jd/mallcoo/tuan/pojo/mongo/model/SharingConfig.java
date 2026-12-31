package com.jd.mallcoo.tuan.pojo.mongo.model;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 分账配置
 */
@Data
public class SharingConfig {

    /**
     * 是否支持分账
     */
    @Field("EnableShareProfit")
    private boolean enableShareProfit;

    /**
     * 支付中心商场抽佣账号Id
     */
    @Field("MallCommissionMchId")
    private long mallCommissionMchId;

    /**
     * 团购自动分账开始时间
     */
    @Field("AutoShareHours")
    private int autoShareHours;
}
