package com.jd.mallcoo.mp.contract;

import com.jd.mallcoo.mp.contract.base.BasePageRequest;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

/**
 * 变更日志分页查询请求
 *
 * @author mallcoo
 */
public class ChangeLogPageListRequest extends BasePageRequest {

    /** 实体类型 */
    @Schema(description = "实体类型")
    private Integer entityType;

    /** 实体ID */
    @Schema(description = "实体ID")
    private Long entityId;

    /** 变更类型 */
    @Schema(description = "变更类型")
    private Integer changeType;

    /** 查询开始时间 */
    @Schema(description = "查询开始时间")
    private LocalDateTime startTime;

    /** 查询结束时间 */
    @Schema(description = "查询结束时间")
    private LocalDateTime endTime;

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

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }
}
