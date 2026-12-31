package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

@ApiModel(value = "查询用户积分列表")
public class GetBonusHistoryListRequest {
    @ApiModelProperty(value = "项目ID")
    private Long projectId;

    @ApiModelProperty(value = "用户ID")
    private Long userId;

    @ApiModelProperty("用户外部编号")
    private String userRefId;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    @ApiModelProperty(value = "页码")
    private Integer pageIndex;

    @ApiModelProperty(value = "条数")
    private Integer pageSize;

    @ApiModelProperty(value = "积分时间起")
    private LocalDateTime bonusTimeStart;

    @ApiModelProperty(value = "积分时间止")
    private LocalDateTime bonusTimeEnd;

    @ApiModelProperty(value = "审核状态 1或者不传|仅审核通过或者不需要审核的有效积分;2|所有积分(包含待审核的积分)")
    private Integer auditStatus;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }

    public LocalDateTime getBonusTimeStart() {
        return bonusTimeStart;
    }

    public void setBonusTimeStart(LocalDateTime bonusTimeStart) {
        this.bonusTimeStart = bonusTimeStart;
    }

    public LocalDateTime getBonusTimeEnd() {
        return bonusTimeEnd;
    }

    public void setBonusTimeEnd(LocalDateTime bonusTimeEnd) {
        this.bonusTimeEnd = bonusTimeEnd;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }
}
