package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 变更日志Vo
 *
 * @author mallcoo
 */
public class ChangeLogVo extends BaseDTO {

    /** ID */
    @Schema(description = "ID")
    private Long id;

    /** 实体类型 */
    @Schema(description = "实体类型")
    private Integer entityType;

    /** 实体ID */
    @Schema(description = "实体ID")
    private Long entityId;

    /** 变更类型 */
    @Schema(description = "变更类型")
    private Integer changeType;

    /** 变更前快照（JSON 字符串） */
    @Schema(description = "变更前快照（JSON 字符串）")
    private String beforeSnapshot;

    /** 变更后快照（JSON 字符串） */
    @Schema(description = "变更后快照（JSON 字符串）")
    private String afterSnapshot;

    /** 变更字段列表 */
    @Schema(description = "变更字段列表")
    private List<String> changedFields;

    /** 操作人名称 */
    @Schema(description = "操作人名称")
    private String operator;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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
