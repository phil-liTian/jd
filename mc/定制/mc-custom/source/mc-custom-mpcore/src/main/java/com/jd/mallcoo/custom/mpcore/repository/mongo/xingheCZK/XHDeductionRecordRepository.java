package com.jd.mallcoo.custom.mpcore.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHDeductionRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class XHDeductionRecordRepository extends BaseIDRepository<XHDeductionRecord> {


    public XHDeductionRecord changeRecordStatus(long id, Integer status, ConciseOperateLog log)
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
        return mongoTemplate.findAndModify(query,update,options,XHDeductionRecord.class);
    }

    public List<XHDeductionRecord> getRecordByID(List<Long> ids)
    {
        Criteria criteria = Criteria.where("OrderID").in(ids);
        Query query = new Query(criteria);
        return query(query);
    }

}
