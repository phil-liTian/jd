package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class ShopListRequest extends BaseMallIDRequest {
    private String storeInfoId;
    private String storeName;
    private String regionId;
    private String floorId;
    private String catalogId;
    private String initials;
    private Integer pageIndex;
    private Integer pageSize;

    public String getStoreInfoId() {
        return storeInfoId;
    }

    public void setStoreInfoId(String storeInfoId) {
        this.storeInfoId = storeInfoId;
    }

    public String getStoreName() {
        return storeName;
    }

    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }

    public String getRegionId() {
        return regionId;
    }

    public void setRegionId(String regionId) {
        this.regionId = regionId;
    }

    public String getFloorId() {
        return floorId;
    }

    public void setFloorId(String floorId) {
        this.floorId = floorId;
    }

    public String getCatalogId() {
        return catalogId;
    }

    public void setCatalogId(String catalogId) {
        this.catalogId = catalogId;
    }

    public String getInitials() {
        return initials;
    }

    public void setInitials(String initials) {
        this.initials = initials;
    }

    public String getPageIndex() {
        return pageIndex + "";
    }

    public void setPageIndex(Integer pageIndex) {
        this.pageIndex = pageIndex;
    }

    public String getPageSize() {
        return pageSize + "";
    }

    public void setPageSize(Integer pageSize) {
        this.pageSize = pageSize;
    }

    @Override
    public String validate() {
        if (pageIndex == null || pageIndex == 0) {
            return "页码错误";
        }
        if (pageSize == null || pageSize == 0) {
            return "每页条数错误";
        }
        return super.validate();
    }
}
