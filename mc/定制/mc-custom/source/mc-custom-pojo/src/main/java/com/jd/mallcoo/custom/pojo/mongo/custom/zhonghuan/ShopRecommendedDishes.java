package com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;
import java.util.List;
@Document(collection = "ZhHShopRecommendedDishes")
public class ShopRecommendedDishes extends BaseMallIdEntity {
    @Field("ShopID")
    private long shopId;
    @Field("ShopName")
    private String shopName;
    @Field("Dishes")
    private List<Dish> dishes;
    public long getShopId() { return shopId; }
    public void setShopId(long shopId) { this.shopId = shopId; }
    public String getShopName() { return shopName; }
    public void setShopName(String shopName) { this.shopName = shopName; }
    public List<Dish> getDishes() { return dishes; }
    public void setDishes(List<Dish> dishes) { this.dishes = dishes; }
    public static class Dish {
        @Field("Name") private String name;
        @Field("ImagePath") private String imagePath;
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getImagePath() { return imagePath; }
        public void setImagePath(String imagePath) { this.imagePath = imagePath; }
    }
}
