package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

import java.time.LocalDateTime;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
public class GetBonusStatementListRequest {
    /**
     * 集团ID
     */
    private Long groupId;
    /**
     * 会员池ID
     */
    private Long bonusPoolId;
    /**
     * 项目ID，注：传值时默认为项目层，否则为集团层
     */
    private Long projectId;
    /**
     * 生成时间-结束
     */
    private LocalDateTime statementEndTime;
    /**
     * 生成时间-起始
     */
    private LocalDateTime statementStartTime;
    /**
     * 状态
     */
    private Integer statementStatus;
    /**
     * 当前页数
     */
    private Integer pageIndex;
    /**
     * 当前页条数
     */
    private Integer pageSize;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public LocalDateTime getStatementEndTime() {
        return statementEndTime;
    }

    public void setStatementEndTime(LocalDateTime statementEndTime) {
        this.statementEndTime = statementEndTime;
    }

    public LocalDateTime getStatementStartTime() {
        return statementStartTime;
    }

    public void setStatementStartTime(LocalDateTime statementStartTime) {
        this.statementStartTime = statementStartTime;
    }

    public Integer getStatementStatus() {
        return statementStatus;
    }

    public void setStatementStatus(Integer statementStatus) {
        this.statementStatus = statementStatus;
    }

    public Integer getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public Integer getPageSize() {
        return pageSize;
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }
}
