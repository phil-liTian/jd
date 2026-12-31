package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.pojo.mongo.model.ModelEngineCapability;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 能力域仓储（识别侧只读）
 *
 * @author mallcoo
 */
@Repository
public class ModelEngineCapabilityRepository extends BaseRepository<ModelEngineCapability, Long> {

    /** 按 code 查询能力域 */
    public ModelEngineCapability getByCode(String code) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("code").is(code));
        return super.get(query);
    }
}
