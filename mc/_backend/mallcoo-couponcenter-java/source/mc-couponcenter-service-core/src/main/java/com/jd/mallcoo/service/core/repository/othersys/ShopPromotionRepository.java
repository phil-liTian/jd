package com.jd.mallcoo.service.core.repository.othersys;


import com.jd.mallcoo.pojo.othersys.ShopPromotion;
import com.jd.mallcoo.service.core.repository.base.SPMallBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 商户优惠表 - 仓储
 */
@Repository
public class ShopPromotionRepository extends SPMallBaseRepository<ShopPromotion, String> {

    /**
     * 删除投放ID对应的所有数据
     *
     * @param picmID
     */
    public void deleteByPicmID(long picmID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("PICMID").is(picmID));

        super.delete(query);
    }
}
