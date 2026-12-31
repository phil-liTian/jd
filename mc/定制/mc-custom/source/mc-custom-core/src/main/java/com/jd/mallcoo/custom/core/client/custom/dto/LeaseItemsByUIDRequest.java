package com.jd.mallcoo.custom.core.client.custom.dto;

import java.io.Serializable;
import java.util.List;

/**
 * 调用 .NET 项目 /api/custom/Lease/LeaseItemsByUID 接口的请求体
 * 该接口为内部服务调用，不进行 Token 校验，UID 由入参传入
 */
public class LeaseItemsByUIDRequest implements Serializable {

    /**
     * 商场ID
     */
    private Long MallID;

    /**
     * 用户ID
     */
    private Long UID;

    /**
     * 分页页码，默认 1
     */
    private Integer PageIndex = 1;

    /**
     * 分页大小，默认 10
     */
    private Integer PageSize = 10;

    /**
     * 物品ID列表（可选），用于批量查询指定物品
     */
    private List<Long> ItemIDs;

    public Long getMallID() { return MallID; }

    public void setMallID(Long mallID) { MallID = mallID; }

    public Long getUID() { return UID; }

    public void setUID(Long UID) { this.UID = UID; }

    public Integer getPageIndex() { return PageIndex; }

    public void setPageIndex(Integer pageIndex) { PageIndex = pageIndex; }

    public Integer getPageSize() { return PageSize; }

    public void setPageSize(Integer pageSize) { PageSize = pageSize; }

    public List<Long> getItemIDs() { return ItemIDs; }

    public void setItemIDs(List<Long> itemIDs) { ItemIDs = itemIDs; }
}