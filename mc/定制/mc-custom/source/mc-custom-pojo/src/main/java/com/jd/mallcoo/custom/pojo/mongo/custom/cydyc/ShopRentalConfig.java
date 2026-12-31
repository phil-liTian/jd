package com.jd.mallcoo.custom.pojo.mongo.custom.cydyc;

import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.common.enums.ShopRentalTypeEnum;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商户租赁配置表
 */
@Document(collection = "ShopRentalConfig")
public class ShopRentalConfig extends BaseMallIdEntity {

    public ShopRentalConfig() {
        shopRentalType = ShopRentalTypeEnum.SHOP_UNPAID.getCode();
    }

    /*类型*/
    @Field("shopRentalType")
    private int shopRentalType;

    /*分类名称*/
    @Field(value = "CategoryName")
    private String categoryName;

    /*权重*/
    @Field(value = "Rank")
    private Integer rank;

    /*图片*/
    @Field(value = "Image")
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
