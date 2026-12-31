package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2021-04-09
 */
public class OpLogPageParam extends PageParam{
    /**
     * 集团id
     */
    private Long groupId;

    /**
     * 项目id
     */
    private Long projectId;

    /**
     * 表名
     */
    private String tableName;

    /**
     * 实体id
     */
    private String bizRefId;

    /**
     * 操作人名称
     */
    private String operator;

    /**
     * 开始操作时间
     */
    private LocalDateTime operateTimeStart;

    /**
     * 结束操作时间
     */
    private LocalDateTime operateTimeEnd;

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

    public String getTableName() {
        return tableName;
    }

    public void setTableName(String tableName) {
        this.tableName = tableName;
    }

    public String getBizRefId() {
        return bizRefId;
    }

    public void setBizRefId(String bizRefId) {
        this.bizRefId = bizRefId;
    }

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public LocalDateTime getOperateTimeStart() {
        return operateTimeStart;
    }

    public void setOperateTimeStart(LocalDateTime operateTimeStart) {
        this.operateTimeStart = operateTimeStart;
    }

    public LocalDateTime getOperateTimeEnd() {
        return operateTimeEnd;
    }

    public void setOperateTimeEnd(LocalDateTime operateTimeEnd) {
        this.operateTimeEnd = operateTimeEnd;
    }
}
