package com.jd.mallcoo.custom.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.discount.RightsDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-05
 */
public class MedalDiscountsDto {


    /**
     * 权益明细
     */
    @JsonProperty("RightsList")
    @ApiModelProperty(value = "权益明细",name = "RightsList")
    private List<RightsDto> rightsList ;

    /**
     * 规则名称
     */
    @JsonProperty("RuleName")
    @ApiModelProperty(value = "规则名称",name = "RuleName")
    private String ruleName ;

    /**
     * 是否支持权益叠加
     */
    @JsonProperty("HasDiscountOverlay")
    @ApiModelProperty(value = "是否支持权益叠加",name = "HasDiscountOverlay")
    private boolean hasDiscountOverlay;

    public List<RightsDto> getRightsList() {
        return rightsList;
    }

    public void setRightsList(List<RightsDto> rightsList) {
        this.rightsList = rightsList;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public boolean isHasDiscountOverlay() {
        return hasDiscountOverlay;
    }

    public void setHasDiscountOverlay(boolean hasDiscountOverlay) {
        this.hasDiscountOverlay = hasDiscountOverlay;
    }
}
