package com.jd.mallcoo.custom.mp.contract.request.zhonghuan;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import java.util.List;
import com.jd.mallcoo.custom.mp.contract.dto.zhonghuan.ZhongHuanShopRecommendedDishesDto;

public class ZhongHuanShopRecommendedDishesSaveRequest extends BaseMallIDRequest {

    private Long id;

    private long shopId;

    private List<ZhongHuanShopRecommendedDishesDto.Dish> dishes;
    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public long getShopId() { return shopId; }
    public void setShopId(long shopId) { this.shopId = shopId; }
    public List<ZhongHuanShopRecommendedDishesDto.Dish> getDishes() { return dishes; }
    public void setDishes(List<ZhongHuanShopRecommendedDishesDto.Dish> dishes) { this.dishes = dishes; }
}
