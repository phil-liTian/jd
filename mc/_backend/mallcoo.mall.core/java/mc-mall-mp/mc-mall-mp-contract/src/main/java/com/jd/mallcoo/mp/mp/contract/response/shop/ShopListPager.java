package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.jd.mallcoo.mp.common.Pager;

import java.util.List;

/**
 * 商家列表分页器
 * 继承 Pager 并添加 isBaseNavigate2 字段
 *
 * @author mallcoo
 */
public class ShopListPager extends Pager<ShopListItemDTO> {

    /**
     * 是否支持BaseNavigate2.0
     */
    private Boolean isBaseNavigate2;

    /**
     * 排序字段
     */
    private String sortField;

    /**
     * 排序方向
     */
    private String sortDirection;

    public ShopListPager(long pageIndex, long pageSize, long totalCount, List<ShopListItemDTO> data) {
        super(pageIndex, pageSize, totalCount, data);
    }

    public Boolean getIsBaseNavigate2() {
        return isBaseNavigate2;
    }

    public void setIsBaseNavigate2(Boolean isBaseNavigate2) {
        this.isBaseNavigate2 = isBaseNavigate2;
    }

    public String getSortField() {
        return sortField;
    }

    public void setSortField(String sortField) {
        this.sortField = sortField;
    }

    public String getSortDirection() {
        return sortDirection;
    }

    public void setSortDirection(String sortDirection) {
        this.sortDirection = sortDirection;
    }
}