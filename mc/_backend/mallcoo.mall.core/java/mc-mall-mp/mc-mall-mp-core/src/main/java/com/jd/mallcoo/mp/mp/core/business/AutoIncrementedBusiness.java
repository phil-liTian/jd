package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.AutoIncrementedRepo;
import com.jd.mallcoo.mp.pojo.entity.AutoIncremented;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

/**
 * 自增ID业务类
 * 对应C# AutoIncrementedBusiness
 */
@Service
public class AutoIncrementedBusiness {

    @Autowired
    private AutoIncrementedRepo autoIncrementedRepo;

    /**
     * 获取自增的值
     *
     * @param collection 集合名称
     * @param field      字段名称
     * @param value      增加值
     * @param def        起始值
     * @return 自增后的值
     */
    public Long getIncValue(String collection, String field, Long value, Long def) {
        if (value == null) {
            value = 1L;
        }
        if (def == null) {
            def = 10000001L;
        }

        Query query = new Query();
        query.addCriteria(Criteria.where("FieldName").is(field));
        query.addCriteria(Criteria.where("CollectionName").is(collection));

        Update update = new Update().inc("IncrementID", value);
        AutoIncremented model = autoIncrementedRepo.getMongoTemplate().findAndModify(query, update, AutoIncremented.class);

        if (model == null) {
            AutoIncremented item = new AutoIncremented(collection, field, def);
            autoIncrementedRepo.insert(item);
            return item.getIncrementID();
        }
        return model.getIncrementID();
    }

    /**
     * 获取自增的值（使用默认值）
     *
     * @param collection 集合名称
     * @param field      字段名称
     * @return 自增后的值
     */
    public Long getIncValue(String collection, String field) {
        return getIncValue(collection, field, 1L, 10000001L);
    }
}