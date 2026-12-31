package com.jd.mallcoo.custom.core.repository.mongo.dlsdgc;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftCouponInfo;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class GiftCouponInfoRepository extends BaseRepository<GiftCouponInfo> {
    /**
     * 根据ID获取礼品信息
     * @param id
     * @return
     */
    public GiftCouponInfo getGiftCoupon(long id) {
        GiftCouponInfo entity = GiftCouponInfo.CreateEntity(GiftCouponInfo.class);
        entity.setId(id);
        return queryById(entity);
    }

    /**
     * 调整投放券库存
     * @param id
     * @param count
     * @return
     */
    public  boolean UpdateCouponCount(long id,int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.inc("RemainCount",-count);
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, GiftCouponInfo.class);
        return updateResult.getModifiedCount() > 0;
    }
}
