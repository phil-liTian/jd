package com.jd.mallcoo.custom.core.repository.mongo.ifs;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.MedalDiscountOrder;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-07-03
 */
@Repository
public class MedalDiscountOrderRepository extends BaseIDRepository<MedalDiscountOrder> {


    /**
     * 添加日志
     * @param id
     * @param log
     * @return
     */
    public MedalDiscountOrder addLog(long id,OperateLog log){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, MedalDiscountOrder.class);
    }

    /**
     * 变更状态
     * @param id
     * @param log
     * @return
     */
    public MedalDiscountOrder updateStatus(long id,int status,OperateLog log){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("Status",status);
        update.push("Logs",log);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, MedalDiscountOrder.class);
    }
}
