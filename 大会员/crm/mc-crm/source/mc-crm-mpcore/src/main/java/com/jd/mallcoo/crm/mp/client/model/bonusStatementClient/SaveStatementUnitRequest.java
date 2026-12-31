package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
public class SaveStatementUnitRequest {
    /**
     * 主键id
     */
    private Long id;
    /**
     * 集团ID
     */
    private Long groupId;
    /**
     * 项目ID
     */
    private Long projectId;
    /**
     * 结算单位名称
     */
    private String name;
    /**
     * 商户ID集合
     */
    private List<Long> shopIds;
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

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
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
