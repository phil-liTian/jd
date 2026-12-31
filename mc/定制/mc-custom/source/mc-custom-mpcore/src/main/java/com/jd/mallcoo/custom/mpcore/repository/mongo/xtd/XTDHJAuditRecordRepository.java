package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.HJAuditRecord;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2026-04-01
 */
@Repository
public class XTDHJAuditRecordRepository extends BaseIDRepository<HJAuditRecord> {


    /**
     * 审核
     * @return
     */
    public HJAuditRecord audit(long id, Integer auditStatus, ConciseOperateLog auditInfo){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("IsDel").is(false);
        Update update = new Update();
        update.set("AuditStatus",auditStatus);
        update.set("auditInfo",auditInfo);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return  findOneAndUpdate(criteria,update,false);
    }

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
