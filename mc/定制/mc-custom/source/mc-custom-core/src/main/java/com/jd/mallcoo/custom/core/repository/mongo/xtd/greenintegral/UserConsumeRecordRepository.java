package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.UserConsumeRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 公约商户
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
@Repository
public class UserConsumeRecordRepository extends BaseIDRepository<UserConsumeRecord> {


    public boolean existsByTradeId(long mallId,String tradeId,long userId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("TradeID").is(tradeId).and("UserId").is(userId);
        return mongoTemplate.exists(new Query(where),UserConsumeRecord.class);
    }
    /**
     * 更新状态
     * @param id
     * @param status
     * @return
     */
    public boolean updateStatus(long id,Integer status){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status",status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        //options.upsert(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, UserConsumeRecord.class)!=null;
    }

    /**
     * 获取记录
     * @param id
     * @return
     */
    public UserConsumeRecord getRecord(long id){
        var where = Criteria.where(DBConsts.ID).is(id).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), UserConsumeRecord.class);
    }
}
