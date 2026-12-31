package com.jd.mallcoo.custom.core.repository.mongo.xtd.employee;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.employee.EmployeeReceiveCouponRecord;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025-04-08
 */
@Repository
public class EmployeeReceiveCouponRecordRepository extends BaseIDRepository<EmployeeReceiveCouponRecord> {

    /**
     * 判断是否存在
     * @param mallId
     * @param workNumber
     * @return
     */
    public  boolean exists(long mallId,String  workNumber){
        try {
            var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("WorkNumber").is(workNumber)
                    .and("IsDel").is(false).and("IsSuccess").is(true);
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.exists(new Query(where),EmployeeReceiveCouponRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "操作频繁，请稍后再试");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }

    }

    /**
     * 更新注销相关时间
     * @return
     */
    public EmployeeReceiveCouponRecord updatePush(long id, Boolean isSuccess, String remarks) {
        Criteria where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(isSuccess!=null){
            update.set("IsSuccess", isSuccess);
        }
        if(!StringUtils.isEmpty(remarks)){
            update.set("Remarks", remarks);
        }
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update, options,EmployeeReceiveCouponRecord.class);
    }
}
