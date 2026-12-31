package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.MallActivityLimit;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 活动商场限制 Repository
 * 对应 .NET: MallActivityLimitRepo
 */
@Repository
public class MallActivityLimitRepo extends SPMallBaseRepository<MallActivityLimit, Long> {

    /**
     * 是否有数据
     */
    public boolean isExists() {
        Query query = new Query();
        return getMongoTemplate().exists(query, getEntityClass());
    }

    /**
     * 查询数据
     */
    public MallActivityLimit getOne() {
        Query query = new Query();
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    /**
     * 修改数据
     */
    public void modifyData(MallActivityLimit mallActivityLimit) {
        Criteria criteria = Criteria.where("ID").is(mallActivityLimit.getId());
        Query query = Query.query(criteria);
        Update update = new Update();
        update.set("MallIDList", mallActivityLimit.getMallIDList());
        update.set("UpdateID", mallActivityLimit.getUpdateID());
        update.set("UpdateTime", LocalDateTime.now());
        getMongoTemplate().findAndModify(query, update, getEntityClass());
    }
}
