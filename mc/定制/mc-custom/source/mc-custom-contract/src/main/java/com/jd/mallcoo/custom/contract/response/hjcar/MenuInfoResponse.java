package com.jd.mallcoo.custom.contract.response.hjcar;

import io.swagger.annotations.ApiModelProperty;

public class MenuInfoResponse {
    @ApiModelProperty(value = "单次购买时长（天）")
    private Integer day;
    @ApiModelProperty(value = "套餐名称")
    private String title;

    @ApiModelProperty(value = "套餐金额")
    private String amount;

    @ApiModelProperty(value = "第三方规则ID")
    private String ruleID;

    @ApiModelProperty(value = "套餐须知")
    private String des;

    public Integer getDay() {
        return day;
    }

    public void setDay(Integer day) {
        this.day = day;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getAmount() {
        return amount;
    }

    public void setAmount(String amount) {
        this.amount = amount;
    }

    public String getRuleID() {
        return ruleID;
    }

    public void setRuleID(String ruleID) {
        this.ruleID = ruleID;
    }

    public String getDes() {
        return des;
    }

    public void setDes(String des) {
        this.des = des;
    }
}
