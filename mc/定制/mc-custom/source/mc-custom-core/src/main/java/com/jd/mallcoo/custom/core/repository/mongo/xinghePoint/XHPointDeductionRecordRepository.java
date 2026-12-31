package com.jd.mallcoo.custom.core.repository.mongo.xinghePoint;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionRecord;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Repository
public class XHPointDeductionRecordRepository extends BaseRepository<XHPointDeductionRecord> {
    /**
     * 根据Id获取记录
     * @return
     */
    public XHPointDeductionRecord getRecordByID(long id){
        var where = Criteria.where(DBConsts.ID).is(id).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), XHPointDeductionRecord.class);
    }

    public XHPointDeductionRecord getRecordByOrderNo(long mallID, String OrderNo){

        try {
            //查询主库
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());

            var where = Criteria.where(DBConsts.MAll_ID).is(mallID).and("OrderNo").is(OrderNo).and("IsDel").ne(true);
            return mongoTemplate.findOne(new Query(where), XHPointDeductionRecord.class);

        }catch (Exception ex)
        {
            return null;
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }

    }

//    public Pager<IntegralDeductionRecordDto> qryIntegralDeductionRecordPage(IntegralDeductionRecordRequest req) {
//
//        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
//
//        if(req.getMallCardTypeID() != null){
//            criteria.and("MallCardTypeID").is(req.getMallCardTypeID());
//        }
//
//        if(req.getRuleID() != null){
//            criteria.and("RuleID").is(req.getRuleID());
//        }
//        if(req.getShopID() != null){
//            criteria.and("ShopID").is(req.getShopID());
//        }
//        if (StringUtils.isNotEmpty(req.getMobile())) {
//            criteria.and("Mobile").is(req.getMobile());
//        }
//        if (StringUtils.isNotEmpty(req.getCardNo())) {
//            criteria.and("CardNo").is(req.getCardNo());
//        }
//        if(req.getStatus() != null){
//            criteria.and("Status").is(req.getStatus());
//        }
//        if (StringUtils.isNotEmpty(req.getRuleName())) {
//            criteria.and("RuleName").regex(".*" + req.getRuleName() + ".*");
//        }
//        if (req.getStartTime() != null && req.getEndTime() != null) {
//            Criteria endTime = Criteria.where("CreateTime").gte(req.getStartTime()); //展示结束时间 大于等于 搜索开始时间
//            Criteria startTime = Criteria.where("CreateTime").lte(req.getEndTime()); //展示开始时间 小于【等于】 搜索结束时间
//            criteria.andOperator(endTime, startTime);
//        }
//
//        return getPage(req.getPageIndex(), req.getPageSize(), criteria, IntegralDeductionRecordDto.class, "CreateTime");
//    }

    public  boolean updateDeductionAmount(long id, Double refundAmount, Double refundBonus){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();

        if (refundAmount != null) {
            update.inc("DeductionAmount", -refundAmount);
            update.set("ReturnDeductionAmount", refundAmount);

        }
        if (refundBonus != null) {
            update.inc("UseBonus", -refundBonus);
            update.set("ReturnUseBonus", refundBonus);

        }

//        var dbRecord = mongoTemplate.findOne(new Query(criteria), IntegralDeductionRecord.class);
//        if(dbRecord != null){
//            if (refundAmount != null) {
//                BigDecimal reAmount = new BigDecimal(String.valueOf(refundAmount)).setScale(2, RoundingMode.HALF_UP);
//                BigDecimal deAmount = new BigDecimal(String.valueOf(dbRecord.getDeductionAmount())).setScale(2, RoundingMode.HALF_UP);
//                BigDecimal result = deAmount.subtract(reAmount).setScale(2, RoundingMode.HALF_UP);
////                if(refundAmount.doubleValue() < 0){
////                    amount = deAmount.subtract(reAmount);
////                }
//                update.set("DeductionAmount", result.doubleValue());
//            }
//            if (refundBonus != null) {
//                BigDecimal reBonus = new BigDecimal(String.valueOf(refundBonus)).setScale(2, RoundingMode.HALF_UP);
//                BigDecimal useBonus = new BigDecimal(String.valueOf(dbRecord.getUseBonus())).setScale(2, RoundingMode.HALF_UP);
//                BigDecimal result = useBonus.subtract(reBonus).setScale(2, RoundingMode.HALF_UP);
//                update.set("UseBonus", result.doubleValue());
//            }
//        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XHPointDeductionRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateLogs(long id, Integer refundType, String rollBackRefID, String returnOrderNo) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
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
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XHPointDeductionRecord.class);
        return updateResult.getModifiedCount() > 0;
    }

    public List<XHPointDeductionRecord> deductionAmountCount(long mallId, long ruleId, long cardId, Long userID, Long shopId){
        try {
            //查询主库
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("RuleID").is(ruleId).and("MallCardTypeID").is(cardId);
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
            return mongoTemplate.find(new Query(where), XHPointDeductionRecord.class);
        }catch (Exception ex)
        {
            return null;
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }


}
