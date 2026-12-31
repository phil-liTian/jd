package com.jd.mallcoo.custom.mpcore.repository.mongo.yidigang;

import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryInvoicingConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.SaveInvoicingConfigReq;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.GlobalConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.InvoicingConfig;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class InvoicingConfigRepository extends BaseRepository<InvoicingConfig> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public InvoicingConfig qryInvoicingConfig(QryInvoicingConfigReq request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("IsDel").is(false);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, InvoicingConfig.class);
    }

    public InvoicingConfig qryInvoicingConfigByType(Long mallID, int bType) {
        Criteria criteria = Criteria.where("MallID").is(mallID).and("BusinessType").is(bType).and("IsDel").is(false);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, InvoicingConfig.class);
    }
}
