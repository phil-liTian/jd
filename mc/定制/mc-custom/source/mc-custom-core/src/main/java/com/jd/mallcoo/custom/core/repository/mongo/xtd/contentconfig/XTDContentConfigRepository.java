package com.jd.mallcoo.custom.core.repository.mongo.xtd.contentconfig;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig.XTDContentConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 新天地 内容配置 Repository（C 端，只读）
 */
@Repository
public class XTDContentConfigRepository extends BaseRepository<XTDContentConfig> {

    /**
     * 根据 id + mallId 查单条（仅返回启用且未删除的记录）
     *
     * @param id     内容分类ID（= Mongo _id）
     * @param mallId 商场ID
     * @return 命中返回实体；不存在/已禁用/已删除返回 null
     */
    public XTDContentConfig getConfigById(long id, long mallId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.MAll_ID).is(mallId)
                .and("Status").is(1)
                .and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.findOne(new Query(criteria), XTDContentConfig.class);
    }
}