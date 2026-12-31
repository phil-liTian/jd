package com.jd.mallcoo.cardvoucher.mp.repository.shared;

import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import com.jd.mallcoo.spmall.pojo.ShopActivity;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 商户与活动表-仓储
 * 对应 C#: ShopActivityRepositoryAsync
 */
@Repository
public class ShopActivityRepository extends MallBaseRepository<ShopActivity, String> {

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 更新业务数据
     *
     * @param entity 商户活动实体
     */
    public void updateBusinessData(ShopActivity entity) {
        Query query = Query.query(
            Criteria.where("MallID").is(entity.getMallID())
                .and("ActivityID").is(entity.getActivityID())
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
        mongoTemplate.remove(query, ShopActivity.class);
    }
}
