package com.jd.mallcoo.service.contract.dto.v1.openapi.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 投放信息
 */
@ApiModel("投放信息")
public class GetAllPut_Out {

    @ApiModelProperty(value = "投放ID（加密后的投放ID，专用于开放平台）", required = false)
    private String ID;

    @ApiModelProperty(value = "投放库存总数", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "投放剩余库存", required = false)
    private int StoreOverCount;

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

    public String getID() {
        return ID;
    }

    public void setID(String ID) {
        this.ID = ID;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int storeCount) {
        StoreCount = storeCount;
    }

    public int getStoreOverCount() {
        return StoreOverCount;
    }

    public void setStoreOverCount(int storeOverCount) {
        StoreOverCount = storeOverCount;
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
