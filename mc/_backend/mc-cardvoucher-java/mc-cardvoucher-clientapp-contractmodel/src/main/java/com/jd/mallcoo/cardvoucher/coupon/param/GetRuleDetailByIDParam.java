package com.jd.mallcoo.cardvoucher.coupon.param;


import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

/**
 * 根据券模板ID获取其对应的券模板详细信息 接口入参DTO
 */
@Tag(name="根据券模板ID获取其对应的券模板详细信息 接口入参DTO")
public class GetRuleDetailByIDParam {

    @Schema(description = "券模板ID", required = true)
    private long RuleID;

    public long getRuleID() {
        return RuleID;
    }

    public void setRuleID(long RuleID) {
        this.RuleID = RuleID;
    }
}
