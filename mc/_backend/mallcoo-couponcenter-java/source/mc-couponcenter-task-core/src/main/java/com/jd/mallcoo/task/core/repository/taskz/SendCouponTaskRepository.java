package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.enums.taskz.SendCouponState;
import com.jd.mallcoo.pojo.taskz.SendCouponTask;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Date;

/**
 * 异步发券任务表 仓储
 */
@Repository
public class SendCouponTaskRepository extends CouponCenterBaseRepository<SendCouponTask, String> {

    /**
     * 获取一批待执行的任务
     *
     * @param limit 每批获取的数据量
     * @return 待执行任务列表
     */
    public List<SendCouponTask> getBatchWait(int limit) {
        Query query = new Query();
        query.addCriteria(Criteria.where("SendState").is(SendCouponState.Waiting_For_Send.getCode())
                .and("IsPressIn").is(false));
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
    public SendCouponTask lock(String id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id)
                .and("SendState").ne(SendCouponState.SendFinish.getCode())
                .orOperator(
                        Criteria.where("IsLock").is(false),
                        Criteria.where("IsLock").is(true)
                                .and("UpdateTime").lte(LocalDateTime.now().minusSeconds(60))
                ));

        Update update = new Update()
                .set("IsLock", true)
                .inc("Count", 1)
                .set("SendState", SendCouponState.Sending.getCode())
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

        return super.exist(query, ReadPreference.primaryPreferred());
    }

    /**
     * 任务执行结束
     *
     * @param task 任务实体
     */
    public void finish(SendCouponTask task) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(task.getId()));

        Update update = new Update()
                .set("IsLock", task.getIsLock())
                .set("SendState", task.getSendState())
                .set("SendStateMsg", task.getSendStateMsg())
                .set("SendSuccess", task.getSendSuccess())
                .set("UpdateTime", task.getUpdateTime());

        super.updateOne(query, update);
    }

    /**
     * 获取一批需要清理的历史异步发券任务
     *
     * @param limit 每批次获取数量
     * @return 历史异步发券任务列表
     */
    public List<SendCouponTask> getBatchHistory(int limit) {
        Query query = new Query();
        query.addCriteria(Criteria.where("SendState").is(SendCouponState.SendFinish.getCode())
                .and("UpdateTime").lt(LocalDateTime.now().minusDays(30)));
        query.limit(limit);

        return super.getList(query);
    }

    /**
     * 根据ID批量删除数据
     *
     * @param ids ID集合
     */
    public void deleteManyByIDs(List<String> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids));

        super.delete(query);
    }

    /**
     * 根据ID获取对应异步发券任务实体
     *
     * @param id 主键ID
     * @return 异步发券任务实体
     */
    public SendCouponTask getByID(String id) {
        return super.get(id);
    }
}