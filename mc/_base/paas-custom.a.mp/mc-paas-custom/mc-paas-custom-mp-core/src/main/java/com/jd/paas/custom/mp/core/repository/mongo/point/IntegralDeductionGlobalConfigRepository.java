package com.jd.paas.custom.mp.core.repository.mongo.point;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionGlobalConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class IntegralDeductionGlobalConfigRepository extends GrandJoyBaseRepository<IntegralDeductionGlobalConfig, Long> {
    /**
     * 根据mallId获取配置
     * @return
     */
    public IntegralDeductionGlobalConfig getConfig(long mallID){
        var where = Criteria.where(DBConst.MAll_ID).is(mallID).and("IsDel").ne(true);
        return get(new Query(where));
    }


}
