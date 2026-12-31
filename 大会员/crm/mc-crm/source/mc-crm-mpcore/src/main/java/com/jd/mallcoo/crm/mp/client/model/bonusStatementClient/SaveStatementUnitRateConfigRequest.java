package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
public class SaveStatementUnitRateConfigRequest {
    /**
     * 集团ID
     */
    private Long groupId;
    /**
     * 项目ID
     */
    private Long projectId;
    /**
     * 比例配置
     */
    private List<RateConfigDto> rateConfigList;
    /**
     * 修改人ID
     */
    private Long updateId;
    /**
     * 修改人
     */
    private String updater;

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

    public List<RateConfigDto> getRateConfigList() {
        return rateConfigList;
    }

    public void setRateConfigList(List<RateConfigDto> rateConfigList) {
        this.rateConfigList = rateConfigList;
    }

    public Long getUpdateId() {
        return updateId;
    }

    public void setUpdateId(Long updateId) {
        this.updateId = updateId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }
}
