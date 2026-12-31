package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesRequest;
import com.jd.mallcoo.custom.core.repository.mongo.zhonghuan.ShopRecommendedDishesRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ShopRecommendedDishes;
import org.junit.Test;
import java.lang.reflect.Field;
import java.util.Arrays;
import static org.junit.Assert.*;

public class ShopRecommendedDishesQueryTest {
    private ZhongHuanService service(ShopRecommendedDishesRepository repository) throws Exception {
        var service = new ZhongHuanService() {
            @Override public String formatImgUrl(String path) { return "https://images.example/" + path; }
        };
        Field field = ZhongHuanService.class.getDeclaredField("shopRecommendedDishesRepository");
        field.setAccessible(true); field.set(service, repository);
        return service;
    }
    private ZhongHuanShopRecommendedDishesRequest request(long mallId) {
        var request = new ZhongHuanShopRecommendedDishesRequest();
        request.setMallID(mallId); request.setShopId(101L); return request;
    }
    @Test public void returnsOrderedNamesAndFormattedImages() throws Exception {
        var repository = new ShopRecommendedDishesRepository() {
            @Override public ShopRecommendedDishes getByShop(long mallId, long shopId) {
                assertEquals(10008L, mallId); assertEquals(101L, shopId);
                var entity = new ShopRecommendedDishes();
                var first = new ShopRecommendedDishes.Dish(); first.setName("鱼"); first.setImagePath("fish.png");
                var second = new ShopRecommendedDishes.Dish(); second.setName("面"); second.setImagePath("noodle.jpg");
                entity.setDishes(Arrays.asList(first, second)); return entity;
            }
        };
        var result = service(repository).getShopRecommendedDishesList(request(10008L)).getData();
        assertEquals(2, result.size()); assertEquals("鱼", result.get(0).getName());
        assertEquals("https://images.example/fish.png", result.get(0).getImageUrl());
        assertEquals("面", result.get(1).getName());
    }
    @Test public void absentConfigReturnsEmptyArray() throws Exception {
        var repository = new ShopRecommendedDishesRepository() {
            @Override public ShopRecommendedDishes getByShop(long mallId, long shopId) { return null; }
        };
        assertTrue(service(repository).getShopRecommendedDishesList(request(10008L)).getData().isEmpty());
    }
    @Test(expected = IllegalStateException.class) public void databaseFailureIsNotAnEmptySuccess() throws Exception {
        var repository = new ShopRecommendedDishesRepository() {
            @Override public ShopRecommendedDishes getByShop(long mallId, long shopId) { throw new IllegalStateException("database unavailable"); }
        };
        service(repository).getShopRecommendedDishesList(request(10008L));
    }
    @Test(expected = BizException.class) public void invalidMallRejectedBeforeQuery() throws Exception {
        service(null).getShopRecommendedDishesList(request(0));
    }
}
