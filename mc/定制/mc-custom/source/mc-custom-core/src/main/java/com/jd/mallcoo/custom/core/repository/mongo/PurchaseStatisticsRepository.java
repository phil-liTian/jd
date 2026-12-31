package com.jd.mallcoo.custom.core.repository.mongo;

import com.jd.mallcoo.custom.pojo.mongo.base.AutoIncremented;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.PurchaseStatistics;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 16:37
 * @Desc TODO
 */

@Repository
public class PurchaseStatisticsRepository extends BaseStringRepository<PurchaseStatistics> {
    /**
     * 新增购买量
     * @param id
     * @param buyCount
     * @param maxCount
     * @return
     */
    public boolean incPurchaseCount(String id,int buyCount,int maxCount)
    {
        var criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("count", buyCount);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        options.upsert(true);
        PurchaseStatistics andModify = mongoTemplate.findAndModify(new Query(criteria),
                update, options, PurchaseStatistics.class);
        if(andModify.getCount()>maxCount){
            resetPurchaseCount(andModify.getId(),buyCount);
            return false;
        }
        return andModify != null;
    }

    /**
     * 购买量还原
     * @param id
     * @param buyCount
     * @return
     */
    public void resetPurchaseCount(String id,int buyCount)
    {
        var criteria = Criteria.where(DBConsts.ID).is(id)
                .and("count").gte(buyCount);

        Update update = new Update();
        update.inc("count", -buyCount);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        mongoTemplate.findAndModify(new Query(criteria),
                update, options, PurchaseStatistics.class);
    }

    public PurchaseStatistics getStatisticsById(String statsId) {
        var criteria = Criteria.where(DBConsts.ID).is(statsId);
        return mongoTemplate.findOne(new Query(criteria), PurchaseStatistics.class);
    }
}
