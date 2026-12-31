package com.jd.mallcoo.custom.mp.contract.response.hjcar;

import io.swagger.annotations.ApiModelProperty;

public class MenuInfoModel {

    @ApiModelProperty(value = "套餐名称")
    private String title;

    @ApiModelProperty(value = "套餐金额")
    private String amount;

    @ApiModelProperty(value = "第三方规则ID")
    private String ruleID;

    @ApiModelProperty(value = "套餐须知")
    private String des;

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
