package com.jd.mallcoo.cardvoucher.mp.repository.shared;

import com.jd.mallcoo.cardvoucher.contract.entity.ShopPromotion;
import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 商户优惠表-仓储
 * 对应 C#: ShopPromotionRepositoryAsync
 */
@Repository
public class ShopPromotionRepository extends MallBaseRepository<ShopPromotion, String> {

    /**
     * 表名
     */
    private static final String TABLE_NAME = "ShopPromotion";

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 更新业务数据
     *
     * @param entity 商户优惠实体
     */
    public void updateBusinessData(ShopPromotion entity) {
        Query query = Query.query(
            Criteria.where("MallID").is(entity.getMallID())
                .and("PromotionID").is(entity.getPromotionID())
        );
        Update update = new Update()
            .set("StartTime", entity.getStartTime())
            .set("EndTime", entity.getEndTime())
            .set("Status", entity.getStatus());
        findOneAndUpdate(query, update);
    }

    /**
     * 根据投放ID列表删除记录
     *
     * @param picmIDs 投放ID列表
     */
    public void deleteByPICMIDs(List<Long> picmIDs) {
        Query query = Query.query(Criteria.where("PICMID").in(picmIDs));
        mongoTemplate.remove(query, ShopPromotion.class);
    }
}
