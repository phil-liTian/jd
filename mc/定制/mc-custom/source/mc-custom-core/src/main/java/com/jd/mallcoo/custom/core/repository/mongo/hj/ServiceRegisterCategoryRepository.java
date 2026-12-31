package com.jd.mallcoo.custom.core.repository.mongo.hj;

import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ServiceRegisterCategory;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-20
 */
@Repository
public class ServiceRegisterCategoryRepository  extends BaseStringRepository<ServiceRegisterCategory> {

    /**
     * 保存分类
     * @param category
     * @return
     */
    public  ServiceRegisterCategory save(ServiceRegisterCategory category){
          return mongoTemplate.insert(category);
    }

    /**
     * 获取分类
     * @return
     */
    public List<ServiceRegisterCategory> getServiceRegisterCategoryList(long configId){
        var where = Criteria.where("ConfigId")
                .is(configId).and(DBConsts.IS_DEL).ne(true);
        return mongoTemplate.find(new Query(where), ServiceRegisterCategory.class);
    }
}
