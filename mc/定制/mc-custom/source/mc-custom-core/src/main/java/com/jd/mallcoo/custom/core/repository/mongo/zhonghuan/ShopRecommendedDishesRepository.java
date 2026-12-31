package com.jd.mallcoo.custom.core.repository.mongo.zhonghuan;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ShopRecommendedDishes;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.stereotype.Repository;

@Repository
public class ShopRecommendedDishesRepository extends BaseRepository<ShopRecommendedDishes> {
    public ShopRecommendedDishes getByShop(long mallId, long shopId) {
        return mongoTemplate.findOne(Query.query(Criteria.where("MallID").is(mallId)
                .and("ShopID").is(shopId).and("IsDel").is(false)), ShopRecommendedDishes.class);
    }
}
