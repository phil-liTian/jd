package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 投放信息
 */
@Data
@Schema(description = "投放信息")
public class SaveMPPutInCouponParam_PutInInfo implements Serializable {

    private static final long serialVersionUID = 1L;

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
     * 券模板名称
     */
    @JsonProperty("CVRName")
    @Schema(description = "券模板名称")
    private String cvrName;

    /**
     * 券模板编号
     */
    @JsonProperty("CVRRuleNo")
    @Schema(description = "券模板编号")
    private String cvrRuleNo;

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
