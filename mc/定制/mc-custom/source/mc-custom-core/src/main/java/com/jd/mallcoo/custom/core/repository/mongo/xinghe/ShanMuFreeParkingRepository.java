package com.jd.mallcoo.custom.core.repository.mongo.xinghe;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.ShanMuFreeParking;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;

/**
 * @author liuxiaoqing45
 * @date 2024-12-11
 */
@Repository
public class ShanMuFreeParkingRepository extends BaseIDRepository<ShanMuFreeParking> {

    /**
     * 获取当天成功的推送
     * @return
     */
     public ShanMuFreeParking getShanMuFreeParkingByDay(long mallId,long userId)
     {
         var now= LocalDate.now();
         try {
             mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
             var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId)
                     .and("IsMqSend").is(true).and(DBConsts.CREATE_TIME).gt(LocalDateTime.of(now, LocalTime.of(0,0)))
                     .lt(LocalDateTime.of(now.plusDays(1), LocalTime.of(0,0)));
             Query query=new Query(where);
             query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
             return  mongoTemplate.findOne(query, ShanMuFreeParking.class);
         }catch (Exception ex)
         {
             throw new BizException(0, "获取记录失败");
         }finally {
             mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
         }
     }

    /**
     * 更新数据
     * @return
     */
    public ShanMuFreeParking update(long id,String shanMuResult,Boolean hasMqSend,String mqResult,String remarks) {
        var where = Criteria.where(DBConsts.ID).is(id).and("IsMqSend").is(false);
        Update update = new Update();
        if(!StringUtils.isEmpty(shanMuResult)){
            update.set("ShanMuResult", shanMuResult);
        }
        if(!StringUtils.isEmpty(mqResult)){
            update.set("MqResult", mqResult);
        }
        if(hasMqSend!=null){
            update.set("IsMqSend", hasMqSend);
        }
        if(!StringUtils.isEmpty(remarks)){
            update.set("Remarks", remarks);
        }
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        var options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where), update, ShanMuFreeParking.class);
    }
}
