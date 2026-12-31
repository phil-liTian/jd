package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据第三方券码，批量获取其对应的券ID信息 回参
 */
@ApiModel("根据第三方券码，批量获取其对应的券ID信息 回参")
public class GetTPVCodeInfoListModel {

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "卡券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "卡券ID", required = false)
    private long CardVoucherInfoID;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String vCode) {
        VCode = vCode;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        CardVoucherRuleID = cardVoucherRuleID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }

    public long getCardVoucherInfoID() {
        return CardVoucherInfoID;
    }

    public void setCardVoucherInfoID(long cardVoucherInfoID) {
        CardVoucherInfoID = cardVoucherInfoID;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }
}
