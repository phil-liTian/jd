package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

public class SearchExportTaskItemModel {
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "导出任务类型")
    @JsonProperty("Type")
    private Integer type;

    @Schema(description = "导出任务状态")
    @JsonProperty("Status")
    private Integer status;

    @Schema(description = "导出任务开始时间")
    @JsonProperty("StartExportTime")
    private String startExportTime;

    @Schema(description = "导出任务结束时间")
    @JsonProperty("EndExportTime")
    private String endExportTime;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getStartExportTime() {
        return startExportTime;
    }

    public void setStartExportTime(String startExportTime) {
        this.startExportTime = startExportTime;
    }

    public String getEndExportTime() {
        return endExportTime;
    }

    public void setEndExportTime(String endExportTime) {
        this.endExportTime = endExportTime;
    }
}
