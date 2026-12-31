package com.jd.mallcoo.custom.contract.response.hjactivity;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

public class BlackInfoResponse {

    @ApiModelProperty("黑名单记录编号")
    private String recordNo;

    @ApiModelProperty("黑名单用户手机号")
    private String mobile;

    @ApiModelProperty("用户UID")
    private long userId;

    @ApiModelProperty("黑名单用户昵称")
    private String nickName;

    @ApiModelProperty("黑名单解除时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime releaseTime;

    @ApiModelProperty("黑名单违规类型 1-过号违规 2-一般违规 3-严重违规 4-禁止排号")
    private Integer violationType;

    @ApiModelProperty("黑名单加入方式 1-自动加入 2-手动加入")
    private Integer addType;

    @ApiModelProperty("违规排号限制周期（月）")
    private Integer restrictionPeriod;

    @ApiModelProperty("限制状态 1-限制中 2-已解除_手动 3-已解除_自动")
    private Integer restrictionStatus;

    @ApiModelProperty("备注信息")
    private String remarks;

    @Field(value = "黑名单客服")
    private String customerService;


    public String getCustomerService() {
        return customerService;
    }

    public void setCustomerService(String customerService) {
        this.customerService = customerService;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public LocalDateTime getReleaseTime() {
        return releaseTime;
    }

    public void setReleaseTime(LocalDateTime releaseTime) {
        this.releaseTime = releaseTime;
    }

    public Integer getViolationType() {
        return violationType;
    }

    public void setViolationType(Integer violationType) {
        this.violationType = violationType;
    }

    public Integer getAddType() {
        return addType;
    }

    public void setAddType(Integer addType) {
        this.addType = addType;
    }

    public Integer getRestrictionPeriod() {
        return restrictionPeriod;
    }

    public void setRestrictionPeriod(Integer restrictionPeriod) {
        this.restrictionPeriod = restrictionPeriod;
    }

    public Integer getRestrictionStatus() {
        return restrictionStatus;
    }

    public void setRestrictionStatus(Integer restrictionStatus) {
        this.restrictionStatus = restrictionStatus;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
