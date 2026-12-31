package com.jd.mallcoo.custom.mpcore.repository.mongo.zhonghuan;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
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
    private Query activeId(long mallId, long id) {
        return Query.query(Criteria.where("MallID").is(mallId).and("_id").is(id).and("IsDel").is(false));
    }
    public ShopRecommendedDishes getDetail(long mallId, long id) {
        return mongoTemplate.findOne(activeId(mallId, id), ShopRecommendedDishes.class);
    }
    private Update audit(ShopRecommendedDishes entity) {
        return new Update().set("UpdatorID", entity.getUpdatorId()).set("Updator", entity.getUpdator())
                .set("UpdateTime", entity.getUpdateTime());
    }
    public ShopRecommendedDishes updateDishes(ShopRecommendedDishes entity) {
        return mongoTemplate.findAndModify(activeId(entity.getMallid(), entity.getId()),
                audit(entity).set("ShopName", entity.getShopName()).set("Dishes", entity.getDishes()),
                FindAndModifyOptions.options().returnNew(true), ShopRecommendedDishes.class);
    }
    public boolean deleteByMallAndId(ShopRecommendedDishes entity) {
        return mongoTemplate.updateFirst(activeId(entity.getMallid(), entity.getId()),
                audit(entity).set("IsDel", true), ShopRecommendedDishes.class).getMatchedCount() > 0;
    }
}
