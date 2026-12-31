package com.jd.mallcoo.service.contract.dto.v1.taskz.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 获取一批待处理的用户导出任务接口回参
 */
@ApiModel("获取一批待处理的用户导出任务接口回参")
public class UserExportInfoModel {

    @ApiModelProperty(value = "主键", required = false)
    private long ID;

    @ApiModelProperty(value = "后台用户ID", required = false)
    private long UID;

    @ApiModelProperty(value = "集团ID【集团层有值】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "商场ID【商场层有值】", required = false)
    private long MallID;

    @ApiModelProperty(value = "导出任务类型 (0: 未知, 1: 类型1, 2: 类型2, ...)", required = false)
    private int ExportTaskType;

    @ApiModelProperty(value = "查询条件(JSON字符串)", required = false)
    private String QueryString;

    @ApiModelProperty(value = "下载地址", required = false)
    private String DownloadUrl;

    @ApiModelProperty(value = "导出状态 (0: 未开始, 1: 进行中, 2: 已完成, ...)", required = false)
    private int Status;

    @ApiModelProperty(value = "返回结果", required = false)
    private String Desc;

    @ApiModelProperty(value = "要导出的数量", required = false)
    private long Count;

    @ApiModelProperty(value = "创建日期", required = false)
    private LocalDateTime CreateTime;

    @ApiModelProperty(value = "开始导出时间", required = false)
    private LocalDateTime ExportInTime;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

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

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime CreateTime) {
        this.CreateTime = CreateTime;
    }

    public LocalDateTime getExportInTime() {
        return ExportInTime;
    }

    public void setExportInTime(LocalDateTime ExportInTime) {
        this.ExportInTime = ExportInTime;
    }
}
