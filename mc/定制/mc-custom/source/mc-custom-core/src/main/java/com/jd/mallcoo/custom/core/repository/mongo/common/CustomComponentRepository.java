package com.jd.mallcoo.custom.core.repository.mongo.common;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.common.CustomComponent;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2023-10-26
 */
@Repository
public class CustomComponentRepository extends BaseRepository<CustomComponent> {

    /**
     * 获取组件内容
     *
     * @return
     */
    public CustomComponent getComponent(long mallId, String code) {
        var where= Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and("ComponentCode").is(code);
        return mongoTemplate.findOne(new Query(where),CustomComponent.class);
    }
}
