package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.enums.ExportEnum;
import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

@Schema(description = "导出任务DTO")
public class ExportTaskDto extends BaseDTO {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private String id;
    @Schema(description = "查询模型")
    @JsonProperty("QueryModel")
    private String queryModel;

    @Schema(description = "导出类型")
    @JsonProperty("ExportType")
    private Integer exportType;
    @JsonProperty("ExportTypeDesc")
    private String exportTypeDesc;

    @Schema(description = "任务状态")
    @JsonProperty("Status")
    private Integer status;
    @JsonProperty("StatusDesc")
    private String statusDesc;

    @Schema(description = "完成时间")
    @JsonProperty("CompletedTime")
    private LocalDateTime completedTime;

    @Schema(description = "下次执行时间")
    @JsonProperty("NextExeTime")
    private LocalDateTime nextExeTime;

    @Schema(description = "商城ID")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "下载URL")
    @JsonProperty("DownloadUrl")
    private String downloadUrl;

    @Schema(description = "错误信息")
    @JsonProperty("ErrorMsg")
    private String errorMsg;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getQueryModel() {
        return queryModel;
    }

    public void setQueryModel(String queryModel) {
        this.queryModel = queryModel;
    }

    public Integer getExportType() {
        return exportType;
    }

    public void setExportType(Integer exportType) {
        this.exportType = exportType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getCompletedTime() {
        return completedTime;
    }

    public void setCompletedTime(LocalDateTime completedTime) {
        this.completedTime = completedTime;
    }

    public LocalDateTime getNextExeTime() {
        return nextExeTime;
    }

    public void setNextExeTime(LocalDateTime nextExeTime) {
        this.nextExeTime = nextExeTime;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getDownloadUrl() {
        return downloadUrl;
    }

    public void setDownloadUrl(String downloadUrl) {
        this.downloadUrl = downloadUrl;
    }

    public String getErrorMsg() {
        return errorMsg;
    }

    public void setErrorMsg(String errorMsg) {
        this.errorMsg = errorMsg;
    }

    public void setExportTypeDesc(String exportTypeDesc) {
        this.exportTypeDesc = exportTypeDesc;
    }

    public void setStatusDesc(String statusDesc) {
        this.statusDesc = statusDesc;
    }

    public String getExportTypeDesc() {
        return ExportEnum.getEnum(this.exportType).getDesc();
        //return exportTypeDesc;
    }

    public String getStatusDesc() {
        return TaskState.getEnum(this.status).getDesc();
    }
}