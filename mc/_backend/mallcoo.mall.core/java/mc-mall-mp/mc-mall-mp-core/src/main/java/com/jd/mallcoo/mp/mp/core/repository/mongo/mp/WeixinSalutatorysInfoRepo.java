package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.weixin.WeixinSalutatorysInfo;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 微信欢迎词信息 Repository
 * 对应 .NET: WeixinSalutatorysInfoRepo
 */
@Repository
public class WeixinSalutatorysInfoRepo extends SPMallBaseRepository<WeixinSalutatorysInfo, Long> {

    /**
     * 根据商场ID获取微信欢迎词信息
     */
    public WeixinSalutatorysInfo getSalutatorysByMallID(Long mallID) {
        Criteria criteria = Criteria.where("MallID").is(mallID);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public WeixinSalutatorysInfo get(Long id) {
        return findById(id);
    }
}
