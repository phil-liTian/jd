package com.jd.mallcoo.pojo.taskz;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.UUID;

/**
 * 用户导出任务表
 */
@Document(collection = "UserExportTask")
public class UserExportTask{

    /**
     * 主键
     */
    @AutoIncKey
    @Id
    private long id;

    /**
     * 后台用户ID
     */
    @Field("UID")
    private long uid;

    /**
     * 集团ID【集团层有值】
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 商场ID【商场层有值】
     */
    @Field("MallID")
    private long mallID;

    /**
     * 发送邮箱地址（新添加 猫管家导出核销明细时添加）
     */
    @Field("Email")
    private String email;

    /**
     * 导出任务类型
     */
    @Field("ExportTaskType")
    private int exportTaskType;

    /**
     * 查询条件(JSON字符串)
     */
    @Field("QueryString")
    private String queryString;

    /**
     * 下载地址
     */
    @Field("DownloadUrl")
    private String downloadUrl;

    /**
     * 导出状态
     */
    @Field("Status")
    private int status;

    /**
     * 返回结果
     */
    @Field("Desc")
    private String desc;

    /**
     * 要导出的数量
     */
    @Field("Count")
    private long count;

    /**
     * 唯一标识
     */
    @Field("UniqueID")
    private String uniqueID;

    /**
     * 创建日期
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 开始导出时间
     */
    @Field("ExportInTime")
    private LocalDateTime exportInTime;

    /**
     * 定时导出时间（用于在该时间进行导出）
     */
    @Field("ExportTiming")
    private LocalDateTime exportTiming;

    /**
     * 默认构造函数
     */
    public UserExportTask() {
        //this.status = ExportTaskStatus.QUEUE.ordinal();
        this.uniqueID = UUID.randomUUID().toString().replace("-", "");
        this.createTime = LocalDateTime.now();
    }

    // Getters and Setters

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getUID() {
        return uid;
    }

    public void setUID(long uid) {
        this.uid = uid;
    }

    public long getGroupID() {
        return this.groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }

    public long getMallID() {
        return this.mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public int getExportTaskType() {
        return exportTaskType;
    }

    public void setExportTaskType(int exportTaskType) {
        this.exportTaskType = exportTaskType;
    }

    public String getQueryString() {
        return queryString;
    }

    public void setQueryString(String queryString) {
        this.queryString = queryString;
    }

    public String getDownloadUrl() {
        return downloadUrl;
    }

    public void setDownloadUrl(String downloadUrl) {
        this.downloadUrl = downloadUrl;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }

    public String getUniqueID() {
        return this.uniqueID;
    }

    public void setUniqueID(String uniqueID) {
        this.uniqueID = uniqueID;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getExportInTime() {
        return exportInTime;
    }

    public void setExportInTime(LocalDateTime exportInTime) {
        this.exportInTime = exportInTime;
    }

    public LocalDateTime getExportTiming() {
        return exportTiming;
    }

    public void setExportTiming(LocalDateTime exportTiming) {
        this.exportTiming = exportTiming;
    }
}
