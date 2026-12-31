package com.jd.mallcoo.custom.mp.contract.dto.xtd.employee;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-04-11
 */
public class EmployeeReceiveCouponRecordDto {

    /**
     *用户id
     */
    @JsonProperty("Id")
    private long id;
    /**
     *用户id
     */
    @JsonProperty("UserId")
    private long userId;
    /**
     * 领取人的手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 员工工号
     */
    @JsonProperty("WorkNumber")
    private  String workNumber;

    /**
     * 身份证后六位
     */
    @JsonProperty("IDCardLastSixDigits")
    private String  idCardLastSixDigits;
    /**
     * 是否成功
     */
    @JsonProperty("IsSuccess")
    private  boolean hasSuccess;
    /**
     * 备注
     */
    @JsonProperty("Remarks")
    private String remarks;
    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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

    public String getWorkNumber() {
        return workNumber;
    }

    public void setWorkNumber(String workNumber) {
        this.workNumber = workNumber;
    }

    public String getIdCardLastSixDigits() {
        return idCardLastSixDigits;
    }

    public void setIdCardLastSixDigits(String idCardLastSixDigits) {
        this.idCardLastSixDigits = idCardLastSixDigits;
    }

    public boolean isHasSuccess() {
        return hasSuccess;
    }

    public void setHasSuccess(boolean hasSuccess) {
        this.hasSuccess = hasSuccess;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
