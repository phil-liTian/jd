package com.jd.paas.custom.service.core.repository.mongo;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.AutoIncremented;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.text.DecimalFormat;

/**
 * @author : penghaiqing3
 * @date : 2024/12/4 14:28
 * @desc : 文件描述
 */
@Repository
public class AutoIncrementedRepository extends GrandJoyBaseRepository<AutoIncremented, String> {

    public String getNextCode(String prex,String collectionName, String fieldName, String formatter) {
        Criteria criteria = Criteria.where(DBConst.ID).is(collectionName+"_"+fieldName);
        Update update = new Update();
        update.inc("incrementID", 1);
        AutoIncremented autoIncremented = this.findOneAndUpdate(new Query(criteria),
                update, true);
        return prex + new DecimalFormat(formatter).format(autoIncremented.getIncrementID());
    }
}
