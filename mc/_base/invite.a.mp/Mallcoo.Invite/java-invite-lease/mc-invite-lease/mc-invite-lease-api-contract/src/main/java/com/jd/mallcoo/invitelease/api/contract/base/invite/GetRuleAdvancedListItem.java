package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取规则高级列表项
 */
@Data
@Schema(description = "获取规则高级列表项")
public class GetRuleAdvancedListItem {
    /**
     * 满赠子规则ID
     */
    @JsonProperty("IARID")
    @Schema(description = "满赠子规则ID")
    private Integer iARID;

    /**
     * 满赠子规则名称
     */
    @JsonProperty("IARName")
    @Schema(description = "满赠子规则名称")
    private String iARName;
}