package com.jd.mallcoo.custom.core.repository.mongo.jiatinghui;


import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui.JTHCouponMappingConfig;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class JTHCouponMappingConfigRepository extends BaseRepository<JTHCouponMappingConfig> {
    /**
     * 根据mallId获取配置
     * @return
     */
    public JTHCouponMappingConfig getConfigById(long id,long mallID){
        var where = Criteria.where(DBConsts.ID).is(id).and(DBConsts.MAll_ID).is(mallID).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), JTHCouponMappingConfig.class);
    }


    public List<JTHCouponMappingConfig> checkCouponConfig(JTHCouponMappingConfig request){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallid()).and(DBConsts.ID).ne(request.getId())
                .and("IsDel").ne(true).and("Status").is(1);
        where.orOperator(Criteria.where("RuleID").is(request.getRuleID()), Criteria.where("RefRuleID").is(request.getRefRuleID()));
        return mongoTemplate.find(new Query(where), JTHCouponMappingConfig.class);
    }



}
