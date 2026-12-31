package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.framework.validators.annotation.IsMobile;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import java.math.BigDecimal;
import java.time.LocalDateTime;

public class ExportTaskPageQueryParam extends PageParam {
    /**
     * 状态
     */
    @InList(value = {0, 1, 2, 3})
    private Integer exportStatus;
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 任务名称
     */
    private String taskName;

    /**
     * 起始任务时间
     */
    private LocalDateTime taskTimeStart;

    /**
     * 截止任务时间
     */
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
