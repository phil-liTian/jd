package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.other.Template;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 模板 Repository
 * 对应 .NET: TemplateRepo
 */
@Repository
public class TemplateRepo extends SPMallBaseRepository<Template, Long> {

    /**
     * 根据模板ID获取模板
     */
    public Template findByTemplateId(String templateId) {
        Query query = new Query(Criteria.where("TemplateID").is(templateId));
        return get(query);
    }
}
