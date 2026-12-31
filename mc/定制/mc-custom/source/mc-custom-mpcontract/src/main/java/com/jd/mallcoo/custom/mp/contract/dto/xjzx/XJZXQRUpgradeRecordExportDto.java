package com.jd.mallcoo.custom.mp.contract.dto.xjzx;

import java.time.LocalDateTime;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;

import io.swagger.annotations.ApiModelProperty;

/**
 * 新嘉中心 - 扫码升级参与记录 导出DTO
 * <p>
 * 专用于 Excel 导出场景：
 * - 时间字段：原 LocalDateTime 字段标记 @ExcelIgnore；通过镜像 String 字段（xxxStr） + setter 内自动格式化 写入 Excel
 * - 按导出列顺序定义 @ExcelProperty
 */
public class XJZXQRUpgradeRecordExportDto {

    @ApiModelProperty("活动配置ID")
    @ExcelProperty(value = "活动配置ID", index = 0)
    private long configID;

    @ApiModelProperty("二维码")
    @ExcelProperty(value = "二维码", index = 1)
    private String vCode;

    @ApiModelProperty("是否已使用")
    @ExcelProperty(value = "是否已使用", index = 2)
    private String isUseStr;

    @ApiModelProperty("用户ID")
    @ExcelProperty(value = "用户ID", index = 3)
    private long userId;

    @ApiModelProperty("手机号")
    @ExcelProperty(value = "手机号", index = 4)
    private String mobile;

    @ApiModelProperty("会员卡号")
    @ExcelProperty(value = "会员卡号", index = 5)
    private String cardNo;

    @ApiModelProperty("领取时间")
    @ExcelIgnore
    private LocalDateTime rewardTime;
    @ExcelProperty(value = "领取时间", index = 6)
    private String rewardTimeStr;

    @ApiModelProperty("升级前等级名称")
    @ExcelProperty(value = "升级前等级名称", index = 7)
    private String cardTypeNameBefore;

    @ApiModelProperty("升级前等级ID")
    @ExcelProperty(value = "升级前等级ID", index = 8)
    private Integer cardTypeIdBefore;

    @ApiModelProperty("升级后等级名称")
    @ExcelProperty(value = "升级后等级名称", index = 9)
    private String cardTypeNameAfter;

    @ApiModelProperty("升级后等级ID")
    @ExcelProperty(value = "升级后等级ID", index = 10)
    private Long cardTypeIdAfter;

    @ApiModelProperty("升级前用户卡等级Level")
    @ExcelProperty(value = "升级前卡等级Level", index = 11)
    private Integer cardLevelBefore;

    @ApiModelProperty("目标卡等级Level")
    @ExcelProperty(value = "目标卡等级Level", index = 12)
    private Integer targetCardLevel;

    @ApiModelProperty("升级状态")
    @ExcelProperty(value = "升级状态", index = 13)
    private String upgradeStatusStr;

    @ApiModelProperty("是否新开卡")
    @ExcelProperty(value = "是否新开卡", index = 14)
    private String isNewCardStr;

    @ApiModelProperty("赠送积分值")
    @ExcelProperty(value = "赠送积分值", index = 15)
    private Integer pointValue;

    @ApiModelProperty("加积分状态")
    @ExcelProperty(value = "加积分状态", index = 16)
    private String pointStatusStr;

    @ApiModelProperty("增加积分操作唯一值")
    @ExcelProperty(value = "增加积分操作唯一值", index = 17)
    private String pointOperateNo;

    @ApiModelProperty("创建时间")
    @ExcelIgnore
    private LocalDateTime createTime;
    @ExcelProperty(value = "创建时间", index = 18)
    private String createTimeStr;

    public long getConfigID() {
        return configID;
    }

    public void setConfigID(long configID) {
        this.configID = configID;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public String getIsUseStr() {
        return isUseStr;
    }

    public void setIsUseStr(String isUseStr) {
        this.isUseStr = isUseStr;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public LocalDateTime getRewardTime() {
        return rewardTime;
    }

    public void setRewardTime(LocalDateTime rewardTime) {
        this.rewardTime = rewardTime;
        if (rewardTime != null) {
            this.rewardTimeStr = DateTimeUtil.getLocalDateTimeToStr(rewardTime, "");
        }
    }

    public String getRewardTimeStr() {
        return rewardTimeStr;
    }

    public void setRewardTimeStr(String rewardTimeStr) {
        this.rewardTimeStr = rewardTimeStr;
    }

    public String getCardTypeNameBefore() {
        return cardTypeNameBefore;
    }

    public void setCardTypeNameBefore(String cardTypeNameBefore) {
        this.cardTypeNameBefore = cardTypeNameBefore;
    }

    public Integer getCardTypeIdBefore() {
        return cardTypeIdBefore;
    }

    public void setCardTypeIdBefore(Integer cardTypeIdBefore) {
        this.cardTypeIdBefore = cardTypeIdBefore;
    }

    public String getCardTypeNameAfter() {
        return cardTypeNameAfter;
    }

    public void setCardTypeNameAfter(String cardTypeNameAfter) {
        this.cardTypeNameAfter = cardTypeNameAfter;
    }

    public Long getCardTypeIdAfter() {
        return cardTypeIdAfter;
    }

    public void setCardTypeIdAfter(Long cardTypeIdAfter) {
        this.cardTypeIdAfter = cardTypeIdAfter;
    }

    public Integer getCardLevelBefore() {
        return cardLevelBefore;
    }

    public void setCardLevelBefore(Integer cardLevelBefore) {
        this.cardLevelBefore = cardLevelBefore;
    }

    public Integer getTargetCardLevel() {
        return targetCardLevel;
    }

    public void setTargetCardLevel(Integer targetCardLevel) {
        this.targetCardLevel = targetCardLevel;
    }

    public String getUpgradeStatusStr() {
        return upgradeStatusStr;
    }

    public void setUpgradeStatusStr(String upgradeStatusStr) {
        this.upgradeStatusStr = upgradeStatusStr;
    }

    public String getIsNewCardStr() {
        return isNewCardStr;
    }

    public void setIsNewCardStr(String isNewCardStr) {
        this.isNewCardStr = isNewCardStr;
    }

    public Integer getPointValue() {
        return pointValue;
    }

    public void setPointValue(Integer pointValue) {
        this.pointValue = pointValue;
    }

    public String getPointStatusStr() {
        return pointStatusStr;
    }

    public void setPointStatusStr(String pointStatusStr) {
        this.pointStatusStr = pointStatusStr;
    }

    public String getPointOperateNo() {
        return pointOperateNo;
    }

    public void setPointOperateNo(String pointOperateNo) {
        this.pointOperateNo = pointOperateNo;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
        if (createTime != null) {
            this.createTimeStr = DateTimeUtil.getLocalDateTimeToStr(createTime, "");
        }
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

}