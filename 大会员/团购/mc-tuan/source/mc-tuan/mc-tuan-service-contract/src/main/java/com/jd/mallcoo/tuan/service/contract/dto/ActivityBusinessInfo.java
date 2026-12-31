package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 活动业务信息
 */
@Data
public class ActivityBusinessInfo {

    /**
     * 业务订单号
     */
    @JsonProperty("BusinessOrderId")
    private String businessOrderId;

    /**
     * 业务类型
     */
    @JsonProperty("BusinessType")
    private Integer businessType;

    /**
     * 次数
     */
    @JsonProperty("Count")
    private Integer count;
}