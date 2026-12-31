package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.RecordIDTask;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 执行任务的当前的ID记录表 仓储
 */
@Repository
public class RecordIDTaskRepository extends CouponCenterBaseRepository<RecordIDTask, String> {

    /**
     * 获取所有的ID记录
     *
     * @return ID记录列表
     */
    public List<RecordIDTask> getAll() {
        Query query = new Query();
        return super.getList(query);
    }

    /**
     * 更新指定ID记录
     *
     * @param record ID记录实体
     */
    public void recordUpdate(RecordIDTask record) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(record.getId()));
        
        Update update = new Update()
                .set("DataID", record.getDataID())
                .set("UpdateTime", record.getUpdateTime());
        
        super.updateOne(query, update);
    }
}