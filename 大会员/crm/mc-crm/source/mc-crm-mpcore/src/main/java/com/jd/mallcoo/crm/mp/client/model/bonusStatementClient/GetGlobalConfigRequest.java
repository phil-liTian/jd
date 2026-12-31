package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
public class GetGlobalConfigRequest {
    /**
     * 会员池ID
     */
    private Long bonusPoolId;
    /**
     * 项目ID，注：不传或者传0时，表示查询集团层全局配置
     */
    private Long projectId;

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
}
