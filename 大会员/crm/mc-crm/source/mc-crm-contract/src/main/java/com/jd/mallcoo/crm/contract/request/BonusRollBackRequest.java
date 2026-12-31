package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

@ApiModel(value="积分回滚")
public class BonusRollBackRequest {

    @ApiModelProperty(value = "应用一级渠道")
    private String channel1 ;

    @ApiModelProperty(value = "应用二级渠道")
    private String channel2 ;

    @ApiModelProperty(value = "应用三级渠道")
    private String channel3 ;

    @ApiModelProperty(value = "项目ID")
    private long projectID ;

    public String getChannel1() {
        return channel1;
    }

    public void setChannel1(String channel1) {
        this.channel1 = channel1;
    }

    public String getChannel2() {
        return channel2;
    }

    public void setChannel2(String channel2) {
        this.channel2 = channel2;
    }

    public String getChannel3() {
        return channel3;
    }

    public void setChannel3(String channel3) {
        this.channel3 = channel3;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public int getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(int bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public String getRollBackRefID() {
        return rollBackRefID;
    }

    public void setRollBackRefID(String rollBackRefID) {
        this.rollBackRefID = rollBackRefID;
    }

    public String getBusinessSourceID() {
        return businessSourceID;
    }

    public void setBusinessSourceID(String businessSourceID) {
        this.businessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }


    @ApiModelProperty(value = "用户ID")
    private long userID ;

    @ApiModelProperty("用户外部编号")
    private String userRefId;

    @ApiModelProperty(value = "积分")
    private BigDecimal bonus ;

    @ApiModelProperty(value = "关联唯一单号")
    private String refID ;

    @ApiModelProperty(value = "积分动作")
    private int bonusAction ;

    @ApiModelProperty(value = "积分原因")
    private String reason ;

    @ApiModelProperty(value = "预留拓展字段")
    private String other ;

    @ApiModelProperty(value = "积分回滚单号")
    private String rollBackRefID ;

    @ApiModelProperty(value = "业务来源ID")
    private String businessSourceID ;

    @ApiModelProperty(value = "业务来源自定义数据")
    private String businessSourceData ;

    public long getProjectID() {
        return projectID;
    }

    public void setProjectID(long projectID) {
        this.projectID = projectID;
    }
}
