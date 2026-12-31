package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.AutoIncremented;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 自增管理 Repository (MP 管理后台)
 * 原 C#: AutoIncrementedRepo
 * 继承: MallSPBaseRepository_Mongo<AutoIncremented, string>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * CollectionName, FieldName, IncrementID, ShopID, MallID
 */
@Repository
public class AutoIncrementedRepo extends SPMallBaseRepository<AutoIncremented, String> {

    /**
     * 获取到自增的值
     * @param mallID 商场ID
     * @param collection 表名
     * @param field 字段值
     * @param value 增加值
     * @param def 起始值
     * @return 自增值
     */
    public Long getIncValue(Long mallID, String collection, String field, int value, Long def) {
        Query query = new Query();
        query.addCriteria(Criteria.where("FieldName").is(field));
        query.addCriteria(Criteria.where("CollectionName").is(collection));
        query.addCriteria(Criteria.where("MallID").is(mallID));
        
        Update update = new Update().inc("IncrementID", value);
        AutoIncremented model = getMongoTemplate().findAndModify(query, update, AutoIncremented.class);
        
        Long code = 0L;
        if (model == null) {
            AutoIncremented item = new AutoIncremented(collection, field, def);
            item.setMallID(mallID);
            getMongoTemplate().insert(item);
            return item.getIncrementID();
        }
        
        // 若业态最大Code 和AutoIncremented 不一致时, 纠正 AutoIncremented数据
        if (!def.equals(model.getIncrementID())) {
            if (def > model.getIncrementID()) {
                code = def;
            } else {
                code = model.getIncrementID();
            }
            
            Update updateCode = new Update().set("IncrementID", code);
            getMongoTemplate().findAndModify(query, updateCode, AutoIncremented.class);
        } else {
            code = model.getIncrementID();
        }
        
        return code;
    }
}
