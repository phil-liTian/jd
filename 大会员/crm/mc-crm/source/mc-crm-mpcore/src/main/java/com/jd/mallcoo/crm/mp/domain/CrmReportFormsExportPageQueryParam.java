package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-10
 */
public class CrmReportFormsExportPageQueryParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 积分池id
     */
    private Long bonusPoolId;
    /**
     * 起始导出时间
     */
    private LocalDateTime createTimeStart;
    /**
     * 截止导出时间
     */
    private LocalDateTime createTimeEnd;
    /**
     * 查询分类，1-积分对账单，2-即将清零积分预结算，4-用户积分清零预计算报表，不传默认查全部
     */
    private Integer type;

    /**
     * 项目ID
     */
    private  Long projectId;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }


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

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
