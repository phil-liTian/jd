package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

public class SubmitApplyRequest extends BaseUserIdRequest {

    /**
     * 备注
     */
    private String remark;
    /**
     * 数据id
     */
    @ApiModelProperty(value = "数据id")
    private long id;
    /**
     * 生效方式:WYCarBindStatusEnum
     */
    @ApiModelProperty(value = "生效方式")
    private Integer effectiveMode;
    /**
     * 车场id
     */
    @ApiModelProperty(value = "车场id")
    private  String parkId;

    /**
     * 包月时长
     */
    @ApiModelProperty(value = "包月时长")
    private Integer monthlyTime;

    /**
     * 有效日期
     */
    @ApiModelProperty(value = "有效日期")
    private String effectiveDate;

    /**
     * 失效日期
     */
    @ApiModelProperty(value = "失效日期")
    private String invalidDate;

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Integer getEffectiveMode() {
        return effectiveMode;
    }

    public void setEffectiveMode(Integer effectiveMode) {
        this.effectiveMode = effectiveMode;
    }

    public String getParkId() {
        return parkId;
    }

    public void setParkId(String parkId) {
        this.parkId = parkId;
    }

    public Integer getMonthlyTime() {
        return monthlyTime;
    }

    public void setMonthlyTime(Integer monthlyTime) {
        this.monthlyTime = monthlyTime;
    }

    public LocalDateTime getEffectiveDate() {
        LocalDate localDate = LocalDate.parse(effectiveDate, DateTimeFormatter.ofPattern("yyyy-MM-dd"));
        return localDate.atStartOfDay();
    }

    public void setEffectiveDate(String effectiveDate) {
        this.effectiveDate = effectiveDate;
    }

    public LocalDateTime getInvalidDate() {
        LocalDate localDate = LocalDate.parse(invalidDate, DateTimeFormatter.ofPattern("yyyy-MM-dd"));
        return localDate.atStartOfDay();
    }

    public void setInvalidDate(String invalidDate) {
        this.invalidDate = invalidDate;
    }

    @Override
    public String validate() {
        if(getEffectiveDate().isAfter(getInvalidDate())) {
            return "生效日期不能小于失效日期";
        }
        return super.validate();
    }
}
