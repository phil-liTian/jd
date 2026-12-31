package com.jdd.mallcoo.crm.risk.control.mp.upload;

import com.alibaba.excel.annotation.ExcelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

public class RiskUserRecordUpLoadData extends UploadDataBase {

    @ExcelProperty(index = 0)
    private Long userId;

    @Length(max = 20)
    @ExcelProperty(index = 1)
    private String mobile;

    /**
     * 名单类型 0：未设置，1：黑名单，2：白名单
     */
    @NotNull
    @ExcelProperty(index = 2)
    private Integer blackWhite;

    @Length(max = 600)
    @ExcelProperty(index = 3)
    private String ruleIds;

    @ExcelProperty(index = 4)
    private String startTime;

    @ExcelProperty(index = 5)
    private String endTime;

    @Length(max = 150)
    @ExcelProperty(index = 6)
    private String operateRemark;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getBlackWhite() {
        return blackWhite;
    }

    public void setBlackWhite(Integer blackWhite) {
        this.blackWhite = blackWhite;
    }

    public String getRuleIds() {
        return ruleIds;
    }

    public void setRuleIds(String ruleIds) {
        this.ruleIds = ruleIds;
    }

    public String getStartTime() {
        return startTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public String getEndTime() {
        return endTime;
    }

    public void setEndTime(String endTime) {
        this.endTime = endTime;
    }

    public String getOperateRemark() {
        return operateRemark;
    }

    public void setOperateRemark(String operateRemark) {
        this.operateRemark = operateRemark;
    }
}
