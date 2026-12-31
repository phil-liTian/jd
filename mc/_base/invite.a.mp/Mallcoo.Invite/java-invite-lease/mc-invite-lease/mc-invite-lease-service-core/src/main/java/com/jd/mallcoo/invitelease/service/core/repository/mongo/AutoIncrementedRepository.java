package com.jd.mallcoo.invitelease.service.core.repository.mongo;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.invitelease.pojo.mongo.base.AutoIncremented;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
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
public class AutoIncrementedRepository extends BaseStringRepository<AutoIncremented> {

    private AutoIncremented getAutoIncremented(long mallId, String collectionName, String fieldName) {
        return getAutoIncremented(mallId, collectionName, fieldName, 10000L);
    }

    private AutoIncremented getAutoIncremented(long mallId, String collectionName, String fieldName, Long initVal) {
        try {
            Thread.sleep(100);
        } catch (InterruptedException e) {
            throw new RuntimeException(e);
        }
        AutoIncremented autoIncremented = null;
        Criteria criteria = Criteria.where("MallID").is(mallId);
        criteria.and("CollectionName").is(collectionName);
        criteria.and("FieldName").is(fieldName);
        var queryAutoIncremented = queryOne(criteria);
        if (queryAutoIncremented == null) {
            queryAutoIncremented = new AutoIncremented();
            queryAutoIncremented.setMallId(mallId);
            queryAutoIncremented.setCollectionName(collectionName);
            queryAutoIncremented.setFieldName(fieldName);
            queryAutoIncremented.setIncrementID(initVal);
            saveEntity(queryAutoIncremented);
            autoIncremented = queryAutoIncremented;
        } else {
            Query q = new Query(Criteria.where(DBConsts.ID).is(queryAutoIncremented.getId()));
            Update update = new Update();
            update.inc("IncrementID", 1);
            var result = this.getMongoTemplate().updateFirst(q, update, queryAutoIncremented.getClass());
            queryAutoIncremented.setIncrementID(queryAutoIncremented.getIncrementID() + 1);
            autoIncremented=queryAutoIncremented;
        }
        return autoIncremented;
    }

    /**
     * 获取下一个ID
     *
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
        if (!StrUtil.isEmpty(formatter)) {
            return new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName));
        }
        return getNextId(mallid, collectionName, fieldName).toString();

    }

    public String getNextId(long mallid, String collectionName, String fieldName, Long initVal, String formatter) {
        if (!StrUtil.isEmpty(formatter)) {
            return new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName, initVal));
        }
        return getNextId(mallid, collectionName, fieldName, initVal).toString();

    }

    public String getNextCode(String prefix, long mallid, String collectionName, String fieldName, String formatter) {
        if (!StrUtil.isEmpty(formatter)) {
            return prefix + new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName));
        }
        return prefix + getNextId(mallid, collectionName, fieldName);

    }

    public String getNextCode(String prefix, long mallid, String collectionName, String fieldName, Long initVal, String formatter) {
        if (!StrUtil.isEmpty(formatter)) {
            return prefix + new DecimalFormat(formatter).format(getNextId(mallid, collectionName, fieldName, initVal));
        }
        return prefix + getNextId(mallid, collectionName, fieldName, initVal);

    }
}