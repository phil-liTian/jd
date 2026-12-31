package com.jd.mallcoo.custom.core.repository.mongo.xjzx;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xjzx.XJZXQRUpgradeConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 新嘉中心 - 扫码升级活动配置数据访问（C 端用，只读）
 */
@Repository
public class XJZXQRUpgradeConfigRepository extends BaseRepository<XJZXQRUpgradeConfig> {

    /**
     * 根据 MallID + ID 获取活动配置
     */
    public XJZXQRUpgradeConfig getConfig(long mallID, long id) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("MallID").is(mallID);
        return mongoTemplate.findOne(new Query(criteria), XJZXQRUpgradeConfig.class);
    }
}