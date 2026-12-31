package com.jd.mallcoo.invoicecenter.api.core.repository.mongo;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.invoicecenter.pojo.mongo.AutoIncremented;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceConfig;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.ReactiveUpdateOperation;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.text.MessageFormat;
import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 14:57
 * @desc : 开票业务配置
 */
@Repository
public class AutoIncrementedRepository extends InvoicecenterBaseRepository<AutoIncremented, String> {
    public String getTradeSerialNo(long mallID, String collection, String field) {
        var criteria = Criteria.where("CollectionName").is(collection)
                .and("FieldName").is(field);
        Update update = new Update();
        update.inc("IncrementID", 1);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        var autoIncremented = mongoTemplate.findAndModify(new Query(criteria), update, options, AutoIncremented.class);
        if (autoIncremented == null) {
            long def = 10000001;
            autoIncremented = new AutoIncremented();
            autoIncremented.setCollectionName(collection);
            autoIncremented.setFieldName(field);
            autoIncremented.setIncrementID(def);
            save(autoIncremented);
        }

        var now = LocalDateTimeUtil.format(LocalDateTime.now(), "yyyyMMdd");
        int formattedDate = Integer.parseInt(now); // 将字符串转换为整数
        var hexDate = Integer.toHexString(formattedDate).toUpperCase(); // 将整数转换为十六进制字符串

        return String.format("%s%s%s%s","inv",
                hexDate,
                mallID,
                autoIncremented.getIncrementID());
    }
}
