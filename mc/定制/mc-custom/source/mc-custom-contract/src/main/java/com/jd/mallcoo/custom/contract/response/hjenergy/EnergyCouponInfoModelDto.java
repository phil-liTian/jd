package com.jd.mallcoo.custom.contract.response.hjenergy;

import io.swagger.annotations.ApiModelProperty;
import java.io.Serializable;

/**
 * 绿能种树送券
 */
public class EnergyCouponInfoModelDto implements Serializable {
    public EnergyCouponInfoModelDto() {
    }

    @ApiModelProperty(value = "券编号")
    private String ruleNo;

    @ApiModelProperty(value = "券类型")
    private Integer type;

    @ApiModelProperty(value = "券类型名称")
    private String typeName;

    @ApiModelProperty(value = "券名称")
    private String couponName;

    @ApiModelProperty(value = "券名称-副标题")
    private String subName;

    @ApiModelProperty(value = "券Icon")
    private String icon;

    @ApiModelProperty(value = "券ID")
    private long ruleID;


    /**券 有效期 备注*/
    @ApiModelProperty(value = "券 有效期 备注")
    private String couponYXQ;

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getSubName() {
        return subName;
    }

    public void setSubName(String subName) {
        this.subName = subName;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getCouponYXQ() {
        return couponYXQ;
    }

    public void setCouponYXQ(String couponYXQ) {
        this.couponYXQ = couponYXQ;
    }
}
