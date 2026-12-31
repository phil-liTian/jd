package com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 商户级 卡券列表的Model
 */
@Data
@Schema(description = "商户级 卡券列表的Model")
@EqualsAndHashCode(callSuper = true)
public class ShopCardVoucherPageModel extends CardVoucherPageModel {

    /**
     * 券模板可以修改（true：可以，false：不行）
     */
    @JsonProperty("RuleCanEdit")
    @Schema(description = "券模板可以修改（true：可以，false：不行）")
    private Boolean ruleCanEdit;
}
