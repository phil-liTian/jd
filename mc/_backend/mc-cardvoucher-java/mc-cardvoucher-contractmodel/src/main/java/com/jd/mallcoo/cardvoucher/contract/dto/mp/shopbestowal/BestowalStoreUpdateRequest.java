package com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 商户赠品库存更新请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "商户赠品库存更新请求")
public class BestowalStoreUpdateRequest extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商户ID【必填】
     */
    @Schema(description = "商户ID【必填】")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 要修改的券模板ID【必填】
     */
    @Schema(description = "要修改的券模板ID【必填】")
    @JsonProperty("RuleID")
    private Long ruleID;

    /**
     * 修改的库存数量（正数是增加，负数是减少）【必填】
     */
    @Schema(description = "修改的库存数量（正数是增加，负数是减少）【必填】")
    @JsonProperty("Count")
    private Integer count;
}
