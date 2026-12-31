package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.pojo.mongo.base.NoIncBaseEntity;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 导出任务实体类
 */
@Document(collection = "ExportTask")
public class ExportTask {
    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 查询模型
     */
    @Field("QueryModel")
    private String queryModel;

    /**
     * 导出类型
     */
    @Field("ExportType")
    private Integer exportType;

    /**
     * 任务状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 完成时间
     */
    @Field("CompletedTime")
    private LocalDateTime completedTime;

    /**
     * 下次执行时间
     */
    @Field("NextExeTime")
    private LocalDateTime nextExeTime;

    /**
     * 商城ID
     */
    @Field("MallId")
    private long mallId;

    /**
     * 下载URL
     */
    @Field("DownloadUrl")
    private String downloadUrl;

    /**
     * 错误信息
     */
    @Field("ErrorMsg")
    private String errorMsg;

    /**
     * 记录创建者id
     */
    @Field("CreatorId")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("Creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 任务失败处理
     * @param errorMsg 错误信息
     */
    public void failed(String errorMsg) {
        this.errorMsg = errorMsg;
        this.status = TaskState.OutOfRetry.getCode();
        this.completedTime = LocalDateTime.now();
    }

    /**
     * 任务成功处理
     * @param url 下载地址
     */
    public void success(String url) {
        this.status = TaskState.Success.getCode();
        this.downloadUrl = url;
        this.completedTime = LocalDateTime.now();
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

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}