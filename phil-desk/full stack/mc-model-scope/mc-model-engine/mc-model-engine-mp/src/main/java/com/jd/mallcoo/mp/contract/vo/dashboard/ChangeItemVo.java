package com.jd.mallcoo.mp.contract.vo.dashboard;

import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * ④ 单条变更记录
 *
 * @author mallcoo
 */
public class ChangeItemVo {

    /** 实体类型 code（EntityTypeEnum） */
    @Schema(description = "实体类型 code")
    private Integer entityType;

    /** 实体类型描述（如 方案） */
    @Schema(description = "实体类型描述")
    private String entityTypeDesc;

    /** 实体 ID */
    @Schema(description = "实体 ID")
    private Long entityId;

    /** 实体名称（反查得到，查不到为 null） */
    @Schema(description = "实体名称")
    private String entityName;

    /** 变更类型 code（ChangeTypeEnum） */
    @Schema(description = "变更类型 code")
    private Integer changeType;

    /** 变更类型描述（如 上线） */
    @Schema(description = "变更类型描述")
    private String changeTypeDesc;

    /** 操作人 */
    @Schema(description = "操作人")
    private String operator;

    /** 变更时间 */
    @Schema(description = "变更时间")
    private LocalDateTime createTime;

    public Integer getEntityType() {
        return entityType;
    }

    public void setEntityType(Integer entityType) {
        this.entityType = entityType;
    }

    public String getEntityTypeDesc() {
        return entityTypeDesc;
    }

    public void setEntityTypeDesc(String entityTypeDesc) {
        this.entityTypeDesc = entityTypeDesc;
    }

    public Long getEntityId() {
        return entityId;
    }

    public void setEntityId(Long entityId) {
        this.entityId = entityId;
    }

    public String getEntityName() {
        return entityName;
    }

    public void setEntityName(String entityName) {
        this.entityName = entityName;
    }

    public Integer getChangeType() {
        return changeType;
    }

    public void setChangeType(Integer changeType) {
        this.changeType = changeType;
    }

    public String getChangeTypeDesc() {
        return changeTypeDesc;
    }

    public void setChangeTypeDesc(String changeTypeDesc) {
        this.changeTypeDesc = changeTypeDesc;
    }

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
