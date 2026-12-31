package com.jd.mallcoo.custom.core.repository.mongo.hj.lease;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrderTask;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;


@Repository
public class HJLeaseOrderTaskRepository extends BaseIDRepository<HJLeaseOrderTask> {

    /**
     * 新增数据
     */
    public void addTask(long mallId, String orderNo){
        HJLeaseOrderTask task = HJLeaseOrderTask.CreateEntity(HJLeaseOrderTask.class);
        task.setTaskStatus(3);
        task.setMallid(mallId);
        task.setOrderNo(orderNo);
        task.setCount(0);
        mongoTemplate.insert(task);
    }

    public void incCount (long mallID, long taskId){
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and(DBConsts.ID).is(taskId);
        Update update = new Update();
        update.inc("Count", 1);
        Query query = new Query(whereCriteria);
        mongoTemplate.updateFirst(query, update, HJLeaseOrderTask.class);
    }

    public void updateTaskStatus (long mallID, long taskId, int taskStatus){
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and(DBConsts.ID).is(taskId);
        Update update = new Update();
        update.set("TaskStatus", taskStatus);
        Query query = new Query(whereCriteria);
        mongoTemplate.updateFirst(query, update, HJLeaseOrderTask.class);
    }

}
