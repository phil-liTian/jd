package com.jd.mallcoo.custom.mp.contract.request.receipt;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;

/**
 * 小票活动分页查询请求
 */
@ApiModel(value = "小票活动分页查询请求")
public class ReceiptActivityPageRequest extends BasePageRequest {

    @ApiModelProperty(value = "活动名称，支持模糊查询")
    private String activityName;

    @ApiModelProperty(value = "活动状态：1-启用，0-禁用")
    private Integer status;

    @ApiModelProperty(value = "有效期内 【为True则有效期时间段查询不生效】")
    private Boolean effectiveNow;

    @ApiModelProperty(value = "礼宾台ID")
    private Long conciergeId;

    @ApiModelProperty(value = "活动分类ID")
    private Long classifyId;

    @ApiModelProperty(value = "申请编号，支持模糊查询")
    private String applicationNumber;

    @ApiModelProperty(value = "有效期开始日期")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate effectiveStartDate;

    @ApiModelProperty(value = "有效期结束日期")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate effectiveEndDate;

    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
    }

    public String getApplicationNumber() {
        return applicationNumber;
    }

    public void setApplicationNumber(String applicationNumber) {
        this.applicationNumber = applicationNumber;
    }

    public LocalDate getEffectiveStartDate() {
        return effectiveStartDate;
    }

    public void setEffectiveStartDate(LocalDate effectiveStartDate) {
        this.effectiveStartDate = effectiveStartDate;
    }

    public LocalDate getEffectiveEndDate() {
        return effectiveEndDate;
    }

    public void setEffectiveEndDate(LocalDate effectiveEndDate) {
        this.effectiveEndDate = effectiveEndDate;
    }

    public Long getConciergeId() {
        return conciergeId;
    }

    public void setConciergeId(Long conciergeId) {
        this.conciergeId = conciergeId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Boolean getEffectiveNow() {
        return effectiveNow;
    }

    public void setEffectiveNow(Boolean effectiveNow) {
        this.effectiveNow = effectiveNow;
    }
}