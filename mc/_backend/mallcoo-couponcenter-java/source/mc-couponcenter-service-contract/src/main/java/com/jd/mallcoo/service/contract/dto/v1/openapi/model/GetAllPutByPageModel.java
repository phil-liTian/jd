package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 分页获取指定商场所有的投放信息 接口回参model
 */
@ApiModel("分页获取指定商场所有的投放信息 接口回参model")
public class GetAllPutByPageModel {

    @ApiModelProperty(value = "券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "投放ID（加密后的投放ID，专用于开放平台）", required = false)
    private String ID;

    @ApiModelProperty(value = "投放库存总数", required = false)
    private int PutStoreCount;

    @ApiModelProperty(value = "投放剩余库存", required = false)
    private int PutStoreOverCount;

    @ApiModelProperty(value = "投放渠道ID", required = false)
    private long PutInChannelID;

    @ApiModelProperty(value = "投放渠道名", required = false)
    private String PutInChannelName;

    @ApiModelProperty(value = "第三方ID", required = false)
    private String ThirdPartyID;

    @ApiModelProperty(value = "第三方名称", required = false)
    private String ThirdPartyName;

    @ApiModelProperty(value = "第三方ID子项ID(比如优惠的奖励计划ID)", required = false)
    private String ThirdPartyItemID;

    @ApiModelProperty(value = "创建时间", required = false)
    private LocalDateTime CreateTime;

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }

    public String getID() {
        return ID;
    }

    public void setID(String ID) {
        this.ID = ID;
    }

    public int getPutStoreCount() {
        return PutStoreCount;
    }

    public void setPutStoreCount(int putStoreCount) {
        PutStoreCount = putStoreCount;
    }

    public int getPutStoreOverCount() {
        return PutStoreOverCount;
    }

    public void setPutStoreOverCount(int putStoreOverCount) {
        PutStoreOverCount = putStoreOverCount;
    }

    public long getPutInChannelID() {
        return PutInChannelID;
    }

    public void setPutInChannelID(long putInChannelID) {
        PutInChannelID = putInChannelID;
    }

    public String getPutInChannelName() {
        return PutInChannelName;
    }

    public void setPutInChannelName(String putInChannelName) {
        PutInChannelName = putInChannelName;
    }

    public String getThirdPartyID() {
        return ThirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        ThirdPartyID = thirdPartyID;
    }

    public String getThirdPartyName() {
        return ThirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        ThirdPartyName = thirdPartyName;
    }

    public String getThirdPartyItemID() {
        return ThirdPartyItemID;
    }

    public void setThirdPartyItemID(String thirdPartyItemID) {
        ThirdPartyItemID = thirdPartyItemID;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        CreateTime = createTime;
    }
}
