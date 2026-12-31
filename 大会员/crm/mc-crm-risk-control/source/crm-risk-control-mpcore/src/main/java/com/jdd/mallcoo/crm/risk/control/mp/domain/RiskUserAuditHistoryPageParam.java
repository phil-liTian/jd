package com.jdd.mallcoo.crm.risk.control.mp.domain;

import com.jdd.mallcoo.risk.control.common.PageParam;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
public class RiskUserAuditHistoryPageParam extends PageParam {
    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 项目ID
     */
    private Long projectId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 处理状态 0：未设置，1：待处理，2：已处理
     */
    private Integer processStatus;

    /**
     * 标记时间start
     */
    private LocalDateTime riskTimeStart;

    /**
     * 标记时间end
     */
    private LocalDateTime riskTimeEnd;

    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 不包含项目ID
     */
    private Long notProjectId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getNotProjectId() {
        return notProjectId;
    }

    public void setNotProjectId(Long notProjectId) {
        this.notProjectId = notProjectId;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getProcessStatus() {
        return processStatus;
    }

    public void setProcessStatus(Integer processStatus) {
        this.processStatus = processStatus;
    }

    public LocalDateTime getRiskTimeStart() {
        return riskTimeStart;
    }

    public void setRiskTimeStart(LocalDateTime riskTimeStart) {
        this.riskTimeStart = riskTimeStart;
    }

    public LocalDateTime getRiskTimeEnd() {
        return riskTimeEnd;
    }

    public void setRiskTimeEnd(LocalDateTime riskTimeEnd) {
        this.riskTimeEnd = riskTimeEnd;
    }
}
