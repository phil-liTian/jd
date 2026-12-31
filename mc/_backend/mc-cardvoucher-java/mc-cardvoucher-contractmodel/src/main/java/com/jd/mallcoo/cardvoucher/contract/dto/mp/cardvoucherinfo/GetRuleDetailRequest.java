package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 获取券模板详情 接口入参DTO
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "获取券模板详情接口入参DTO")
public class GetRuleDetailRequest extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商户ID
     */
    @Schema(description = "商户ID")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 券模板ID
     */
    @Schema(description = "券模板ID")
    @JsonProperty("CVRID")
    private Long cvrid;
}
