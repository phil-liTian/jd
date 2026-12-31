package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券投放信息
 */
@Data
@Schema(description = "券投放信息")
public class PutInCouponInfo {

    /**
     * 是否新增
     */
    @JsonProperty("IsNewAdd")
    @Schema(description = "是否新增")
    private Boolean isNewAdd;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmid;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 投放库存
     */
    @JsonProperty("StoreCount")
    @Schema(description = "投放库存")
    private Integer storeCount;

    /**
     * 每人最多领取
     */
    @JsonProperty("EPMaxGet")
    @Schema(description = "每人最多领取")
    private Integer epMaxGet;
}
