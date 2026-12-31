package com.jd.mallcoo.custom.core.repository.mongo.emeixianxia;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.emeixianxia.LocalMemberRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-07-16
 */
@Repository
public class LocalMemberRecordRepository extends BaseIDRepository<LocalMemberRecord> {
    /**
     *
     * @return
     */
    public LocalMemberRecord updateRecord(long id, String  idNum, OperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(!StringUtils.isEmpty(idNum)){
            update.set("IDNum",idNum);
        }
        if(log!=null){
            update.push("Logs", log);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        FindAndModifyOptions options=new FindAndModifyOptions();
        options.returnNew(true);
        return  mongoTemplate.findAndModify(new Query(criteria), update, options, LocalMemberRecord.class);
    }
}
