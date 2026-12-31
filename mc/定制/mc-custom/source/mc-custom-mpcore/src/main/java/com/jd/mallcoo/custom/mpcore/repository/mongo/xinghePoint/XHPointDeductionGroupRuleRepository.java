package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghePoint;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xhj.IntegralDeductionRuleDto;
import com.jd.mallcoo.custom.mp.contract.request.xhj.IntegralDeductionRuleRequest;
import com.jd.mallcoo.custom.mp.contract.request.xhj.SaveIntegralDeductionRuleRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionGroupRule;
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
public class XHPointDeductionGroupRuleRepository extends BaseRepository<XHPointDeductionGroupRule> {
    /**
     * 根据groupId获取配置
     */
    public XHPointDeductionGroupRule getConfigByGroupId(long groupID){
        var where = Criteria.where("GroupID").is(groupID).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), XHPointDeductionGroupRule.class);
    }


}
