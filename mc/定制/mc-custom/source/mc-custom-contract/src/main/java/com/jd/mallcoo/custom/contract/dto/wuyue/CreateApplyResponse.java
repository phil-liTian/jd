package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class CreateApplyResponse extends BaseDto {
    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private Long userId;
    /**
     * 申请单编号
     */
    @ApiModelProperty(value = "申请单编号")
    private String formId;

    /**
     * 申请单下单时间
     */
    @ApiModelProperty(value = "申请单下单时间")
    private LocalDateTime formOrderTime;

    /**
     * 申请单类型
     */
    @ApiModelProperty(value = "申请单类型")
    private Integer formType;

    /**
     * 生效方式:WYCarBindStatusEnum
     */
    @ApiModelProperty(value = "生效方式:WYCarBindStatusEnum")
    private Integer effectiveMode;
    /**
     * 车场id
     */
    @ApiModelProperty(value = "车场id")
    private WYParkInfoEdit parkInfo;

    /**
     * 包月时长
     */
    @ApiModelProperty(value = "包月时长")
    private Integer monthlyTime;

    /**
     * 有效日期
     */
    @ApiModelProperty(value = "有效日期")
    private LocalDateTime effectiveDate;

    /**
     * 失效日期
     */
    @ApiModelProperty(value = "失效日期")
    private LocalDateTime invalidDate;

    /**
     * 车主信息
     */
    @ApiModelProperty(value = "车主信息")
    private WYCarOwnerInfoEdit carOwnerInfo;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getFormId() {
        return formId;
    }

    public void setFormId(String formId) {
        this.formId = formId;
    }

    public LocalDateTime getFormOrderTime() {
        return formOrderTime;
    }

    public void setFormOrderTime(LocalDateTime formOrderTime) {
        this.formOrderTime = formOrderTime;
    }

    public Integer getFormType() {
        return formType;
    }

    public void setFormType(Integer formType) {
        this.formType = formType;
    }

    public Integer getEffectiveMode() {
        return effectiveMode;
    }

    public void setEffectiveMode(Integer effectiveMode) {
        this.effectiveMode = effectiveMode;
    }

    public WYParkInfoEdit getParkInfo() {
        return parkInfo;
    }

    public void setParkInfo(WYParkInfoEdit parkInfo) {
        this.parkInfo = parkInfo;
    }

    public Integer getMonthlyTime() {
        return monthlyTime;
    }

    public void setMonthlyTime(Integer monthlyTime) {
        this.monthlyTime = monthlyTime;
    }

    public LocalDateTime getEffectiveDate() {
        return effectiveDate;
    }

    public void setEffectiveDate(LocalDateTime effectiveDate) {
        this.effectiveDate = effectiveDate;
    }

    public LocalDateTime getInvalidDate() {
        return invalidDate;
    }

    public void setInvalidDate(LocalDateTime invalidDate) {
        this.invalidDate = invalidDate;
    }

    public WYCarOwnerInfoEdit getCarOwnerInfo() {
        return carOwnerInfo;
    }

    public void setCarOwnerInfo(WYCarOwnerInfoEdit carOwnerInfo) {
        this.carOwnerInfo = carOwnerInfo;
    }
}
