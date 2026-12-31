package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopExtraField;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 商户额外字段 Repository
 */
@Repository
public class ShopExtraFieldRepository extends BaseRepository<ShopExtraField> {

    /**
     * 逻辑删除
     * @param id 记录ID
     * @param mallId 商场ID
     * @return 是否成功
     */
    public boolean deleteById(long id, long mallId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("IsDel").ne(true);
        Update update = new Update();
        update.set("IsDel", true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var result = mongoTemplate.updateFirst(new Query(criteria), update, ShopExtraField.class);
        return result.getModifiedCount() > 0;
    }

    /**
     * 更新非标准字段
     * @param id 记录ID
     * @param mallId 商场ID
     * @param update 更新内容
     * @return 更新后的记录
     */
    public ShopExtraField updateExtraFields(long id, long mallId, Update update) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("IsDel").ne(true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return findOneAndUpdate(criteria, update, false);
    }

    /**
     * 根据商户ID和商场ID查询
     * @param shopId 商户ID
     * @param mallId 商场ID
     * @return 记录
     */
    public ShopExtraField getByShopId(long shopId, long mallId) {
        Criteria criteria = Criteria.where("ShopID").is(shopId)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("IsDel").ne(true);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, ShopExtraField.class);
    }
}