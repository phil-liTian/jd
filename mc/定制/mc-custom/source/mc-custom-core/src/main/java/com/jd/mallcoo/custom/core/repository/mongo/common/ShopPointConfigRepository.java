package com.jd.mallcoo.custom.core.repository.mongo.common;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.common.ShopPointConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025-02-24
 */
@Repository
public class ShopPointConfigRepository  extends BaseRepository<ShopPointConfig> {

    /**
     * 获取组件内容
     *
     * @return
     */
    public ShopPointConfig getShopPointConfig(long mallId) {
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId);
        return mongoTemplate.findOne(new Query(where),ShopPointConfig.class);
    }
}
