package com.jd.mallcoo.custom.mp.contract.dto.yidigang;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * 精选商品
 */
public class SelectProductDto extends BaseDto {

    //店铺背景图
    @ExcelIgnore
    private String bgImage;

    //人气臻品
    @ApiModelProperty(value = "人气臻品")
    @ExcelProperty(index = 6,value = "人气臻品")
    private boolean starProductsTag;

    //- 当季上新 -
    @ApiModelProperty(value = "当季上新")
    @ExcelProperty(index = 7,value = "当季上新")
    private boolean newSeasonTag;

    //region 商品信息
    //商品Id
    @ApiModelProperty(value = "商品Id")
    @ExcelProperty(index = 2,value = "商品Id")
    private Long productID;

    //商品名称
    @ApiModelProperty(value = "商品名称")
    @ExcelProperty(index = 3,value = "商品名称")
    private String productName;

    //商品编码
    @ApiModelProperty(value = "商品编码")
    @ExcelProperty(index = 4,value = "商品编码")
    private String productCode;

    //商品图片
    @ApiModelProperty(value = "商品图片")
    @ExcelProperty(index = 5,value = "商品图片")
    private String productPhoto;

    //商品默认sku划线价
    @ApiModelProperty(value = "商品默认sku划线价")
    @ExcelIgnore
    private Double MarketPrice;

    //商品默认SKU销售价
    @ApiModelProperty(value = "商品默认SKU销售价")
    @ExcelIgnore
    private Double SumPrice;

    //商品默认SKU需支付金额
    @ApiModelProperty(value = "商品默认SKU需支付金额")
    @ExcelIgnore
    private Double Price;

    //商品默认SKU需支付积分
    @ApiModelProperty(value = "商品默认SKU需支付积分")
    @ExcelIgnore
    private Double Bonus;


    //商户ID
    @ApiModelProperty(value = "商户ID")
    @ExcelProperty(index = 0,value = "商户ID")
    private Long shopID;

    //商户名称
    @ApiModelProperty(value = "商户名称")
    @ExcelProperty(index = 1,value = "商户名称")
    private String shopName;
    //endregion

    //权重
    @ApiModelProperty(value = "权重")
    @ExcelProperty(index = 8,value = "权重")
    private int rank;

    /**
     * 0:禁用; 1:启用;
     */
    @ApiModelProperty(value = "状态")
    @ExcelIgnore
    private Integer status;
    @ExcelProperty(index = 9,value = "状态")
    private String statusStr;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        String statusStr = "";
        if(status != null){
            switch (status){
                case 0:
                    statusStr = "禁用";
                    break;
                case 1:
                    statusStr = "启用";
                    break;
                default:
                    statusStr ="";
                    break;
            }
        }
        this.statusStr = statusStr;
        this.status = status;
    }

    public String getStatusStr() {
        return statusStr;
    }

    public void setStatusStr(String statusStr) {
        this.statusStr = statusStr;
    }

    public String getBgImage() {
        return bgImage;
    }

    public void setBgImage(String bgImage) {
        this.bgImage = bgImage;
    }

    public boolean isStarProductsTag() {
        return starProductsTag;
    }

    public void setStarProductsTag(boolean starProductsTag) {
        this.starProductsTag = starProductsTag;
    }

    public boolean isNewSeasonTag() {
        return newSeasonTag;
    }

    public void setNewSeasonTag(boolean newSeasonTag) {
        this.newSeasonTag = newSeasonTag;
    }

    public Long getProductID() {
        return productID;
    }

    public void setProductID(Long productID) {
        this.productID = productID;
    }

    public String getProductName() {
        return productName;
    }

    public void setProductName(String productName) {
        this.productName = productName;
    }

    public String getProductCode() {
        return productCode;
    }

    public void setProductCode(String productCode) {
        this.productCode = productCode;
    }

    public String getProductPhoto() {
        return productPhoto;
    }

    public void setProductPhoto(String productPhoto) {
        this.productPhoto = productPhoto;
    }

    public Double getMarketPrice() {
        return MarketPrice;
    }

    public void setMarketPrice(Double marketPrice) {
        MarketPrice = marketPrice;
    }

    public Double getSumPrice() {
        return SumPrice;
    }

    public void setSumPrice(Double sumPrice) {
        SumPrice = sumPrice;
    }

    public Double getPrice() {
        return Price;
    }

    public void setPrice(Double price) {
        Price = price;
    }

    public Double getBonus() {
        return Bonus;
    }

    public void setBonus(Double bonus) {
        Bonus = bonus;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

}
