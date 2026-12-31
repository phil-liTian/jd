package com.jd.paas.custom.service.core.repository.mongo.point;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.point.IntegralDeductionGlobalConfig;
import com.jd.paas.custom.service.core.repository.mongo.GrandJoyBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class IntegralDeductionGlobalConfigRepository extends GrandJoyBaseRepository<IntegralDeductionGlobalConfig, Long> {
    /**
     * 获取项目的全局配置
     */
    public IntegralDeductionGlobalConfig getConfig(Long mallID) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(mallID);
        return get(new Query(criteria));
    }

}
