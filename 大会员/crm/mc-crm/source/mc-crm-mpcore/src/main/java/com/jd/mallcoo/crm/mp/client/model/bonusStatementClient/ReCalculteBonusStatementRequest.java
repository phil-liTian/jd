package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
public class ReCalculteBonusStatementRequest {
    /**
     * 主键id
     */
    private Long id;
    /**
     * 修改人ID
     */
    private Long updateId;
    /**
     * 修改人
     */
    private String updater;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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
