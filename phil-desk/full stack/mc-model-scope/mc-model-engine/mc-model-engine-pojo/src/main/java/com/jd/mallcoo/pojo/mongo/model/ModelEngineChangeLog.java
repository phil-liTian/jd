package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 模型引擎变更日志实体
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_change_log")
public class ModelEngineChangeLog extends BaseEntity {
    /** 实体类型，EntityTypeEnum.code */
    @Field("entity_type")
    private Integer entityType;

    /** 实体ID */
    @Field("entity_id")
    private Long entityId;

    /** 变更类型，ChangeTypeEnum.code */
    @Field("change_type")
    private Integer changeType;

    /** 变更前快照（JSON 字符串） */
    @Field("before_snapshot")
    private String beforeSnapshot;

    /** 变更后快照（JSON 字符串） */
    @Field("after_snapshot")
    private String afterSnapshot;

    /** 变更字段列表 */
    @Field("changed_fields")
    private List<String> changedFields;

    /** 操作人名称 */
    @Field("operator")
    private String operator;

    public Integer getEntityType() {
        return entityType;
    }

    public void setEntityType(Integer entityType) {
        this.entityType = entityType;
    }

    public Long getEntityId() {
        return entityId;
    }

    public void setEntityId(Long entityId) {
        this.entityId = entityId;
    }

    public Integer getChangeType() {
        return changeType;
    }

    public void setChangeType(Integer changeType) {
        this.changeType = changeType;
    }

    public String getBeforeSnapshot() {
        return beforeSnapshot;
    }

    public void setBeforeSnapshot(String beforeSnapshot) {
        this.beforeSnapshot = beforeSnapshot;
    }

    public String getAfterSnapshot() {
        return afterSnapshot;
    }

    public void setAfterSnapshot(String afterSnapshot) {
        this.afterSnapshot = afterSnapshot;
    }

    public List<String> getChangedFields() {
        return changedFields;
    }

    public void setChangedFields(List<String> changedFields) {
        this.changedFields = changedFields;
    }

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }
}
