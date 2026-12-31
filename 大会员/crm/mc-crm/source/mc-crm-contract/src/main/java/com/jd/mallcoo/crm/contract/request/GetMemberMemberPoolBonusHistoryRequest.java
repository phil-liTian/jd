package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

@ApiModel(value = "查询消费积分变更记录接口请求参数")
public class GetMemberMemberPoolBonusHistoryRequest {
    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目Id")
    @Min(1)
    private Long projectId;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    @Min(1)
    private Long userId;

    /**
     * 开始时间（查询是大于等于）
     */
    @ApiModelProperty(value = "开始时间（查询是大于等于）")
    @NotNull
    private LocalDateTime startTime;

    /**
     * 结束时间（查询是小于）
     */
    @ApiModelProperty(value = "结束时间（查询是小于）")
    @NotNull
    private LocalDateTime endTime;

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

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

}
