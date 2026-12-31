package com.jd.mallcoo.service.contract.dto.v1.taskz.param;

import java.time.LocalDateTime;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 导出任务修改接口入参
 */
@ApiModel("导出任务修改接口入参")
public class UpdateUserExportTaskParam {

    @ApiModelProperty(value = "主键【查询用】", required = false)
    private long ID;

    @ApiModelProperty(value = "导出任务类型【查询用】", required = false)
    private int ExportTaskType; // Enum类型转换为int

    @ApiModelProperty(value = "查询条件(JSON字符串)（null 表示不修改该值）", required = false)
    private String QueryString;

    @ApiModelProperty(value = "下载地址（null 表示不修改该值）", required = false)
    private String DownloadUrl;

    @ApiModelProperty(value = "导出状态", required = false)
    private Integer Status; // Enum类型转换为Integer，允许null

    @ApiModelProperty(value = "返回结果（null 表示不修改该值）", required = false)
    private String Desc;

    @ApiModelProperty(value = "要导出的数量", required = false)
    private Long Count;

    @ApiModelProperty(value = "开始导出时间", required = false)
    private LocalDateTime ExportInTime;

    // Getters and Setters
    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public int getExportTaskType() {
        return ExportTaskType;
    }

    public void setExportTaskType(int ExportTaskType) {
        this.ExportTaskType = ExportTaskType;
    }

    public String getQueryString() {
        return QueryString;
    }

    public void setQueryString(String QueryString) {
        this.QueryString = QueryString;
    }

    public String getDownloadUrl() {
        return DownloadUrl;
    }

    public void setDownloadUrl(String DownloadUrl) {
        this.DownloadUrl = DownloadUrl;
    }

    public Integer getStatus() {
        return Status;
    }

    public void setStatus(Integer Status) {
        this.Status = Status;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String Desc) {
        this.Desc = Desc;
    }

    public Long getCount() {
        return Count;
    }

    public void setCount(Long Count) {
        this.Count = Count;
    }

    public LocalDateTime getExportInTime() {
        return ExportInTime;
    }

    public void setExportInTime(LocalDateTime ExportInTime) {
        this.ExportInTime = ExportInTime;
    }
}
