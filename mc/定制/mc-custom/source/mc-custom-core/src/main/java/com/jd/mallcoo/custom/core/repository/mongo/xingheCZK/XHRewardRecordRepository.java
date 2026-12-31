package com.jd.mallcoo.custom.core.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHRewardRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class XHRewardRecordRepository extends BaseIDRepository<XHRewardRecord> {


    public XHRewardRecord changeRecordStatus(long id, Integer status, ConciseOperateLog log)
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
        return mongoTemplate.findAndModify(query,update,options,XHRewardRecord.class);
    }


    public List<XHRewardRecord> getRewardListByOrderNoList(List<String> orderNos){

        Criteria criteria = Criteria.where("OrderNo").in(orderNos);
        return mongoTemplate.find(new Query(criteria), XHRewardRecord.class);

    }

}
