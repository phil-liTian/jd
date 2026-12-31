package com.jd.mallcoo.custom.core.repository.mongo.xhj;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.ExchangeThePointRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-06-24
 */
@Repository
public class ExchangeThePointRecordRepository extends BaseIDRepository<ExchangeThePointRecord> {


    /**
     * 更新状态
     * @return
     */
    public    ExchangeThePointRecord updateStatus(long id, Integer status,String remarks, ConciseOperateLog log){
        Criteria criteria=Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(status!=null){
            update.set("Status", status);
        }
        if(!StringUtils.isEmpty(remarks)){
            update.set("Remarks", remarks);
        }
        update.set(DBConsts.UPDATE_TIME,LocalDateTime.now());
        update.push("Logs",log);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        options.upsert(false);
        return mongoTemplate.findAndModify(new Query(criteria),update, options, ExchangeThePointRecord.class);
    }
}
