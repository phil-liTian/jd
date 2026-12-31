package com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys;

import com.jd.mallcoo.cardvoucher.contract.entity.ShopPromotion;
import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 商户优惠表仓储
 * 对应 C#: ShopPromotionRepositoryAsync (Mc.Coupon.API.Repository.OtherSys)
 * 数据库: SP_Mall
 */
//@Repository
public class ShopPromotionRepository extends MallBaseRepository<ShopPromotion, String> {
    /**
     * 根据投放ID列表删除记录
     *
     * @param picmIDs 投放ID列表
     */
    public void deleteByPICMIDs(List<Long> picmIDs) {
        Query query = Query.query(Criteria.where("PICMID").in(picmIDs));
        delete(query);
    }

    public void deleteByPICMID(Long picmID) {
        Query query = Query.query(Criteria.where("PICMID").is(picmID));
        delete(query);
    }
}
