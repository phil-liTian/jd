package com.jd.mallcoo.custom.mp.contract.request.huiju.car;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjcar.MenuInfoModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import java.util.List;

public class UpdateCarConfigRequest extends BaseMallIDRequest {

    @Min(0)
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "单次购买时长（天）")
    private Integer day;

    /**
     * 头图
     */
    @ApiModelProperty(value = "头图")
    private String image;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开 链接")
    private String url;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开 链接")
    private String sysID;

    /**
     * 协议管理
     */
    @ApiModelProperty(value = "协议管理")
    private String description;

    /**
     * 购买数量上限（库存上限），为空或0时不限制
     */
    @ApiModelProperty(value = "购买数量上限（库存上限），为空或0时不限制")
    private Integer stockLimit;

    //region 套餐管理
    /**
     * 套餐列表
     */
    @ApiModelProperty(value = "套餐列表")
    private List<MenuInfoModel> menuList;
    //endregion


    public Integer getDay() {
        return day;
    }

    public void setDay(Integer day) {
        this.day = day;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public List<MenuInfoModel> getMenuList() {
        return menuList;
    }

    public void setMenuList(List<MenuInfoModel> menuList) {
        this.menuList = menuList;
    }

    public Integer getStockLimit() {
        return stockLimit;
    }

    public void setStockLimit(Integer stockLimit) {
        this.stockLimit = stockLimit;
    }
}
