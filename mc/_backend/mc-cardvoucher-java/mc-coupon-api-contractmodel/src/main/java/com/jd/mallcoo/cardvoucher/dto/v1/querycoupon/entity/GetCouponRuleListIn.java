package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取券模板集合入参实体
 */
@Data
public class GetCouponRuleListIn {

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 投放ID
     */
    @JsonProperty("PutInID")
    @Schema(description = "投放ID")
    private Long putInID;
}
