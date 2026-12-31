package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.lease;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseDeductionRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class HJLeaseDeductionRecordRepository extends BaseIDRepository<HJLeaseDeductionRecord> {


    public HJLeaseDeductionRecord changeRecordStatus(long id, Integer status, ConciseOperateLog log)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        if(status != null){
            update.set("Status", status);
        }
        if(log != null){
            update.push("Logs",log);
        }
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,HJLeaseDeductionRecord.class);
    }

}
