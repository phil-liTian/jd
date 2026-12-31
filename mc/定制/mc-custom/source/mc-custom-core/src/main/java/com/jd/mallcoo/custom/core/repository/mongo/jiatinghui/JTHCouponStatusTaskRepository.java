package com.jd.mallcoo.custom.core.repository.mongo.jiatinghui;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseDeductionRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui.JTHCouponStatusTask;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class JTHCouponStatusTaskRepository extends BaseIDRepository<JTHCouponStatusTask> {

    public void updateTaskStatus(List<Long> taskIDList){
        Criteria criteria = Criteria.where(DBConsts.ID).in(taskIDList);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("TaskStatus", 1);
        update.inc("Count", 1);
        update.set("ExpireTime", LocalDateTime.now().plusSeconds(10));

//        FindAndModifyOptions options = FindAndModifyOptions.options()
//                .returnNew(true).upsert(false);
       mongoTemplate.updateMulti(query,update, JTHCouponStatusTask.class);
    }

    /**
     * 成功后，可以直接删除
     */
    public void successTask(long id)
    {
        Criteria criteria = Criteria.where("_id").is(id);
        Query query = new Query(criteria);

        mongoTemplate.remove(query, JTHCouponStatusTask.class);
    }

}
