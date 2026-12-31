package com.jd.mallcoo.service.contract.dto.v1.taskz.param;

import java.time.LocalDateTime;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新增导出任务接口入参
 */
@ApiModel("新增导出任务接口入参")
public class AddUserExportTaskParam {

    @ApiModelProperty(value = "后台用户ID", required = false)
    private long UID;

    @ApiModelProperty(value = "集团ID【集团层有值】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "商场ID【商场层有值】", required = false)
    private long MallID;

    @ApiModelProperty(value = "发送邮箱地址（新添加 猫管家导出核销明细时添加）", required = false)
    private String Email;

    @ApiModelProperty(value = "导出任务类型", required = false)
    private int ExportTaskType; // Enum类型转换为int

    @ApiModelProperty(value = "查询条件(JSON字符串)", required = false)
    private String QueryString;

    @ApiModelProperty(value = "下载地址", required = false)
    private String DownloadUrl;

    @ApiModelProperty(value = "导出状态", required = false)
    private int Status; // Enum类型转换为int

    @ApiModelProperty(value = "返回结果", required = false)
    private String Desc;

    @ApiModelProperty(value = "要导出的数量", required = false)
    private long Count;

    @ApiModelProperty(value = "开始导出时间", required = false)
    private LocalDateTime ExportInTime;

    // Getters and Setters
    public long getUID() {
        return UID;
    }

    public void setUID(long UID) {
        this.UID = UID;
    }

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long GroupID) {
        this.GroupID = GroupID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getEmail() {
        return Email;
    }

    public void setEmail(String Email) {
        this.Email = Email;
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

    public int getStatus() {
        return Status;
    }

    public void setStatus(int Status) {
        this.Status = Status;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String Desc) {
        this.Desc = Desc;
    }

    public long getCount() {
        return Count;
    }

    public void setCount(long Count) {
        this.Count = Count;
    }

    public LocalDateTime getExportInTime() {
        return ExportInTime;
    }

    public void setExportInTime(LocalDateTime ExportInTime) {
        this.ExportInTime = ExportInTime;
    }
}
