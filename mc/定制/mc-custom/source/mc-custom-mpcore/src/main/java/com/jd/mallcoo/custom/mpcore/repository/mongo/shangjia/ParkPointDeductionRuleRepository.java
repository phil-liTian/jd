package com.jd.mallcoo.custom.mpcore.repository.mongo.shangjia;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.ParkPointDeductionRuleListReq;
import com.jd.mallcoo.custom.mp.contract.response.shangjia.ParkPointDeductionRuleModelRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.ParkPointDeductionRule;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class ParkPointDeductionRuleRepository extends BaseRepository<ParkPointDeductionRule> {

    @Autowired
    protected MongoTemplate mongoTemplate;

    public Pager<ParkPointDeductionRuleModelRes> qryPointDeductionRulePage(ParkPointDeductionRuleListReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(StringUtils.isNotEmpty(req.getRuleNo())){
            criteria.and("RuleNo").is(req.getRuleNo());
        }
        if(req.getRuleStatus() != null){
            criteria.and("RuleStatus").is(req.getRuleStatus());
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ParkPointDeductionRuleModelRes.class);
    }

    public List<ParkPointDeductionRule> qryPointDeductionRuleList(long mallID, int ruleStatus, int cardLevel) {
        Criteria criteria = Criteria.where("MallID").is(mallID).and("RuleStatus").is(ruleStatus).and("CardLevel").is(cardLevel);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.find(query, ParkPointDeductionRule.class);
    }
}
