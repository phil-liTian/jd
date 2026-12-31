package com.jd.mallcoo.custom.core.repository.mongo.xinghePoint;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghePoint.XHPointDeductionGroupRule;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class XHPointDeductionGroupRuleRepository extends BaseRepository<XHPointDeductionGroupRule> {
    /**
     * 根据groupId获取配置
     */
    public XHPointDeductionGroupRule getConfigById(long id,long groupID){
        var where = Criteria.where(DBConsts.ID).is(id).and("GroupID").is(groupID).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), XHPointDeductionGroupRule.class);
    }


}
