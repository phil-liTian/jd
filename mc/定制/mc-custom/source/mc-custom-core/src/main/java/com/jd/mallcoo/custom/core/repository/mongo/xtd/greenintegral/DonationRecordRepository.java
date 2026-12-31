package com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.DonationRecord;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-16
 */
@Repository
public class DonationRecordRepository extends BaseIDRepository<DonationRecord> {
    /**
     * 更新状态
     * @param id
     * @param status
     * @return
     */
    public DonationRecord updateStatus(long id, Integer status, String remarks){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status",status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set("Remarks",remarks);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, DonationRecord.class);
    }
}
