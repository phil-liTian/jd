package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.shop.ThirdPartyShopCode;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 第三方商户编号 Repository
 * 对应 .NET: ThirdPartyShopCodeRepositoryAsync
 */
@Repository
public class ThirdPartyShopCodeRepo extends SPMallBaseRepository<ThirdPartyShopCode, Long> {

    /**
     * 餐饮获取第三方商户ID
     */
    public ThirdPartyShopCode getByShopID(Long mallID, Long shopID, String TPSTID) {
        Criteria criteria = Criteria.where("IsDel").is(false)
                .and("MallID").is(mallID)
                .and("ShopID").is(shopID)
                .and("IsInline").is(false)
                .and("TPSTID").is(TPSTID);
        Query query = Query.query(criteria);
        return getMongoTemplate().findOne(query, getEntityClass());
    }
}
