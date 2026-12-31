package com.jd.mallcoo.custom.core.repository.mongo.xtd;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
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
     * 根据商户ID和商场ID查询（含已软删除的记录，用于 sync 恢复场景）
     */
    public ShopExtraField getByShopId(long shopId, long mallId) {
        Criteria criteria = Criteria.where("ShopID").is(shopId)
                .and("MallID").is(mallId);
        return mongoTemplate.findOne(new Query(criteria), ShopExtraField.class);
    }

    /**
     * 更新标准字段（含恢复已软删除的记录，调用方通过 update.set(IS_DEL,false) 恢复）
     */
    public void updateStandardFields(long id, Update update) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateFirst(new Query(criteria), update, ShopExtraField.class);
    }

    /**
     * sync 结束后：未被本次批次号标记（本轮未 upsert）的商户即为上游已冻结/删除，软删除
     * Mongo $ne 会匹配 SyncBatch 为 null、旧批号、字段不存在的情况
     */
    public void softDeleteUnmarked(long mallId, long batchNo) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("SyncBatch").ne(batchNo)
                .and(DBConsts.IS_DEL).ne(true);
        Update update = new Update();
        update.set(DBConsts.IS_DEL, true);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateMulti(new Query(criteria), update, ShopExtraField.class);
    }
}
