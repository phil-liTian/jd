package com.jd.mallcoo.custom.core.repository.mongo.cddyc;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.cddyc.DYCGiftPackage;
import com.jd.mallcoo.custom.pojo.mongo.custom.cddyc.MQOpenOrBindingMallCard;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class OpenOrBindingMallCardRepository extends BaseIDRepository<MQOpenOrBindingMallCard> {


    /**
     * 调整投放券库存
     * @param id
     * @param status
     * @return
     */
    public  boolean UpdateBizStatus(long id, int status)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("BizStatus", status);
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, MQOpenOrBindingMallCard.class);
        return updateResult.getModifiedCount() > 0;
    }

}
