package com.jd.paas.custom.mp.core.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.annotation.Desensitized;
import com.jd.paas.custom.mp.contract.annotation.Mask;
import com.jd.paas.custom.mp.contract.desensitizeds.PermissionType;
import com.jd.paas.custom.mp.contract.base.BaseEntityDTO;
import com.jd.paas.custom.mp.core.export.converters.MaskConverter;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 体验卡兑换记录DTO
 */
@ApiModel("体验卡兑换记录DTO")
public class ExperienceCardExchangeDto extends BaseEntityDTO {

    /**
     * 活动ID
     */
    @ApiModelProperty(value = "活动ID")
    @ExcelProperty("活动ID")
    private Long activityId;

    /**
     * 活动名称
     */
    @ApiModelProperty(value = "活动名称")
    @ExcelProperty("活动名称")
    private String activityName;

    /**
     * 兑换时间
     */
    @ApiModelProperty(value = "兑换时间")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeTime;

    /**
     * 兑换项目ID
     */
    @ApiModelProperty(value = "兑换项目ID")
    @ExcelProperty("兑换项目ID")
    private Long exchangeProjectId;

    /**
     * 兑换项目名称
     */
    @ApiModelProperty(value = "兑换项目名称")
    @ExcelProperty("兑换项目名称")
    private String exchangeProjectName;

    /**
     * 项目所属区域code
     */
    @ApiModelProperty(value = "项目所属区域code")
    @ExcelProperty("项目所属区域code")
    private Long projectRegionCode;

    /**
     * 项目所属区域名称
     */
    @ApiModelProperty(value = "项目所属区域名称")
    @ExcelProperty("项目所属区域名称")
    private String projectRegionName;

    /**
     * 体验卡卡样编码
     */
    @ApiModelProperty(value = "体验卡卡样编码")
    @ExcelProperty("体验卡卡样编码")
    private String cardTypeId;

    /**
     * 体验卡有效天数
     */
    @ApiModelProperty(value = "体验卡有效天数")
    @ExcelProperty("体验卡有效天数")
    private Integer cardValidDays;

    /**
     * 体验卡有效期
     */
    @ApiModelProperty(value = "体验卡有效期")
    @ExcelIgnore
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime cardExpiryDate;

    /**
     * 用户ID
     */
    @Mask(type = Mask.MaskType.BOTH_ENDS, mode = Mask.MaskMode.PRESERVE, length = 1)
    @ApiModelProperty(value = "用户ID")
    @ExcelProperty(value = "用户ID", converter = MaskConverter.class)
    private String userId;

    /**
     * 用户名称
     */
    @Mask(type = Mask.MaskType.BOTH_ENDS, mode = Mask.MaskMode.PRESERVE, length = 1)
    @ApiModelProperty(value = "用户名称")
    @ExcelProperty(value = "用户名称", converter = MaskConverter.class)
    @Desensitized(regex = "([A-Za-z0-9_\\-\\u4e00-\\u9fa5]{1}).*([A-Za-z0-9_\\-\\u4e00-\\u9fa5]{1})", replacement = "$1****$2", type = PermissionType.Name)
    private String userName;

    /**
     * 用户手机号
     */
    @Mask(type = Mask.MaskType.BOTH_ENDS, mode = Mask.MaskMode.PRESERVE, length = 1)
    @ApiModelProperty(value = "用户手机号")
    @ExcelProperty(value = "用户手机号", converter = MaskConverter.class)
    @Desensitized(regex = "(\\d{3})\\d{4}(\\d{4})", replacement = "$1****$2", type = PermissionType.Mobile)
    private String userPhone;

    /**
     * 所用口令
     */
    @ApiModelProperty(value = "所用口令")
    @ExcelProperty("所用口令")
    private String usedPassword;

    /**
     * 兑换模式
     */
    @ApiModelProperty(value = "兑换模式")
    @ExcelProperty("兑换模式")
    private Integer redemptionType;

    /**
     * 所用兑换码
     */
    @ApiModelProperty(value = "所用兑换码")
    @ExcelProperty("所用兑换码")
    private String usedRedemption;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public Long getExchangeProjectId() {
        return exchangeProjectId;
    }

    public void setExchangeProjectId(Long exchangeProjectId) {
        this.exchangeProjectId = exchangeProjectId;
    }

    public String getExchangeProjectName() {
        return exchangeProjectName;
    }

    public void setExchangeProjectName(String exchangeProjectName) {
        this.exchangeProjectName = exchangeProjectName;
    }

    public Long getProjectRegionCode() {
        return projectRegionCode;
    }

    public void setProjectRegionCode(Long projectRegionCode) {
        this.projectRegionCode = projectRegionCode;
    }

    public String getProjectRegionName() {
        return projectRegionName;
    }

    public void setProjectRegionName(String projectRegionName) {
        this.projectRegionName = projectRegionName;
    }

    public String getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(String cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public Integer getCardValidDays() {
        return cardValidDays;
    }

    public void setCardValidDays(Integer cardValidDays) {
        this.cardValidDays = cardValidDays;
    }

    public LocalDateTime getCardExpiryDate() {
        return cardExpiryDate;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getUserPhone() {
        return userPhone;
    }

    public void setUserPhone(String userPhone) {
        this.userPhone = userPhone;
    }

    public String getUsedPassword() {
        return usedPassword;
    }

    public void setUsedPassword(String usedPassword) {
        this.usedPassword = usedPassword;
    }

    public Integer getRedemptionType() {
        return redemptionType;
    }

    public void setRedemptionType(Integer redemptionType) {
        this.redemptionType = redemptionType;
    }

    public String getUsedRedemption() {
        return usedRedemption;
    }

    public void setUsedRedemption(String usedRedemption) {
        this.usedRedemption = usedRedemption;
    }
}