package com.jd.paas.custom.service.core.repository.mongo.point;

import com.jd.paas.custom.pojo.mongo.base.OperateLog;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionRecord;
import com.jd.paas.custom.service.core.repository.mongo.GrandJoyBaseRepository;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import com.jd.paas.custom.common.enums.DBConst;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Repository
public class IntegralDeductionRecordRepository extends GrandJoyBaseRepository<IntegralDeductionRecord, Long> {
    /**
     * 根据Id获取记录
     * @return
     */
    public IntegralDeductionRecord getRecordByID(long id){
        var where = Criteria.where(DBConst.ID).is(id).and("IsDel").ne(true);
        return get(new Query(where));
    }

    public IntegralDeductionRecord getRecordByOrderNo(long mallID, String OrderNo){

        //查询主库
        var where = Criteria.where(DBConst.MAll_ID).is(mallID).and("OrderNo").is(OrderNo).and("IsDel").ne(true);
        return get(new Query(where), ReadPreference.primaryPreferred());

    }

    public boolean updateDeductionAmount(long id, Double refundAmount, Double refundBonus){
        Criteria criteria = Criteria.where(DBConst.ID).is(id);
        Update update = new Update();

        if (refundAmount != null) {
            update.inc("DeductionAmount", -refundAmount.doubleValue());
            update.inc("ReturnDeductionAmount", refundAmount.doubleValue());
        }
        if (refundBonus != null) {
            update.inc("UseBonus", -refundBonus.doubleValue());
            update.inc("ReturnUseBonus", refundBonus.doubleValue());
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = findOneAndUpdate(new Query(criteria), update);
        return updateResult != null;
    }



    public void updateRecordStatus(IntegralDeductionRecord dbRecord) {
        Map<String, Object> update = new HashMap<>();
        update.put("Logs", dbRecord.getLogs());
        update.put("Status",dbRecord.getStatus());
        update.put("ModifyBonusRefID",dbRecord.getModifyBonusRefID());
        update.put("UpdateTime", LocalDateTime.now());
        updateOne(dbRecord.getId(),update);
    }




    public boolean updateLogs(long id, OperateLog log) {
        return updateLogs(id, log, null, null, null);
    }

    public boolean updateLogs(long id, OperateLog log, Integer refundType, String rollBackRefID, String returnOrderNo) {
        Criteria criteria = Criteria.where(DBConst.ID).is(id);
        Update update = new Update();
        if (log != null) {
            update.push("Logs", log);
        }
        if (refundType != null) {
            update.set("RefundType", refundType.intValue());
            update.set("Status", refundType);
        }
        if (rollBackRefID != null) {
            update.push("RollBackRefIDList", rollBackRefID);
        }
        if(returnOrderNo != null){
            update.set("ReturnOrderNo", returnOrderNo);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }

        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = findOneAndUpdate(new Query(criteria), update);
        return updateResult != null;
    }

    public List<IntegralDeductionRecord> deductionAmountCount(long mallId, long ruleId, long cardId, Long userID, Long shopId){
            //查询主库
            var where = Criteria.where(DBConst.MAll_ID).is(mallId).and("IsDel").ne(true).and("RuleID").is(ruleId).and("MallCardTypeID").is(cardId);
            where.and("Status").in(new ArrayList<>() {{
                add(1);
                add(3);
            }});
            if(userID != null){
                where.and("UserID").is(userID);
            }
            if(shopId != null){
                where.and("ShopID").is(shopId);
            }
            //当日
            var now= LocalDateTime.now();
            var sTime=LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
            var eTime=sTime.plusDays(1).minusSeconds(1);
            Criteria endTime = Criteria.where("CreateTime").gte(sTime); //展示结束时间 大于等于
            Criteria startTime = Criteria.where("CreateTime").lte(eTime); //展示开始时间 小于【等于】 搜索结束时间
            where.andOperator(endTime, startTime);

            return getList(new Query(where), ReadPreference.primaryPreferred());
    }


}
