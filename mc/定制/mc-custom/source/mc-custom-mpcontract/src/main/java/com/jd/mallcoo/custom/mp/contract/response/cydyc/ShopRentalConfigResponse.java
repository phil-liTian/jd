package com.jd.mallcoo.custom.mp.contract.response.cydyc;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class ShopRentalConfigResponse {

    /*id*/
    @ApiModelProperty(value = "分类ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    /*类型*/
    @ApiModelProperty("类型")
    private int shopRentalType;

    /*类型描述*/
    @ApiModelProperty(value = "类型描述")
    private String shopRentalTypeStr;

    /*状态描述*/
    @ApiModelProperty(value = "状态描述")
    private String bizStatusStr;

    public String getBizStatusStr() {
        return bizStatusStr;
    }

    public void setBizStatusStr(String bizStatusStr) {
        this.bizStatusStr = bizStatusStr;
    }

    public String getShopRentalTypeStr() {
        return shopRentalTypeStr;
    }

    public void setShopRentalTypeStr(String shopRentalTypeStr) {
        this.shopRentalTypeStr = shopRentalTypeStr;
    }

    /*分类名称*/
    @ApiModelProperty(value = "分类名称")
    private String categoryName;

    /*权重*/
    @ApiModelProperty(value = "权重")
    private Integer rank;

    /*图片*/
    @ApiModelProperty(value = "图片")
    private String image;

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