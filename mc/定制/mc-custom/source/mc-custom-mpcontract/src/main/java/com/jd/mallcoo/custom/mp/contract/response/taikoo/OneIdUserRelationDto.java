package com.jd.mallcoo.custom.mp.contract.response.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class OneIdUserRelationDto extends BaseDto {
    /**
     *集团用户id
     */
    @ApiModelProperty(value = "集团用户id")
    private Long groupUserId;
    /**
     *项目Uid
     */
    @ApiModelProperty(value = "项目Uid")
    private Long projectUId;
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
     *关联时间
     */
    @ApiModelProperty(value = "关联时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime correlationTime;
    /**
     *状态
     */
    @ApiModelProperty(value = "状态")
    private Integer status;
    /**
     *解绑时间
     */
    @ApiModelProperty(value = "解绑时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime unbindTime;

    /**
     * 所属商场code
     */
    private String mallCode;

    /**
     *虚拟的mallId（第三方应用的参数）
     */
    private Long virtualMallId;

    /**
     *项目mallId
     */
    private Long projectMallId;

    public Long getGroupUserId() {
        return groupUserId;
    }

    public void setGroupUserId(Long groupUserId) {
        this.groupUserId = groupUserId;
    }

    public Long getProjectUId() {
        return projectUId;
    }

    public void setProjectUId(Long projectUId) {
        this.projectUId = projectUId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getCorrelationTime() {
        return correlationTime;
    }

    public void setCorrelationTime(LocalDateTime correlationTime) {
        this.correlationTime = correlationTime;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getUnbindTime() {
        return unbindTime;
    }

    public void setUnbindTime(LocalDateTime unbindTime) {
        this.unbindTime = unbindTime;
    }

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }

    public Long getVirtualMallId() {
        return virtualMallId;
    }

    public void setVirtualMallId(Long virtualMallId) {
        this.virtualMallId = virtualMallId;
    }

    public Long getProjectMallId() {
        return projectMallId;
    }

    public void setProjectMallId(Long projectMallId) {
        this.projectMallId = projectMallId;
    }
}
