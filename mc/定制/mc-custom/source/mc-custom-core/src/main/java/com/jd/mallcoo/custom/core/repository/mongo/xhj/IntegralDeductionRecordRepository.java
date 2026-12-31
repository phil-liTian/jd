package com.jd.mallcoo.custom.core.repository.mongo.xhj;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xhj.IntegralDeductionRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class IntegralDeductionRecordRepository extends BaseRepository<IntegralDeductionRecord> {
    /**
     * 根据Id获取记录
     * @return
     */
    public IntegralDeductionRecord getRecordByID(long id){
        var where = Criteria.where(DBConsts.ID).is(id).and("IsDel").ne(true);
        return mongoTemplate.findOne(new Query(where), IntegralDeductionRecord.class);
    }


}
