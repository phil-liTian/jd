package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class OneIdUserRelationRequest extends BasePageRequest {

    /**
     *项目uid
     */
    @ApiModelProperty(value = "项目uid")
    private Long projectUid;

    /**
     *项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String projectName;

    /**
     *手机号
     */
    @ApiModelProperty(value = "手机号")
    private String mobile;

    /**
     * 关联开始时间
     */
    @ApiModelProperty(value = "关联开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime correlationStartTime;

    /**
     * 关联结束时间
     */
    @ApiModelProperty(value = "关联结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime correlationEndTime;

    /**
     * 状态
     * 1：成功
     * 0：失败
     */
    @ApiModelProperty(value = "状态")
    private Integer status;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getCorrelationStartTime() {
        return correlationStartTime;
    }

    public void setCorrelationStartTime(LocalDateTime correlationStartTime) {
        this.correlationStartTime = correlationStartTime;
    }

    public LocalDateTime getCorrelationEndTime() {
        return correlationEndTime;
    }

    public void setCorrelationEndTime(LocalDateTime correlationEndTime) {
        this.correlationEndTime = correlationEndTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getProjectUid() {
        return projectUid;
    }

    public void setProjectUid(Long projectUid) {
        this.projectUid = projectUid;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }
}
