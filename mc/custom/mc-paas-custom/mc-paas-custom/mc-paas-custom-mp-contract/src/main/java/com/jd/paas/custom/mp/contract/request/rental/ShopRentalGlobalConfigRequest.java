package com.jd.paas.custom.mp.contract.request.rental;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ShopRentalGlobalConfigRequest extends BaseMallIdRequest {

    @ApiModelProperty(value = "id")
    private Long id;

    /*类型*/
    @ApiModelProperty("类型")
    private int shopRentalType;

    /*分类名称*/
    @ApiModelProperty(value = "分类名称")
    private String categoryName;

    /*权重*/
    @ApiModelProperty(value = "权重")
    private Integer rank;

    @ApiModelProperty(value = "全局配置图片")
    private String image;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public int getShopRentalType() {
        return shopRentalType;
    }

    public void setShopRentalType(int shopRentalType) {
        this.shopRentalType = shopRentalType;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }
}
