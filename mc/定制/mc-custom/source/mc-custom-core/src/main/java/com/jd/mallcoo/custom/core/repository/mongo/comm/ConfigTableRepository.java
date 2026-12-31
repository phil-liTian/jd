package com.jd.mallcoo.custom.core.repository.mongo.comm;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.common.ConfigTable;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class ConfigTableRepository extends BaseRepository<ConfigTable> {

    /**
     * 根据MallID和Key查询配置信息
     * @param mallId 商场ID
     * @param key 配置Key
     * @return 配置信息
     */
    public ConfigTable queryByMallIdAndKey(Long mallId, String key) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("Key").is(key);
        return queryOne(criteria);
    }

}