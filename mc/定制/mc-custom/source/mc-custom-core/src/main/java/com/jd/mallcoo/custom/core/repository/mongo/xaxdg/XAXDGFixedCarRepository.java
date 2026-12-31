package com.jd.mallcoo.custom.core.repository.mongo.xaxdg;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xadyc.FixedCar;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-18
 */
@Repository
public class XAXDGFixedCarRepository extends BaseIDRepository<FixedCar> {
    /**
     * 添加日志
     * @param id
     * @param log
     * @return
     */
    public void addLogs(long id, ConciseOperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs",log);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        Query query = new Query(criteria);
        mongoTemplate.updateFirst(query, update, FixedCar.class);
     }
}
