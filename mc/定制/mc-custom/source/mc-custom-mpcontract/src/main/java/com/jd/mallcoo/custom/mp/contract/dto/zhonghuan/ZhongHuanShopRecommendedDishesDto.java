package com.jd.mallcoo.custom.mp.contract.dto.zhonghuan;

import java.util.List;

public class ZhongHuanShopRecommendedDishesDto {

    private long id;

    private long shopId;

    private String shopName;

    private List<Dish> dishes;
    public long getId() { return id; }
    public void setId(long id) { this.id = id; }
    public long getShopId() { return shopId; }
    public void setShopId(long shopId) { this.shopId = shopId; }
    public String getShopName() { return shopName; }
    public void setShopName(String shopName) { this.shopName = shopName; }
    public List<Dish> getDishes() { return dishes; }
    public void setDishes(List<Dish> dishes) { this.dishes = dishes; }
    public static class Dish {
        private String name;
        private String imagePath;
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getImagePath() { return imagePath; }
        public void setImagePath(String imagePath) { this.imagePath = imagePath; }
    }
}
