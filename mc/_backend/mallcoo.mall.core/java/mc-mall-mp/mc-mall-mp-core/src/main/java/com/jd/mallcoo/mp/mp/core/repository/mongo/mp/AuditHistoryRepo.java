package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.AuditHistory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 审核历史 Repository
 * 对应 .NET: AuditHistoryRepo
 */
@Repository
public class AuditHistoryRepo extends SPMallBaseRepository<AuditHistory, Long> {

    /**
     * 根据商场申请ID获取审核历史列表
     */
    public List<AuditHistory> getListByMallApplyID(Long mallApplyID) {
        Criteria criteria = Criteria.where("MallApplyID").is(mallApplyID);
        Query query = Query.query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "AuditTime"));
        return getMongoTemplate().find(query, getEntityClass());
    }
}
