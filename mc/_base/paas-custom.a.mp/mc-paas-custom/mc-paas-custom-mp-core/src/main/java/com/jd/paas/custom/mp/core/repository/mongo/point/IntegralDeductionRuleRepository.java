package com.jd.paas.custom.mp.core.repository.mongo.point;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionRule;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import com.jd.paas.custom.mp.contract.request.point.*;
import com.jd.paas.custom.mp.contract.response.dto.point.*;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class IntegralDeductionRuleRepository extends GrandJoyBaseRepository<IntegralDeductionRule, Long> {
    /**
     * 根据mallId获取配置
     * @return
     */
    public IntegralDeductionRule getConfigById(long id,long mallID){
        var where = Criteria.where(DBConst.ID).is(id).and(DBConst.MAll_ID).is(mallID).and("IsDel").ne(true);
        return get(new Query(where));
    }

    public List<IntegralDeductionRule> getConfig(long mallId, long shopId, int cardLevel){
        var where = Criteria.where(DBConst.MAll_ID).is(mallId).and("IsDel").ne(true).and("Status").is(1)
                .and("Shops").elemMatch(Criteria.where("ShopId").is(shopId));
//                .and("CardRules").elemMatch(Criteria.where("CardLevel").is(cardLevel));//活动 上架状态
        //处于 活动有效期
        var now = LocalDateTime.now();
        Criteria endTime = Criteria.where("ActivityEnd").gte(now); //结束时间 大于等于
        Criteria startTime = Criteria.where("ActivityBegin").lte(now); //开始时间 小于【等于】
        where.andOperator(endTime, startTime);

        return getList(new Query(where));
    }

    public IntegralDeductionRule getConfigByShopIDAndCardLevel(long mallId, long shopId, int cardLevel){
        var where = Criteria.where(DBConst.MAll_ID).is(mallId).and("IsDel").ne(true).and("Status").is(1)
                .and("Shops").elemMatch(Criteria.where("ShopId").is(shopId))
                .and("CardRules").elemMatch(Criteria.where("CardLevel").is(cardLevel).and("HasSelect").is(true));//活动 上架状态
        //处于 活动有效期
        var now = LocalDateTime.now();
        Criteria endTime = Criteria.where("ActivityEnd").gte(now); //结束时间 大于等于
        Criteria startTime = Criteria.where("ActivityBegin").lte(now); //开始时间 小于【等于】
        where.andOperator(endTime, startTime);

        return get(new Query(where));
    }


    public Pager<IntegralDeductionRuleDto> qryIntegralDeductionRulePage(IntegralDeductionRuleRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(req.getStatus() != null){
            criteria.and("Status").is(req.getStatus());
        }
        if(req.getRuleID() != null){
            criteria.and(DBConst.ID).is(req.getRuleID());
        }
        if (StringUtils.isNotEmpty(req.getActivityName())) {
            criteria.and("ActivityName").regex(".*" + req.getActivityName() + ".*");
        }
        BasePageRequest pageRequest = new BasePageRequest();
        pageRequest.setPageSize(req.getPageSize());
        pageRequest.setPageIndex(req.getPageIndex());
        return getPageList(criteria, pageRequest, "CreateTime", Sort.Direction.DESC, IntegralDeductionRuleDto.class,null);

    }

    public List<IntegralDeductionRule> checkRuleShop(SaveIntegralDeductionRuleRequest request){
        Criteria where = Criteria.where(DBConst.MAll_ID).is(request.getMallID()).and(DBConst.ID).ne(request.getId()).and("IsDel").ne(true).and("Status").is(1);
        if (request.getActivityBegin() != null && request.getActivityEnd() != null) {
            Criteria endTime = Criteria.where("ActivityEnd").gte(request.getActivityBegin()); //结束时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("ActivityBegin").lte(request.getActivityEnd()); //开始时间 小于【等于】 搜索结束时间
            where.andOperator(endTime, startTime);
        }
        return getList(new Query(where));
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
        Criteria criteria = Criteria.where(DBConst.ID).is(id);
        Update update = new Update();

        var dbRule = get(new Query(criteria));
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
        var updateResult = updateOne(new Query(criteria), update);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新规则的统计信息 - 清零当日数据
     */
    public boolean updateRuleStatisticsData(long ruleId)
    {
        Criteria criteria = Criteria.where(DBConst.ID).is(ruleId);
        Update update = new Update();
        update.set("SingeTotalAmount", 0);
        update.set("SingeTotalCount", 0);

        var updateResult = updateOne(new Query(criteria), update);
        return updateResult.getModifiedCount() > 0;

    }



}
