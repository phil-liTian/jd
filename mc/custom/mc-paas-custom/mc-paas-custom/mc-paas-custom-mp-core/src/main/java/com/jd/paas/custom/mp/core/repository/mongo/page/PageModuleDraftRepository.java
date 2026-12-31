package com.jd.paas.custom.mp.core.repository.mongo.page;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.page.PageModuleDraft;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class PageModuleDraftRepository extends GrandJoyBaseRepository<PageModuleDraft, Long> {

    public void batchDel(Long configId, Long mallId) {
        Query removeQuery = new Query(Criteria.where("ConfigId").is(configId).and("MallID").is(mallId));
        super.updateMany(removeQuery, new Update().set(DBConst.IS_DEL, true));
    }
}
