package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@ApiModel(value = "积分变更")
public class ModifyMemberBonusRequest {
    @ApiModelProperty(value = "应用一级渠道")
    private String Channel1;
    @ApiModelProperty(value = "应用二级渠道")
    private String Channel2;
    @ApiModelProperty(value = "应用三级渠道")
    private String Channel3;
    @ApiModelProperty(value = "拓展渠道")
    private String Expand;
//    @ApiModelProperty(value = "集团ID")
//    public Long GroupId;
    @ApiModelProperty(value = "积分池ID")
    private Long BonusPoolId;
    @ApiModelProperty(value = "项目ID")
    private Long projectId;
    @ApiModelProperty(value = "用户ID")
    private Long userId;
    @ApiModelProperty("用户外部编号")
    private String userRefId;
    @ApiModelProperty(value = "积分")
    private BigDecimal Bonus;
    @ApiModelProperty(value = "关联唯一单号")
    private String RefID;
    @ApiModelProperty(value = "积分动作")
    private Integer BonusAction;
    @ApiModelProperty(value = "积分原因")
    private String Reason;
    @ApiModelProperty(value = "预留拓展字段")
    private String Other;
    @ApiModelProperty(value = "第三方积分接口操作密码")
    private String Pwd;
    @ApiModelProperty(value = "积分操作时间")
    private LocalDateTime BonusTime;
    @ApiModelProperty(value = "记录创建人ID")
    private Long CreatorID;
    @ApiModelProperty(value = "创建人")
    private String Creator;
    @ApiModelProperty(value = "是否只计算")
    private Boolean isOnlyCheck;
    @ApiModelProperty(value = "业务来源ID{开放平台：1}")
    private String BusinessSourceID;
    @ApiModelProperty(value = "业务来源自定义数据")
    private String BusinessSourceData;
    @ApiModelProperty(value = "积分过期时间")
    private LocalDateTime BonusClearTime;

    public LocalDateTime getBonusClearTime() {
        return BonusClearTime;
    }

    public void setBonusClearTime(LocalDateTime bonusClearTime) {
        BonusClearTime = bonusClearTime;
    }

    public String getChannel1() {
        return Channel1;
    }

    public void setChannel1(String channel1) {
        Channel1 = channel1;
    }

    public String getChannel2() {
        return Channel2;
    }

    public void setChannel2(String channel2) {
        Channel2 = channel2;
    }

    public String getChannel3() {
        return Channel3;
    }

    public void setChannel3(String channel3) {
        Channel3 = channel3;
    }

    public String getExpand() {
        return Expand;
    }

    public void setExpand(String expand) {
        Expand = expand;
    }

    public Long getBonusPoolId() {
        return BonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        BonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public BigDecimal getBonus() {
        return Bonus;
    }

    public void setBonus(BigDecimal bonus) {
        Bonus = bonus;
    }

    public String getRefID() {
        return RefID;
    }

    public void setRefID(String refID) {
        RefID = refID;
    }

    public Integer getBonusAction() {
        return BonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        BonusAction = bonusAction;
    }

    public String getReason() {
        return Reason;
    }

    public void setReason(String reason) {
        Reason = reason;
    }

    public String getOther() {
        return Other;
    }

    public void setOther(String other) {
        Other = other;
    }

    public String getPwd() {
        return Pwd;
    }

    public void setPwd(String pwd) {
        Pwd = pwd;
    }

    public LocalDateTime getBonusTime() {
        return BonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        BonusTime = bonusTime;
    }

    public Long getCreatorID() {
        return CreatorID;
    }

    public void setCreatorID(Long creatorID) {
        CreatorID = creatorID;
    }

    public String getCreator() {
        return Creator;
    }

    public void setCreator(String creator) {
        Creator = creator;
    }

    public Boolean getOnlyCheck() {
        return isOnlyCheck;
    }

    public void setOnlyCheck(Boolean onlyCheck) {
        isOnlyCheck = onlyCheck;
    }

    public String getBusinessSourceID() {
        return BusinessSourceID;
    }

    public void setBusinessSourceID(String businessSourceID) {
        BusinessSourceID = businessSourceID;
    }

    public String getBusinessSourceData() {
        return BusinessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        BusinessSourceData = businessSourceData;
    }
}
