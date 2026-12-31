package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 精选商品
 */
@Document(collection = "YDGSelectProduct")
public class YDGSelectProduct extends BaseMallIdEntity {

    //店铺背景图
    @Field(value = "BgImage")
    private String bgImage;

    //人气臻品
    @Field(value = "StarProductsTag")
    private boolean starProductsTag;

    //- 当季上新 -
    @Field(value = "NewSeasonTag")
    private boolean newSeasonTag;

    //region 商品信息
    //商品Id
    @Field(value = "ProductID")
    private Long productID;

    //商品名称
    @Field(value = "ProductName")
    private String productName;

    //商品编码
    @Field(value = "ProductCode")
    private String productCode;

    //商品图片
    @Field(value = "ProductPhoto")
    private String productPhoto;

    //商品默认sku划线价
    @Field(value = "MarketPrice")
    private Double marketPrice;

    //商品默认SKU销售价
    @Field(value = "SumPrice")
    private Double sumPrice;

    //商品默认SKU需支付金额
    @Field(value = "Price")
    private Double price;

    //商品默认SKU需支付积分
    @Field(value = "Bonus")
    private Double bonus;

    //商户ID
    @Field(value = "ShopID")
    private Long shopID;

    //商户名称
    @Field(value = "ShopName")
    private String shopName;
    //endregion


    //权重
    @Field(value = "Rank")
    private int rank;

    /**
     * 0:禁用; 1:启用;
     */
    @Field(value = "Status")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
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
        return marketPrice;
    }

    public void setMarketPrice(Double marketPrice) {
        this.marketPrice = marketPrice;
    }

    public Double getSumPrice() {
        return sumPrice;
    }

    public void setSumPrice(Double sumPrice) {
        this.sumPrice = sumPrice;
    }

    public Double getPrice() {
        return price;
    }

    public void setPrice(Double price) {
        this.price = price;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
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

    public String getBgImage() {
        return bgImage;
    }

    public void setBgImage(String bgImage) {
        this.bgImage = bgImage;
    }
}
