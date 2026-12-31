package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class ExportTaskDTO {
    /**
     * 任务id
     */
    @ApiModelProperty(value = "任务id")
    private Long id;

    /**
     * 导出数据来源
     */
    @ApiModelProperty(value = "导出数据来源")
    private String exportDataSource;
    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    private String taskName;
    /**
     * 下载内容描述
     */
    @ApiModelProperty(value = "下载内容描述")
    private String downloadDesc;
    /**
     * 状态
     */
    @ApiModelProperty(value = "状态")
    private Integer exportStatus;
    /**
     * 失败原因
     */
    @ApiModelProperty(value = "失败原因")
    private String errorReason;
    /**
     * 任务创建时间
     */
    @ApiModelProperty(value = "任务创建时间")
    private LocalDateTime taskCreateTime;
    /**
     * 生成完成时间
     */
    @ApiModelProperty(value = "生成完成时间")
    private LocalDateTime taskFinishTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getExportDataSource() {
        return exportDataSource;
    }

    public void setExportDataSource(String exportDataSource) {
        this.exportDataSource = exportDataSource;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public String getDownloadDesc() {
        return downloadDesc;
    }

    public void setDownloadDesc(String downloadDesc) {
        this.downloadDesc = downloadDesc;
    }

    public Integer getExportStatus() {
        return exportStatus;
    }

    public void setExportStatus(Integer exportStatus) {
        this.exportStatus = exportStatus;
    }

    public String getErrorReason() {
        return errorReason;
    }

    public void setErrorReason(String errorReason) {
        this.errorReason = errorReason;
    }

    public LocalDateTime getTaskCreateTime() {
        return taskCreateTime;
    }

    public void setTaskCreateTime(LocalDateTime taskCreateTime) {
        this.taskCreateTime = taskCreateTime;
    }

    public LocalDateTime getTaskFinishTime() {
        return taskFinishTime;
    }

    public void setTaskFinishTime(LocalDateTime taskFinishTime) {
        this.taskFinishTime = taskFinishTime;
    }
}
