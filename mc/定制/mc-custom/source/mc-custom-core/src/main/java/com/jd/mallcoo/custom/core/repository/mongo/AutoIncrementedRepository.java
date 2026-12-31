package com.jd.mallcoo.custom.core.repository.mongo;

import java.text.DecimalFormat;
import java.time.LocalDateTime;

import com.jd.mallcoo.custom.pojo.mongo.base.AutoIncremented;

import com.jd.mallcoo.custom.pojo.mongo.base.AutoIncrementedString;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.mongodb.core.query.UpdateDefinition;
import org.springframework.stereotype.Repository;

/**
 * 自动生成自增ID仓储类
 * @author yeshuaihui
 */
@Repository
public class AutoIncrementedRepository extends BaseRepository<AutoIncremented> {

    private AutoIncremented getAutoIncremented(long mallid, String collectionName, String fieldName) {
        return getAutoIncremented(mallid, collectionName, fieldName, 10000L);
    }

    private AutoIncremented getAutoIncremented(long mallid, String collectionName, String fieldName, Long initVal) {
        AutoIncremented autoIncremented = null;
        Criteria criteria = Criteria.where("MallID").is(mallid);
        criteria.and("CollectionName").is(collectionName);
        criteria.and("FieldName").is(fieldName);
        var queryAutoIncremented = queryOne(criteria);
        if (queryAutoIncremented == null) {
            queryAutoIncremented = AutoIncremented.CreateEntity(AutoIncremented.class);
            queryAutoIncremented.setMallid(mallid);
            queryAutoIncremented.setCollectionName(collectionName);
            queryAutoIncremented.setFieldName(fieldName);
            queryAutoIncremented.setIncrementID(initVal);
            saveEntity(queryAutoIncremented);
            autoIncremented = queryAutoIncremented;

//            Update save = new Update();
//            save.set("MallID", mallid);
//            save.set("CollectionName", collectionName);
//            save.set("FieldName", fieldName);
//            save.set("IncrementID", initVal);
//            save.set("CreateTime", LocalDateTime.now());
//            save.set("UpdateTime", LocalDateTime.now());
//            FindAndModifyOptions options = new FindAndModifyOptions();
//            options.upsert(true);
//            options.returnNew(true);
//            autoIncremented = mongoTemplate.findAndModify(new Query(criteria), save, options, AutoIncremented.class);
        } else {
//            autoIncremented = AutoIncremented.CreateEntity(AutoIncremented.class);
//            autoIncremented.setId(queryAutoIncremented.getId());
//            autoIncremented.setIncrementID(queryAutoIncremented.getIncrementID() + 1);
//            saveEntity(autoIncremented);
            Update update = new Update();
            update.inc("IncrementID", 1);
            FindAndModifyOptions options = new FindAndModifyOptions();
            options.returnNew(true);
            autoIncremented = mongoTemplate.findAndModify(new Query(criteria), update, options, AutoIncremented.class);
        }
        return autoIncremented;
    }

    /**
     * 获取下一个ID
     * @param mallid
     * @param collectionName
     * @param fieldName
     * @return
     */

    public Long getNextId(long mallid, String collectionName, String fieldName) {
        var autoIncremented = getAutoIncremented(mallid, collectionName, fieldName);
        return autoIncremented.getIncrementID();
    }

    public Long getNextId(long mallid, String collectionName, String fieldName, Long initVal) {
        var autoIncremented = getAutoIncremented(mallid, collectionName, fieldName, initVal);
        return autoIncremented.getIncrementID();
    }

    public String getNextId(long mallid, String collectionName, String fieldName, String formatter) {
        return new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName));
    }

    public String getNextId(long mallid, String collectionName, String fieldName, Long initVal, String formatter) {
        return new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName, initVal));
    }

    public String getNextCode(String prefix, long mallid, String collectionName, String fieldName, String formatter) {
        return prefix + new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName));
    }

    public String getNextCodeUseMallId(String prefix, long mallid, String collectionName, String fieldName, String formatter) {
        return prefix + mallid + new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName));
    }

    public String getNextCode(String prefix, long mallid, String collectionName, String fieldName, Long initVal, String formatter) {
        return prefix + new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName, initVal));
    }
}
