package com.jd.paas.custom.mp.contract.request.experience;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

/**
 * 体验卡兑换记录查询请求
 */
@ApiModel("体验卡兑换记录查询请求")
public class ExperienceCardExchangeRequest extends BasePageRequest {

    /**
     * 兑换开始时间
     */
    @ApiModelProperty(value = "兑换开始时间")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeStartTime;

    /**
     * 兑换结束时间
     */
    @ApiModelProperty(value = "兑换结束时间")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeEndTime;

    /**
     * 活动查询字段（可查询活动ID或活动名称）
     */
    @ApiModelProperty(value = "活动查询字段（可查询活动ID或活动名称）")
    private String activityQuery;

    /**
     * 兑换项目ID
     */
    @ApiModelProperty(value = "兑换项目ID")
    private Long exchangeProjectId;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    private Long userId;

    /**
     * 用户名称（模糊查询）
     */
    @ApiModelProperty(value = "用户名称")
    private String userName;

    /**
     * 用户手机号（模糊查询）
     */
    @ApiModelProperty(value = "用户手机号")
    private String userPhone;

    /**
     * 参与口令（模糊查询）
     */
    @ApiModelProperty(value = "参与口令")
    private String usedPassword;

    /**
     * 项目所属区域（下拉选择）
     */
    @ApiModelProperty(value = "项目所属区域")
    private Long projectRegionCode;

    /**
     * 参与兑换码（模糊查询）
     */
    @ApiModelProperty(value = "参与兑换码")
    private String usedRedemption;

    public LocalDateTime getExchangeStartTime() {
        return exchangeStartTime;
    }

    public void setExchangeStartTime(LocalDateTime exchangeStartTime) {
        this.exchangeStartTime = exchangeStartTime;
    }

    public LocalDateTime getExchangeEndTime() {
        return exchangeEndTime;
    }

    public void setExchangeEndTime(LocalDateTime exchangeEndTime) {
        this.exchangeEndTime = exchangeEndTime;
    }

    public String getActivityQuery() {
        return activityQuery;
    }

    public void setActivityQuery(String activityQuery) {
        this.activityQuery = activityQuery;
    }

    public Long getExchangeProjectId() {
        return exchangeProjectId;
    }

    public void setExchangeProjectId(Long exchangeProjectId) {
        this.exchangeProjectId = exchangeProjectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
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

    public Long getProjectRegionCode() {
        return projectRegionCode;
    }

    public void setProjectRegionCode(Long projectRegionCode) {
        this.projectRegionCode = projectRegionCode;
    }

    public String getUsedRedemption() {
        return usedRedemption;
    }

    public void setUsedRedemption(String usedRedemption) {
        this.usedRedemption = usedRedemption;
    }
}