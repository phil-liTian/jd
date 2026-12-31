package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateProductInfoRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "id")
    private int id;

    //店铺背景图
    private String bgImage;

    //人气臻品
    private boolean starProductsTag;

    //- 当季上新 -
    private boolean newSeasonTag;

    //region 商品信息
    //商品Id
    private Long productID;

    //商品名称
    private String productName;

    //商品编码
    private String productCode;

    //商户ID
    private Long shopID;

    //商户名称
    private String shopName;

    //权重
    private int rank;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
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

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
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
}
