package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class ExportTaskDetailDTO {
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
     * 状态
     */
    @ApiModelProperty(value = "状态")
    private Integer exportStatus;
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
    /**
     * 任务创建人
     */
    @ApiModelProperty(value = "任务创建人")
    private String creater;
    /**
     * 下载记录列表
     */
    @ApiModelProperty(value = "下载记录列表")
    private List<DownloadRecordDTO> downloadRecordList;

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

    public Integer getExportStatus() {
        return exportStatus;
    }

    public void setExportStatus(Integer exportStatus) {
        this.exportStatus = exportStatus;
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

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public List<DownloadRecordDTO> getDownloadRecordList() {
        return downloadRecordList;
    }

    public void setDownloadRecordList(List<DownloadRecordDTO> downloadRecordList) {
        this.downloadRecordList = downloadRecordList;
    }
}
