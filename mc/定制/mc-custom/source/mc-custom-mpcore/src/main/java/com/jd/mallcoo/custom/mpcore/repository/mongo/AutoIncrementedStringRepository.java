package com.jd.mallcoo.custom.mpcore.repository.mongo;

import com.jd.mallcoo.custom.pojo.mongo.base.AutoIncrementedString;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.text.DecimalFormat;

/**
 * 自动生成自增ID仓储类
 * @author yeshuaihui
 */
@Repository
public class AutoIncrementedStringRepository extends BaseStringRepository<AutoIncrementedString> {

    private AutoIncrementedString getAutoIncremented(long mallid, String collectionName, String fieldName) {
        return getAutoIncremented(mallid, collectionName, fieldName, 10000L);
    }

    private AutoIncrementedString getAutoIncremented(long mallid, String collectionName, String fieldName, Long initVal) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(collectionName+"_"+fieldName+"_"+mallid);
        Update update = new Update();
        update.set("MallID", mallid);
        update.set("CollectionName", collectionName);
        update.set("FieldName", fieldName);
        update.inc("IncrementID", 1);

        FindAndModifyOptions options = new FindAndModifyOptions();
        options.upsert(true);
        options.returnNew(true);

        AutoIncrementedString autoIncremented = mongoTemplate.findAndModify(new Query(criteria), update, options, AutoIncrementedString.class);
        autoIncremented.setIncrementID(autoIncremented.getIncrementID() + initVal);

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

    public String getNextCode(String prefix, long mallid, String collectionName, String fieldName, Long initVal, String formatter) {
        return prefix + new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName, initVal));
    }
}
