package com.jd.mallcoo.custom.core.repository.mongo.xtd;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopCategory;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 一级业态分类 Repository（core 层，供同步任务使用）
 */
@Repository
public class ShopCategoryRepository extends BaseRepository<ShopCategory> {

    /**
     * 根据商场ID获取所有未删除的分类列表
     */
    public List<ShopCategory> listByMallID(long mallID) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.find(new Query(criteria), ShopCategory.class);
    }

    /**
     * 根据商场ID和分类ID查询（含已软删除记录，用于 sync 恢复场景）
     */
    public ShopCategory getByCategoryID(long mallID, int categoryID) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("CategoryID").is(categoryID);
        return mongoTemplate.findOne(new Query(criteria), ShopCategory.class);
    }

    /**
     * 更新分类名称、商户数量、批次号，并恢复已软删除的记录（通过 _id 精确定位）
     */
    public void updateSyncFields(long id, String categoryName, long shopCount, long batchNo) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update()
                .set("CategoryName", categoryName)
                .set("ShopCount", shopCount)
                .set("SyncBatch", batchNo)
                .set(DBConsts.IS_DEL, false)
                .set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateFirst(new Query(criteria), update, ShopCategory.class);
    }

    /**
     * sync 结束后：未被本次批次号标记的分类即为上游已删除，软删除
     */
    public void softDeleteUnmarked(long mallID, long batchNo) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("SyncBatch").ne(batchNo)
                .and(DBConsts.IS_DEL).ne(true);
        Update update = new Update()
                .set(DBConsts.IS_DEL, true)
                .set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateMulti(new Query(criteria), update, ShopCategory.class);
    }
}