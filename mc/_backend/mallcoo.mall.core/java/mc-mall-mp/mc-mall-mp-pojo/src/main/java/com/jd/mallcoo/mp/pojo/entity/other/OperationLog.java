package com.jd.mallcoo.mp.pojo.entity.other;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 操作日志实体
 * 对应 .NET: OperationLog
 *
 * @author mallcoo
 */
@Data
@Document(collection = "OperationLog")
public class OperationLog {

    /**
     * 主键 (ObjectId)
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 操作类型（1新增, 2修改, 3删除）
     */
    @Field("OperationType")
    private Integer operationType;

    /**
     * 操作表名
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
    private Long operatingID;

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
     * 构造函数，默认操作时间为当前时间
     */
    public OperationLog() {
        this.operatingTime = LocalDateTime.now();
    }

    // 显式添加setter方法以确保兼容性
    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public void setOperatingID(Long operatingID) {
        this.operatingID = operatingID;
    }

    public void setOperatingName(String operatingName) {
        this.operatingName = operatingName;
    }

    public void setOperationType(Integer operationType) {
        this.operationType = operationType;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public void setContentBefore(Object contentBefore) {
        this.contentBefore = contentBefore;
    }

    public void setContentAfter(Object contentAfter) {
        this.contentAfter = contentAfter;
    }

    public void setOperatingTime(LocalDateTime operatingTime) {
        this.operatingTime = operatingTime;
    }
}
