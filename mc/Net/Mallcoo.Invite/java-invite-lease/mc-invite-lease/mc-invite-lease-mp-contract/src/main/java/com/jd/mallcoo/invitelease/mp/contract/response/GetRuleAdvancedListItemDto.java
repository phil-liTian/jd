package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 满赠子规则项DTO
 * @author mallcoo
 */
@Schema(description = "满赠子规则项DTO")
public class GetRuleAdvancedListItemDto extends BaseDTO {

    @Schema(description = "满赠子规则ID")
    @JsonProperty("IARID")
    private Integer iarId;

    @Schema(description = "满赠子规则名称")
    @JsonProperty("IARName")
    private String iarName;

    public Integer getIarId() {
        return iarId;
    }

    public void setIarId(Integer iarId) {
        this.iarId = iarId;
    }

    public String getIarName() {
        return iarName;
    }

    public void setIarName(String iarName) {
        this.iarName = iarName;
    }
}