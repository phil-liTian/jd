package com.jd.mallcoo.service.contract.dto.v1.putin.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author gelian
 * @date 2025/2/11
 */
@ApiModel("卡券投放")
public class PutInEntity {

    @ApiModelProperty(value = "卡券ID", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "投放ID", required = false)
    private long PutInID;

    @ApiModelProperty(value = "券平台类别（PlatformType枚举）", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "支持的能力集合（SupportAbility枚举）", required = false)
    private List<Integer> IncludeSupportList;

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long CardVoucherRuleID) {
        this.CardVoucherRuleID = CardVoucherRuleID;
    }

    public long getPutInID() {
        return PutInID;
    }

    public void setPutInID(long PutInID) {
        this.PutInID = PutInID;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int PlatformType) {
        this.PlatformType = PlatformType;
    }

    public List<Integer> getIncludeSupportList() {
        return IncludeSupportList;
    }

    public void setIncludeSupportList(List<Integer> IncludeSupportList) {
        this.IncludeSupportList = IncludeSupportList;
    }
}
