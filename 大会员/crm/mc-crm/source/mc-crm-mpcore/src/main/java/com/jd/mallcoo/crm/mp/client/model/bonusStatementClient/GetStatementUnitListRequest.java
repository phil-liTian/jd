package com.jd.mallcoo.crm.mp.client.model.bonusStatementClient;

import java.util.List;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
public class GetStatementUnitListRequest {
    /**
     * 集团ID
     */
    private Long groupId;
    /**
     * 项目ID，注：传值时默认为项目层，否则为集团层
     */
    private List<Long> projectIds;
    /**
     * 结算单位名称
     */
    private String name;
    /**
     * 商户ID
     */
    private Long shopId;
    /**
     * 不传或者传0表示全部结算单位， 1|项目默认结算单位 2|自定义结算单位
     */
    private Integer unitType;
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

    public List<Long> getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(List<Long> projectIds) {
        this.projectIds = projectIds;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getUnitType() {
        return unitType;
    }

    public void setUnitType(Integer unitType) {
        this.unitType = unitType;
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
