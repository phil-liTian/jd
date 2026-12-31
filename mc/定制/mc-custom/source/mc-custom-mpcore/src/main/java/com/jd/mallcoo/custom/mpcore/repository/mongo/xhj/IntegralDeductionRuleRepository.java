package com.jd.mallcoo.custom.mpcore.repository.mongo.xhj;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRuleDto;
import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.SaveIntegralDeductionRuleRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCard;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.IntegralDeductionRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.IntegralDeductionRule;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class IntegralDeductionRuleRepository extends BaseRepository<IntegralDeductionRule> {
    /**
     * 根据mallId获取配置
     * @return
     */
    public IntegralDeductionRule getConfigById(long id,long mallID){
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallID).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), IntegralDeductionRule.class);
    }

    public List<IntegralDeductionRule> getConfig(long mallId, long shopId, int cardLevel){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("Status").is(1)
                .and("Shops").elemMatch(Criteria.where("ShopId").is(shopId));
//                .and("CardRules").elemMatch(Criteria.where("CardLevel").is(cardLevel));//活动 上架状态
        //处于 活动有效期
        var now = LocalDateTime.now();
        Criteria endTime = Criteria.where("ActivityEnd").gte(now); //结束时间 大于等于
        Criteria startTime = Criteria.where("ActivityBegin").lte(now); //开始时间 小于【等于】
        where.andOperator(endTime, startTime);

        return mongoTemplate.find(new Query(where), IntegralDeductionRule.class);
    }

    public IntegralDeductionRule getConfigByShopIDAndCardLevel(long mallId, long shopId, int cardLevel){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("Status").is(1)
                .and("Shops").elemMatch(Criteria.where("ShopId").is(shopId))
                .and("CardRules").elemMatch(Criteria.where("CardLevel").is(cardLevel).and("HasSelect").is(true));//活动 上架状态
        //处于 活动有效期
        var now = LocalDateTime.now();
        Criteria endTime = Criteria.where("ActivityEnd").gte(now); //结束时间 大于等于
        Criteria startTime = Criteria.where("ActivityBegin").lte(now); //开始时间 小于【等于】
        where.andOperator(endTime, startTime);

        return mongoTemplate.findOne(new Query(where), IntegralDeductionRule.class);
    }


    public Pager<IntegralDeductionRuleDto> qryIntegralDeductionRulePage(IntegralDeductionRuleRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(req.getStatus() != null){
            criteria.and("Status").is(req.getStatus());
        }
        if(req.getRuleID() != null){
            criteria.and(DBConsts.ID).is(req.getRuleID());
        }
        if (StringUtils.isNotEmpty(req.getActivityName())) {
            criteria.and("ActivityName").regex(".*" + req.getActivityName() + ".*");
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, IntegralDeductionRuleDto.class, "CreateTime");
    }

    public List<IntegralDeductionRule> checkRuleShop(SaveIntegralDeductionRuleRequest request){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(request.getId()).and("IsDel").ne(true).and("Status").is(1);
        if (request.getActivityBegin() != null && request.getActivityEnd() != null) {
            Criteria endTime = Criteria.where("ActivityEnd").gte(request.getActivityBegin()); //结束时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("ActivityBegin").lte(request.getActivityEnd()); //开始时间 小于【等于】 搜索结束时间
            where.andOperator(endTime, startTime);
        }
        return mongoTemplate.find(new Query(where), IntegralDeductionRule.class);
    }

    /**
     * 撤销操作，更新统计值
     * @param id
     * @param refundAmount
     * @param refundType
     * @param isToday
     * @return
     */
    public boolean updateActivityRule(long id, Double refundAmount, Integer refundType, Boolean isToday) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();

        var dbRule = mongoTemplate.findOne(new Query(criteria), IntegralDeductionRule.class);
        if(dbRule != null){
            if (refundAmount != null) {
                BigDecimal reAmount = new BigDecimal(String.valueOf(refundAmount.doubleValue())).setScale(2,RoundingMode.HALF_UP);
                BigDecimal oAmount = new BigDecimal(String.valueOf(dbRule.getOrderTotalAmount())).setScale(2, RoundingMode.HALF_UP);

                BigDecimal oResult = oAmount.subtract(reAmount).setScale(2, RoundingMode.HALF_UP);
                update.set("OrderTotalAmount", oResult.doubleValue());//总金额
                //当日单
                if(isToday){
                    BigDecimal sAmount = new BigDecimal(String.valueOf(dbRule.getSingeTotalAmount())).setScale(2, RoundingMode.HALF_UP);
                    BigDecimal sResult = sAmount.subtract(reAmount).setScale(2, RoundingMode.HALF_UP);

                    update.set("SingeTotalAmount", sResult.doubleValue());//当日金额
                }
            }
        }


        //整单退- 退回笔数
        if (refundType != null && refundType == 2) {
            update.inc("OrderTotalCount", -1);//总笔数
            //当日单
            if(isToday){
                update.inc("SingeTotalCount", -1);//当日笔数
            }
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, IntegralDeductionRule.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新规则的统计信息 - 清零当日数据
     */
    public boolean updateRuleStatisticsData(long ruleId)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(ruleId);
        Update update = new Update();
        update.set("SingeTotalAmount", 0);
        update.set("SingeTotalCount", 0);

        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, IntegralDeductionRule.class);
        return updateResult.getModifiedCount() > 0;

    }

    //oa 下单 接口 扣减库存，还原库存
    public IntegralDeductionRule changeRuleStatisticsData(long ruleId, double amount, int count)
    {
        try {
            //查询主库
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());

            Criteria criteria = Criteria.where(DBConsts.ID).is(ruleId);
            Query query = new Query(criteria);
            Update update = new Update();

            update.inc("SingeTotalAmount", amount);
            update.inc("OrderTotalAmount", amount);
            update.inc("SingeTotalCount", count);
            update.inc("OrderTotalCount", count);
            update.set("LastOrderTime", LocalDateTime.now());
            FindAndModifyOptions options = FindAndModifyOptions.options()
                    .returnNew(true).upsert(false);
            return mongoTemplate.findAndModify(query,update,options,IntegralDeductionRule.class);

        }catch (Exception ex)
        {
            return null;
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }

    }



}
