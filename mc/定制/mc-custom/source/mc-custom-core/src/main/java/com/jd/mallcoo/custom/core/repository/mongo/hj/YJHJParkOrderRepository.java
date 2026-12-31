package com.jd.mallcoo.custom.core.repository.mongo.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.YJHJParkOrder;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2025/1/14 17:05
 * @Desc TODO
 */

@Repository
public class YJHJParkOrderRepository {
    @Autowired
    protected MongoTemplate mongoTemplate;

    public void updateInvoiceStatus(Long mallid, String billCode, int invoiceStatus) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallid)
                .and("BillCode").is(billCode);
        Update update = new Update();
        update.set("InvoiceStatus",invoiceStatus);
        mongoTemplate.updateFirst(new Query(criteria),update, YJHJParkOrder.class);
    }
}
