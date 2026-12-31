package com.jd.mallcoo.pojo.logz;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import java.time.LocalDateTime;

/**
 * 操作日志实体
 */
@Document(collection = "OperatingLog")
public class OperatingLog {

    /**
     * 日志ID
     */
    @Id
    private String id;

    /**
     * 集团层操作有值1
     */
    @Field("GroupID")
    private long groupID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallID;

    /**
     * 日志类型
     * 枚举类型LogType转换为int
     */
    @Field("Type")
    private int type;

    /**
     * 表名
     */
    @Field("TableName")
    private String tableName;

    /**
     * 操作之前的内容(存储实体)
     */
    @Field("ContentBefore")
    private Object contentBefore;

    /**
     * 操作之后的内容(存储实体)
     */
    @Field("ContentAfter")
    private Object contentAfter;

    /**
     * 操作人ID
     */
    @Field("OperatingID")
    private long operatingID;

    /**
     * 操作人姓名
     */
    @Field("OperatingName")
    private String operatingName;

    /**
     * 操作时间
     */
    @Field("OperatingTime")
    private LocalDateTime operatingTime;

    /**
     * 系统报错信息
     */
    @Field("SysErrorMsg")
    private String sysErrorMsg;

    /**
     * 默认构造函数
     */
    public OperatingLog() {
        this.operatingTime = LocalDateTime.now();
    }

    public OperatingLog(Object contentAfter, long groupID, long mallID, long operatingID, String operatingName, LocalDateTime operatingTime, String tableName,int type) {
        this.groupID = groupID;
        this.mallID = mallID;
        this.type = type;
        this.tableName = tableName;
        this.contentAfter = contentAfter;
        this.operatingID = operatingID;
        this.operatingName = operatingName;
        this.operatingTime = operatingTime;
    }
    public OperatingLog(Object contentAfter,Object contentBefore,String sysErrorMsg, long groupID, long mallID, long operatingID, String operatingName, LocalDateTime operatingTime, String tableName,int type) {
        this.groupID = groupID;
        this.mallID = mallID;
        this.type = type;
        this.tableName = tableName;
        this.contentAfter = contentAfter;
        this.contentBefore = contentBefore;
        this.sysErrorMsg = sysErrorMsg;
        this.operatingID = operatingID;
        this.operatingName = operatingName;
        this.operatingTime = operatingTime;
    }

    // Getters and Setters

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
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

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getTableName() {
        return tableName;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public Object getContentBefore() {
        return contentBefore;
    }

    public void setContentBefore(Object contentBefore) {
        this.contentBefore = contentBefore;
    }

    public Object getContentAfter() {
        return contentAfter;
    }

    public void setContentAfter(Object contentAfter) {
        this.contentAfter = contentAfter;
    }

    public long getOperatingID() {
        return this.operatingID;
    }

    public void setOperatingID(long operatingID) {
        this.operatingID = operatingID;
    }

    public String getOperatingName() {
        return operatingName;
    }

    public void setOperatingName(String operatingName) {
        this.operatingName = operatingName;
    }

    public LocalDateTime getOperatingTime() {
        return operatingTime;
    }

    public void setOperatingTime(LocalDateTime operatingTime) {
        this.operatingTime = operatingTime;
    }

    public String getSysErrorMsg() {
        return sysErrorMsg;
    }

    public void setSysErrorMsg(String sysErrorMsg) {
        this.sysErrorMsg = sysErrorMsg;
    }
}
