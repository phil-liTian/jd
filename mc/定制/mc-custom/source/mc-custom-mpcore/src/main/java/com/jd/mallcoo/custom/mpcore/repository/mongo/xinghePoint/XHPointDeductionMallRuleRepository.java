package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghePoint;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRuleDto;
import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.SaveIntegralDeductionRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xinghePoint.SavePointDeductionRuleRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.PointDeductionGroupCardRuleModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionMallRule;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.util.List;

@Repository
public class XHPointDeductionMallRuleRepository extends BaseRepository<XHPointDeductionMallRule> {
    /**
     * 根据mallId获取配置
     * @return
     */
    public XHPointDeductionMallRule getConfigById(long id,long mallID){
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallID).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), XHPointDeductionMallRule.class);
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

    public List<XHPointDeductionMallRule> checkRuleShop(SavePointDeductionRuleRequest request){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(request.getId()).and("IsDel").ne(true).and("Status").is(1);
//        if (request.getActivityBegin() != null && request.getActivityEnd() != null) {
//            Criteria endTime = Criteria.where("ActivityEnd").gte(request.getActivityBegin()); //结束时间 大于等于 搜索开始时间
//            Criteria startTime = Criteria.where("ActivityBegin").lte(request.getActivityEnd()); //开始时间 小于【等于】 搜索结束时间
//            where.andOperator(endTime, startTime);
//        }
        return mongoTemplate.find(new Query(where), XHPointDeductionMallRule.class);
    }

    /**
     * 撤销操作，更新统计值
     */
    public boolean updateActivityRule(long id, Double refundAmount, Integer refundType, Boolean isToday) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();

        var dbRule = mongoTemplate.findOne(new Query(criteria), XHPointDeductionMallRule.class);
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
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, XHPointDeductionMallRule.class);
        return updateResult.getModifiedCount() > 0;
    }


    public boolean updateMallRuleByGroup(List<Long> idList, List<PointDeductionGroupCardRuleModel> groupCardRuleModelList){

        // 构建查询条件，匹配包含特定 name 的文档
        Query query = new Query(Criteria.where(DBConsts.ID).in(idList));

        for (var groupCardRule : groupCardRuleModelList) {
            // 使用数组过滤器更新 aList 中的 age
            Update update = new Update().set("CardRules.$[elem].CashInRatio", groupCardRule.getCashInRatio())
                    .set("CardRules.$[elem].CardTitle", groupCardRule.getCardTitle())
                    .filterArray(Criteria.where("elem.CardLevel").is(groupCardRule.getCardLevel()));

            // 执行更新操作
            mongoTemplate.updateMulti(query, update, XHPointDeductionMallRule.class);
        }

        return true;
    }

}
