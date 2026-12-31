package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 券选择
 */
@Data
@Schema(description = "券选择")
public class OptCouponParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 发券表ID
     */
    @JsonProperty("ID")
    @Schema(description = "发券表ID")
    private Long id;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmid;

    /**
     * 选择券张数
     */
    @JsonProperty("OptNumber")
    @Schema(description = "选择券张数")
    private Integer optNumber;
}
