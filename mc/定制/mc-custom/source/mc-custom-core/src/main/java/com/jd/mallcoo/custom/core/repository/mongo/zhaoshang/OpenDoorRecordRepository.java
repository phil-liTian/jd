package com.jd.mallcoo.custom.core.repository.mongo.zhaoshang;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang.OpenDoorRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;

/**
 * @author liuxiaoqing45
 * @date 2025-04-21
 */
@Repository
public class OpenDoorRecordRepository extends BaseIDRepository<OpenDoorRecord> {

    /**
     * 添加日志
     * @param log
     * @return
     */
    public  OpenDoorRecord addLog(long id,ConciseOperateLog log,Boolean isDel){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.push("Logs",log);
       if(isDel!=null){
           update.set(DBConsts.IS_DEL,isDel);
       }
        return mongoTemplate.findAndModify(new Query(criteria), update, OpenDoorRecord.class);
    }

    /**
     *保存
     * @param record
     * @return
     */
    public OpenDoorRecord save(OpenDoorRecord record){
        return mongoTemplate.insert(record);
    }

    /**
     * 获取当天开门次数
     * @return
     */
    public long getCountByDay(long mallId,long userId,long configId){
        Criteria criteria = Criteria.where("ConfigId").is(configId).and("UserId").is(userId).and(DBConsts.MAll_ID).is(mallId);
        var endTime=LocalDateTime.of(LocalDate.now().plusDays(1), LocalTime.of(0,0,0)) ;
        var startTime=endTime.plusDays(-1);
        criteria.and("CreateTime").gte(startTime).lt(endTime);
        return mongoTemplate.count(new Query(criteria),OpenDoorRecord.class);
    }
}
