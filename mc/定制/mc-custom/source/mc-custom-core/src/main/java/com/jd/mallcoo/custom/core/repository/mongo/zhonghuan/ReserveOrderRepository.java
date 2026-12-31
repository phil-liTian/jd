package com.jd.mallcoo.custom.core.repository.mongo.zhonghuan;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ReserveOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ReserveParkingSpaceConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */
@Repository
public class ReserveOrderRepository extends BaseIDRepository<ReserveOrder> {

    /**
     *添加日志
     * @param id 订单id
     * @return 返回订单详情
     */
    public ReserveOrder getOrder(long id){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        return mongoTemplate.findOne(new Query(criteria),ReserveOrder.class);
    }
    /**
     *添加日志
     * @param log
     * @return
     */
    public ReserveOrder addLog(long id,ConciseOperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        return mongoTemplate.findAndModify(new Query(criteria), update, ReserveOrder.class);
    }

    /**
     * 修改状态
     * @param id
     * @param status
     * @param log
     * @return
     */
    public ReserveOrder update(long id,Integer status ,ConciseOperateLog log){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        update.set("Status",status);
        return mongoTemplate.findAndModify(new Query(criteria), update, ReserveOrder.class);
    }

    /**
     * 修改状态
     * @param id
     * @param status
     * @param log
     * @return
     */
    public ReserveOrder update(long id,Integer status ,ConciseOperateLog log,LocalDateTime enterTime){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.push("Logs",log);
        update.set("Status",status);
        if(status==1){
            update.set("EnterTime",enterTime);
        }
        return mongoTemplate.findAndModify(new Query(criteria), update, ReserveOrder.class);
    }

    /**
     * 判断预约时间内是否预约过
     * @param mallId
     * @param plateNo
     * @return
     */
    public boolean existsByPlateNo(long mallId,String plateNo,LocalDateTime appointmentTime){
        var startTime=LocalDateTime.of(appointmentTime.toLocalDate(), LocalTime.MIN);
        var endTime=startTime.plusDays(1);
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("PlateNo").is(plateNo).and("Status").in(0,1,2).and("AppointmentTime")
                .gte(startTime).lt(endTime);
        return mongoTemplate.exists(new Query(criteria), ReserveOrder.class);
    }

    /**
     * 判断预约时间内是否预约过
     * @param mallId
     * @return
     */
    public long getPlateNoCount(long mallId, long userId, LocalDateTime appointmentTime){
        var startTime=LocalDateTime.of(appointmentTime.toLocalDate(), LocalTime.MIN);
        var endTime=startTime.plusDays(1);
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("UserId").is(userId).and("Status").in(0,1,2).and("AppointmentTime")
                .gte(startTime).lt(endTime);
        Query query=new Query(criteria);
        query.fields().include("PlateNo");
        return mongoTemplate.find(query, ReserveOrder.class).size();
    }
}
