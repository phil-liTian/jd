package com.jd.mallcoo.invoicecenter.service.core.mongo;

import com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig.BasicDataConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.lang.reflect.AnnotatedArrayType;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 14:57
 * @desc : 基础数据配置
 */
@Repository
public class BasicDataConfigRepository extends InvoicecenterBaseRepository<BasicDataConfig, Long> {
    public long getThirdMallId(int platform) {
       var criteria =  Criteria.where("dataType").is(2)
                .and("isDel").ne(true)
                .and("dataValue").is(platform);
        BasicDataConfig dataConfig = get(criteria);
        if(dataConfig == null)
            return 0l;
        return dataConfig.getTrdMallID();
    }
}
