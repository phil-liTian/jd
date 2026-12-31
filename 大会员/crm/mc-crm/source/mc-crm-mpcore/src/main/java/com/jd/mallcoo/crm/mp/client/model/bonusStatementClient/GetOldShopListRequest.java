package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

/**
 * @author zhongjianxian
 * @date 2023-03-16
 */
public class GetOldShopListRequest {
    /**
     * 项目ID
     */
    private Long projectId;
    /**
     *结算单元ID
     */
    private Long unitId;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUnitId() {
        return unitId;
    }

    public void setUnitId(Long unitId) {
        this.unitId = unitId;
    }
}
