package com.jd.mallcoo.custom.core.repository.mongo.xtd;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.HJAuditRecord;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2026-04-01
 */
@Repository
public class XTDHJAuditRecordRepository extends BaseIDRepository<HJAuditRecord> {
    /**
     * 获取会员同步记录
     */
    public HJAuditRecord getRecord(long groupId, long userId){
        var where = Criteria.where("GroupId").is(groupId)
                .and("UserId").is(userId)
                .and("IsDel").is(false)
              .and("AuditStatus").is(1);
        Query query=new Query(where);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return mongoTemplate.findOne(query, HJAuditRecord.class);
    }
}
