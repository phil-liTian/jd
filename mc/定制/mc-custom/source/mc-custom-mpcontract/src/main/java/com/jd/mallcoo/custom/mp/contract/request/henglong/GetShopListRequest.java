package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetShopListRequest extends BasePageRequest {

    @ApiModelProperty(value = "商户标题/商户Id")
    private String shopName;

    /**
     * 状态
     * 1：正常
     * 2：冻结
     */
    @ApiModelProperty(value = "状态： 1：正常；2：冻结")
    private Integer status;

    @ApiModelProperty(value = "状态： 0：上架；1：下架")
    private Integer hiddenStatus;

    @ApiModelProperty(value = "业态分类ID")
    private Integer categoryID;

    @ApiModelProperty(value = "业态主题ID")
    private Integer categoryThemeID;

    @ApiModelProperty(value = "状态： 1：正常；2：MP创建失败；3：MP更新失败；4：CRM同步失败")
    private Integer syncStatus;

    public Integer getHiddenStatus() {
        return hiddenStatus;
    }

    public void setHiddenStatus(Integer hiddenStatus) {
        this.hiddenStatus = hiddenStatus;
    }

    public Integer getSyncStatus() {
        return syncStatus;
    }

    public void setSyncStatus(Integer syncStatus) {
        this.syncStatus = syncStatus;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Integer categoryID) {
        this.categoryID = categoryID;
    }

    public Integer getCategoryThemeID() {
        return categoryThemeID;
    }

    public void setCategoryThemeID(Integer categoryThemeID) {
        this.categoryThemeID = categoryThemeID;
    }
}
