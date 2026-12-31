package com.jd.mallcoo.custom.mp.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;


public class GetRewardListRes extends BaseDto {

    /**
     * Mallcoo奖赏编码
     * 传入mallcoo创建奖赏后生成的编号，此编码必须唯一
     */
    @ApiModelProperty(value = "Mallcoo奖赏编码")
    private String mallcooRewardCode;

    /**
     * 奖赏类型
     * 选项，具体看下方明细表
     */
    @ApiModelProperty(value = "奖赏类型")
    private Integer rewardType;

    /**
     * 奖赏名称
     */
    @ApiModelProperty(value = "奖赏名称")
    private String rewardName;

    /**
     * 奖赏数量
     */
    @ApiModelProperty(value = "奖赏数量")
    private Integer inventoryQuantity;

    /**
     * 兑换开始时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "兑换开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime redempBeginDate;

    /**
     * 兑换结束时间
     * 时间格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "兑换结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime redempEndDate;


    /**
     * 状态
     * 选项，具体看下方明细表
     * 100000000	草稿  == MP 后台 异常状态
     * 100000001	启用
     * 100000002	停用
     */
    @ApiModelProperty(value = "状态")
    private Integer statusCode;

    /**
     * 数据同步状态
     * 1-正常：CRM系统数据创建/更新同步均成功
     * 2-CRM同步失败：CRM系统创建
     */
    @ApiModelProperty(value = "数据同步状态")
    private Integer crmSyncStatus;


    @ApiModelProperty(value = "奖赏标签")
    private String rewardTag;

    public Integer getCrmSyncStatus() {
        return crmSyncStatus;
    }

    public void setCrmSyncStatus(Integer crmSyncStatus) {
        this.crmSyncStatus = crmSyncStatus;
    }

    public String getRewardTag() {
        return rewardTag;
    }

    public void setRewardTag(String rewardTag) {
        this.rewardTag = rewardTag;
    }

    public String getMallcooRewardCode() {
        return mallcooRewardCode;
    }

    public void setMallcooRewardCode(String mallcooRewardCode) {
        this.mallcooRewardCode = mallcooRewardCode;
    }

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public String getRewardName() {
        return rewardName;
    }

    public void setRewardName(String rewardName) {
        this.rewardName = rewardName;
    }

    public Integer getInventoryQuantity() {
        return inventoryQuantity;
    }

    public void setInventoryQuantity(Integer inventoryQuantity) {
        this.inventoryQuantity = inventoryQuantity;
    }

    public LocalDateTime getRedempBeginDate() {
        return redempBeginDate;
    }

    public void setRedempBeginDate(LocalDateTime redempBeginDate) {
        this.redempBeginDate = redempBeginDate;
    }

    public LocalDateTime getRedempEndDate() {
        return redempEndDate;
    }

    public void setRedempEndDate(LocalDateTime redempEndDate) {
        this.redempEndDate = redempEndDate;
    }

    public Integer getStatusCode() {
        return statusCode;
    }

    public void setStatusCode(Integer statusCode) {
        this.statusCode = statusCode;
    }
}
