package com.jd.mallcoo.custom.core.repository.mongo.tgl.vic;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data.EXTHJBindCarInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10
 * @Desc 太古汇预约记录Repository
 */
@Repository
public class VicReservationRecordRepository extends BaseRepository<VicReservationRecord> {

    public List<VicReservationRecord> findByReservationDate(Long mallID, LocalDate reservationDate,
                                      LocalTime reservationSession,
                                      List<String> tableIds) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("status").in(1,2)
                .and("tableId").in(tableIds)
                .and("reservationDate").is(reservationDate);
        List<VicReservationRecord> records = query(criteria);
        if(!CollectionUtils.isEmpty(records))
            return records.stream().filter(record -> record.getReservationSession()
                    .compareTo(reservationSession) == 0).collect(Collectors.toList());
        return new ArrayList<>();
    }

    public List<VicReservationRecord> findByReservationDate(Long mallID, LocalDate reservationDate,
                                                            List<String> tableIds) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("status").in(1,2)
                .and("tableId").in(tableIds)
                .and("reservationDate").is(reservationDate);
        return query(criteria);
    }

    public boolean existReservationRecord(Long mallID, Long userId, LocalDate reservationDate) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("status").nin(4,6)
                .and("userId").in(userId)
                .and("reservationDate").is(reservationDate);
        return count(criteria) > 0;
    }

    public VicReservationRecord getDeskBasicInfo(Long mallID, String tableId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("status").in(1,2)
                .and("tableId").is(tableId);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.ASC, "reservationDate"));
        List<VicReservationRecord> records = query(query);
        if(CollectionUtils.isEmpty(records))
            return null;
        return records.stream().findFirst().get();
    }

    public VicReservationRecord findVicReservationRecordById(Long mallId,String reservationNo, String tableId) {
        Criteria criteria = Criteria.where("reservationNo").is(reservationNo)
                .and(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).is(false)
                .and("status").in(1,2);
        if (tableId.isBlank()) {
            criteria = criteria.and("tableId").is(tableId);
        }
        return queryOne(criteria);
    }

    public VicReservationRecord findVicReservationRecordByUserId(Long mallId,Long userId, String tableId) {
        Criteria criteria = Criteria.where("userId").is(userId)
                .and(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).is(false)
                .and("status").is(2)
                .and("tableId").is(tableId)
                .and("reservationDate").is(LocalDate.now());
        return queryOne(criteria);
    }

    public List<VicReservationRecord> getToDayVicOrderDishStatus() {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and("status").is(2)
                .and("reservationDate").is(LocalDate.now());

        List<VicReservationRecord> records = query(criteria);
        
        // 过滤：orderDishes不为空且至少有一个orderStatus等于"未出餐"的数据才返回
        return records.stream()
                .filter(record -> {
                    List<VicReservationRecord.VicOrderDish> orderDishes = record.getOrderDishes();
                    if (orderDishes != null && !orderDishes.isEmpty()) {
                        return orderDishes.stream()
                                .anyMatch(orderDish -> "未出餐".equals(orderDish.getOrderStatus()));
                    }
                    return false; // orderDishes为空，不返回该数据
                })
                .collect(Collectors.toList());
    }

    /**
     * 当天是否有临时单预约记录
     * @param uid
     * @return
     */
    public VicReservationRecord existUserReservationRecordToday(long uid) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and("userId").is(uid)
                .and("status").in(1,2)
                .and("reservationOrderType").is(1)
                .and("reservationDate").is(LocalDate.now());
        return queryOne(criteria);
    }

    public VicReservationRecord findById(Long mallId,Long reservationId) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(reservationId)
                .and(DBConsts.MAll_ID).is(mallId);
        return queryOne(criteria);
    }
    /**
     * 判断用户当前是否有预约
     * @param uid
     * @param comeInBefore 提前入场时间 分钟
     * @return
     */
    public VicReservationRecord existUserCurrentReservation(long uid, Integer comeInBefore) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and("userId").is(uid)
                .and("status").in(1,2)
                .and("reservationDate").is(LocalDate.now())
                .and("expireTime").gt(LocalDateTime.now());
        VicReservationRecord record = queryOne(criteria);
        if(record!=null && record.getReservationSession()
                .compareTo(LocalTime.now().plusMinutes(comeInBefore))<=0)
            return record;
        return null;
    }

    /**
     * 判断用户今天是否有预约
     * @param uid
     * @return
     */
    public VicReservationRecord existUserCurrentReservationToDay(long uid) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and("userId").is(uid)
                .and("status").in(1,2)
                .and("reservationDate").is(LocalDate.now())
                .and("expireTime").gt(LocalDateTime.now());
            return queryOne(criteria);
    }

    /**
     * 当天是否有未使用的预约记录
     * @param uid
     * @return
     */
    public boolean existUserReservationRecord(long uid) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and("userId").is(uid)
                .and("status").in(1,2)
                .and("reservationDate").is(LocalDate.now());
        return count(criteria)>0;
    }

    public void updateRecordStatus(long id, int status) {
        Map<String, Object> fields = new HashMap<>();
        fields.put("status", status);
        if(status == 3){
            fields.put("leaveTime", LocalDateTime.now());
        }
        updateFieldsById(id, fields);
    }

    public void updateRecordSyncStatus(long id, boolean status) {
        Map<String, Object> fields = new HashMap<>();
        fields.put("syncStatus", status);
        fields.put("UpdateTime", LocalDateTime.now());
        updateFieldsById(id, fields);
    }

    public VicReservationRecord getNearlyReservationRecord(long mallID, Long userId, Long reservationId,LocalDate reservationDate) {
        Criteria criteria = Criteria.where("userId").is(userId)
                .and(DBConsts.MAll_ID).is(mallID);
        if (reservationId != null && reservationId > 0) {
            criteria = criteria.and(DBConsts.ID).is(reservationId);
        }
        else{
            criteria = criteria.and("status").is(1);
        }
        if(reservationDate!=null)
            criteria = criteria.and("reservationDate").is(reservationDate);
        ISortFunction sort = x->x.with(Sort.by(Sort.Direction.ASC, "reservationDate"));
        return queryOne(criteria,sort);
    }

    public VicReservationRecord updateRecordPackageNum(long id, int packageNum) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and("packageNum").gte(-packageNum);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("packageNum",packageNum);
        update.set("teaFree",true);
        update.set("hasAfternoonTea",true);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        VicReservationRecord andModify = mongoTemplate.findAndModify(query, update, options, VicReservationRecord.class);

        return andModify;
    }
}