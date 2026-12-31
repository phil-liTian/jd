package com.jd.mallcoo.custom.core.repository.mongo.cddyc;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.cddyc.DYCGiftPackage;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class GiftPackageConfigRepository extends BaseRepository<DYCGiftPackage> {


    /**
     * 调整投放券库存
     * @param id
     * @param putInID
     * @param count
     * @return
     */
    public  boolean UpdateCouponRemainCount(long id, long putInID, int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("CouponInfoList").elemMatch(Criteria.where("PutID").is(putInID).and("RemainCount").gte(count));
        Update update = new Update();
        update.inc("CouponInfoList.$.RemainCount", -count);
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, DYCGiftPackage.class);
        return updateResult.getModifiedCount() > 0;
    }

}
