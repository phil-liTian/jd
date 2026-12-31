package com.jd.mallcoo.custom.mp.contract.response.jiatinghui;


import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionCardRuleDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionShopDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetCouponMappingInfoResponse extends BaseDto {

    @ApiModelProperty(value = "配置编号")
    private String configNo;

    @ApiModelProperty(value = "猫酷券ID")
    private long ruleID;

    @ApiModelProperty(value = "猫酷券规则编码")
    private String ruleNo;

    @ApiModelProperty(value = "猫酷券名称")
    private String name;

    @ApiModelProperty(value = "畅泊券ID")
    private String refRuleID;

    @ApiModelProperty(value = "畅泊券名称")
    private String refName;

    /**
     * 配置状态 0：草稿 1: 上架 2：下架
     */
    @ApiModelProperty(value = "配置状态")
    private int status;

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getRefRuleID() {
        return refRuleID;
    }

    public void setRefRuleID(String refRuleID) {
        this.refRuleID = refRuleID;
    }

    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
