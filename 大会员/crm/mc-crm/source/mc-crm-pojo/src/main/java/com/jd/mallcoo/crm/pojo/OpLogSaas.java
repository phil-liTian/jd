package com.jd.mallcoo.crm.pojo;

import org.bson.types.ObjectId;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 云crm3.0的操作日志表
 *
 * @author yuanchengman
 * @date 2022-09-14
 */
@Document(collection = "BzLog")
public class OpLogSaas {
    @Id
    @Field("_id")
    private ObjectId id;

    /**
     * 集团id
     */
    @Field("GroupID")
    private Long groupId;

    /**
     * 项目id
     */
    @Field("MallID")
    private Long projectId;

    /**
     * 业务类型id
     */
    @Field("BzTypeID")
    private Long bizTypeId;

    /**
     * 表名
     */
    @Field("TableName")
    private String tableName;

    /**
     * 表中文名
     */
    @Field("TableNameCN")
    private String tableNameCN;

    /**
     * 实体id
     */
    @Field("BzRefID")
    private String bizRefId;

    /**
     * 操作日志json
     */
    @Field("JsonDoc")
    private String jsonDoc;

    /**
     * 转换过后的中文内容
     */
    @Field("Content")
    private String content;

    /**
     * 操作人id
     */
    @Field("OperatorID")
    private Long operatorId;

    /**
     * 操作人名称
     */
    @Field("Operator")
    private String operator;

    /**
     * 操作时间
     */
    @Field("OperateTime")
    private LocalDateTime operateTime;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public ObjectId getId() {
        return id;
    }

    public void setId(ObjectId id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getBizTypeId() {
        return bizTypeId;
    }

    public void setBizTypeId(Long bizTypeId) {
        this.bizTypeId = bizTypeId;
    }

    public String getTableName() {
        return tableName;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public String getTableNameCN() {
        return tableNameCN;
    }

    public void setTableNameCN(String tableNameCN) {
        this.tableNameCN = tableNameCN;
    }

    public String getBizRefId() {
        return bizRefId;
    }

    public void setBizRefId(String bizRefId) {
        this.bizRefId = bizRefId;
    }

    public String getJsonDoc() {
        return jsonDoc;
    }

    public void setJsonDoc(String jsonDoc) {
        this.jsonDoc = jsonDoc;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public LocalDateTime getOperateTime() {
        return operateTime;
    }

    public void setOperateTime(LocalDateTime operateTime) {
        this.operateTime = operateTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}