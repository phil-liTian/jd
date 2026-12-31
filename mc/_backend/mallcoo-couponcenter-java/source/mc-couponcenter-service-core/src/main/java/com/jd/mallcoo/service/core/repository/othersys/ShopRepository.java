package com.jd.mallcoo.service.core.repository.othersys;

import com.jd.mallcoo.pojo.othersys.Shop;
import com.jd.mallcoo.service.core.repository.base.SPMallBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;


@Repository
public class ShopRepository extends SPMallBaseRepository<Shop, Long> {

    /**
     * 更新存在团购
     *
     * @param idList 商户ID集合
     */
    public void updateHasGroupon(List<Long> idList) {
        Query query = new Query(Criteria.where("_id").in(idList));
        Update update = new Update().set("HasGroupon", true);
        super.updateMany(query, update);
    }

    /**
     * 更新存在活动
     *
     * @param idList 商户ID集合
     */
    public void updateHasActivity(List<Long> idList) {
        Query query = new Query(Criteria.where("_id").in(idList));
        Update update = new Update().set("HasActivity", true);
        super.updateMany(query, update);
    }

    /**
     * 更新存在优惠
     *
     * @param idList 商户ID集合
     */
    public void updateHasPromotion(List<Long> idList) {
        Query query = new Query(Criteria.where("_id").in(idList));
        Update update = new Update().set("HasPromotion", true);
        super.updateMany(query, update);
    }
}
