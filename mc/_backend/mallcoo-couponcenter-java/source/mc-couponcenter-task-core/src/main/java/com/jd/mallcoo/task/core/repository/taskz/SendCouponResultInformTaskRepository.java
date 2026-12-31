package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.SendCouponResultInformTask;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Date;

/**
 * 异步发券结果通知任务表 仓储
 */
@Repository
public class SendCouponResultInformTaskRepository extends CouponCenterBaseRepository<SendCouponResultInformTask, String> {

    /**
     * 获取一批待执行的任务
     *
     * @param limit 每批获取的数据量
     * @return 待执行任务列表
     */
    public List<SendCouponResultInformTask> getBatchWait(int limit) {
        Query query = new Query();
        query.addCriteria(Criteria.where("IsPressIn").is(false));
        query.limit(limit);
        
        return super.getList(query);
    }

    /**
     * 标记已压入队列任务
     *
     * @param ids ID集合
     */
    public void pressIn(List<String> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids));
        
        Update update = new Update()
                .set("IsPressIn", true)
                .set("UpdateTime", LocalDateTime.now());
        
        super.updateMany(query, update);
    }

    /**
     * 获取一个待执行任务并锁定
     *
     * @param id 任务ID
     * @return 待执行的任务
     */
    public SendCouponResultInformTask lock(String id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id)
                .orOperator(
                        Criteria.where("IsLock").is(false),
                        Criteria.where("IsLock").is(true)
                                .and("UpdateTime").lte(LocalDateTime.now().minusSeconds(60))
                ));
        
        Update update = new Update()
                .set("IsLock", true)
                .set("UpdateTime", LocalDateTime.now());
        
        return super.findOneAndUpdate(query, update);
    }

    /**
     * 根据ID验证对应任务是否还存在
     *
     * @param id 主键ID
     * @return 是否存在
     */
    public boolean existsByID(String id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id));
        
        return super.exist(query);
    }

    /**
     * 任务执行成功
     *
     * @param id 主键ID
     */
    public void success(String id) {
        super.deleteOne(id);
    }

    /**
     * 任务执行失败
     *
     * @param id 主键ID
     */
    public void fail(String id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id));
        
        Update update = new Update()
                .set("IsLock", false)
                .set("UpdateTime", LocalDateTime.now());
        
        super.updateOne(query, update);
    }

    /**
     * 新增
     *
     * @param task 任务
     */
    public void add(SendCouponResultInformTask task) {
        super.insert(task);
    }
}