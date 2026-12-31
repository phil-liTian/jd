package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

public class ExportTaskPageQueryRequest extends PageBaseRequest {
    /**
     * 状态
     */
    @InList(value = {0, 1, 2, 3})
    @ApiModelProperty(value = "状态，取值：0-待生成,1-生成中,2-已完成,3-生成失败", allowableValues = "0,1,2,3")
    private Integer exportStatus;
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long groupId;
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    private String taskName;

    /**
     * 任务时间开始
     */
    @ApiModelProperty(value = "任务时间开始")
    private LocalDateTime taskTimeStart;
    /**
     * 任务时间结束
     */
    @ApiModelProperty(value = "任务时间结束")
    private LocalDateTime taskTimeEnd;

    public Integer getExportStatus() {
        return exportStatus;
    }

    public void setExportStatus(Integer exportStatus) {
        this.exportStatus = exportStatus;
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

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public LocalDateTime getTaskTimeStart() {
        return taskTimeStart;
    }

    public void setTaskTimeStart(LocalDateTime taskTimeStart) {
        this.taskTimeStart = taskTimeStart;
    }

    public LocalDateTime getTaskTimeEnd() {
        return taskTimeEnd;
    }

    public void setTaskTimeEnd(LocalDateTime taskTimeEnd) {
        this.taskTimeEnd = taskTimeEnd;
    }
}
