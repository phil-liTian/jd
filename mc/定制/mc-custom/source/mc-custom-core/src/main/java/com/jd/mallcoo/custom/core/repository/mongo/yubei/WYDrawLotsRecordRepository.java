package com.jd.mallcoo.custom.core.repository.mongo.yubei;

import com.jd.mallcoo.custom.common.enums.dlsdgc.ExchangeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.SendCouponStatusEnum;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftExchangeOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLots;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLotsRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@Repository
public class WYDrawLotsRecordRepository extends BaseIDRepository<WYDrawLotsRecord> {
    /**
     * 根据ID
     * @return
     */
    public WYDrawLotsRecord getDrawLotsRecordById(long id,long mallId) {
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), WYDrawLotsRecord.class);
    }

    public WYDrawLotsRecord getDrawLotsRecordByUser(long userID,long mallId,long itemID) {
        var where = Criteria.where("UserID").is(userID).and(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("ItemID").is(itemID);
        return mongoTemplate.findOne(new Query(where), WYDrawLotsRecord.class);
    }

    public List<WYDrawLotsRecord> getDrawLotsRecordByOwn(long mallId, long itemID) {
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("ItemID").is(itemID).and("HasWon").is(true);
        return mongoTemplate.find(new Query(where), WYDrawLotsRecord.class);
    }

    /**
     * 更新状态
     *
     * @param id
     * @param log
     * @return
     */
    public boolean updateStatus(long id, boolean isDel, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("IsDel", isDel);
        if (log != null) {
            update.push("Logs", log);
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, WYDrawLotsRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新状态
     *
     * @param id
     * @param hasOwn
     * @param log
     * @return
     */
    public boolean updateLogStatus(long id, String vCode, Boolean hasOwn, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if (hasOwn != null) {
            update.set("HasWon", hasOwn);
            update.set("WonTime", LocalDateTime.now());
        }
        if(vCode != null){
            update.set("CouponInfoModel.CouponVCode", vCode);
        }
        if (log != null) {
            update.push("Logs", log);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, WYDrawLotsRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

}
