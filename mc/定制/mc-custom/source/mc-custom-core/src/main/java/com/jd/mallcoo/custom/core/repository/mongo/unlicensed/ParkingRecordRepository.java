package com.jd.mallcoo.custom.core.repository.mongo.unlicensed;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.unlicensed.ParkingRecord;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 停车记录Repository
 * 
 * @author mallcoo
 */
@Repository
public class ParkingRecordRepository extends BaseIDRepository<ParkingRecord> {

    /**
     * 根据车牌号和状态查询
     * 
     * @param plateNumber 车牌号
     * @param status 状态
     * @return 停车记录列表
     */
    public List<ParkingRecord> queryByPlateNumberAndStatus(String plateNumber, Integer status) {
        Criteria criteria = Criteria.where("PlateNumber").is(plateNumber);
        if (status != null) {
            criteria.and("Status").is(status);
        }
        return query(criteria);
    }

    /**
     * 根据用户ID查询停车中的记录
     * 
     * @param userId 用户ID
     * @return 停车记录列表
     */
    public List<ParkingRecord> queryParkingRecordsByUserId(String userId) {
        Criteria criteria = Criteria.where("UserID").is(userId)
                .and("Status").is(1); // 停车中
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        return query(query);
    }

    /**
     * 根据用户ID查询所有停车记录
     * 
     * @param userId 用户ID
     * @return 停车记录列表
     */
    public List<ParkingRecord> queryAllRecordsByUserId(String userId) {
        Criteria criteria = Criteria.where("UserID").is(userId);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        return query(query);
    }

    /**
     * 根据车牌号查询停车中的记录
     * 
     * @param plateNumber 车牌号
     * @return 停车记录
     */
    public ParkingRecord queryParkingRecordByPlateNumber(String plateNumber) {
        Criteria criteria = Criteria.where("PlateNumber").is(plateNumber)
                .and("Status").is(1); // 停车中
        return queryOne(criteria);
    }

    /**
     * 更新同步状态
     * 
     * @param recordId 记录ID
     * @param syncStatus 同步状态
     * @param syncErrorMsg 同步错误信息
     */
    public void updateSyncStatus(Long recordId, Integer syncStatus, String syncErrorMsg) {
        Query query = new Query(Criteria.where("_id").is(recordId));
        Update update = new Update();
        update.set("SyncStatus", syncStatus);
        update.set("SyncErrorMsg", syncErrorMsg);
        update.set("LastSyncTime", LocalDateTime.now());
        update.set("UpdateTime", LocalDateTime.now());
        if (syncErrorMsg != null) {
            update.inc("SyncRetryCount", 1);
        }
        mongoTemplate.updateFirst(query, update, getClassT());
    }

    /**
     * 更新停车状态
     * 
     * @param recordId 记录ID
     * @param status 状态
     * @param exitTime 出场时间
     */
    public void updateStatus(Long recordId, Integer status, LocalDateTime exitTime) {
        Query query = new Query(Criteria.where("_id").is(recordId));
        Update update = new Update();
        update.set("Status", status);
        update.set("UpdateTime", LocalDateTime.now());
        if (exitTime != null) {
            update.set("ExitTime", exitTime);
        }
        mongoTemplate.updateFirst(query, update, getClassT());
    }

    /**
     * 更新停车费用
     * 
     * @param recordId 记录ID
     * @param fee 费用
     * @param duration 时长
     */
    public void updateFee(Long recordId, java.math.BigDecimal fee, Integer duration) {
        Query query = new Query(Criteria.where("_id").is(recordId));
        Update update = new Update();
        update.set("Fee", fee);
        update.set("Duration", duration);
        update.set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, getClassT());
    }
}