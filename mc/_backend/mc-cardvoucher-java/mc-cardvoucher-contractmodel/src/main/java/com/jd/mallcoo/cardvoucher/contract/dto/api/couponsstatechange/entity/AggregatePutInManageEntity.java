package com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 卡券投放聚合数据
 */
@Data
@Schema(description = "卡券投放聚合数据")
public class AggregatePutInManageEntity implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券ID
     */
    @Schema(description = "卡券ID")
    @JsonProperty("ID")
    private Long id;

    /**
     * 投放渠道数量
     */
    @Schema(description = "投放渠道数量")
    @JsonProperty("Count")
    private Integer count;
}
