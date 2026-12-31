package com.jd.paas.custom.api.core.repository.mongo.page;

import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.page.PageTemplateConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class PageTemplateConfigRepository extends GrandJoyBaseRepository<PageTemplateConfig, Long> {
    public PageTemplateConfig queryById(long id,long mallId){
        Criteria criteria = Criteria.where(DBConst.ID).is(id).and(DBConst.IS_DEL).is(false)
                .and("MallID").is(mallId);
        return this.get(new Query(criteria));
    }
}
