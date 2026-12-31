package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopCategory;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 一级业态分类 Repository（mpcore 层，供后台管理使用）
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
     * 根据商场ID和分类ID查询（未删除）
     */
    public ShopCategory getByCategoryID(long mallID, int categoryID) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("CategoryID").is(categoryID)
                .and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.findOne(new Query(criteria), ShopCategory.class);
    }

    /**
     * 更新增值服务清单（通过 _id 精确定位）
     */
    public void updateValueServices(long id, List<String> valueServices) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update()
                .set("ValueServices", valueServices)
                .set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        mongoTemplate.updateFirst(new Query(criteria), update, ShopCategory.class);
    }
}