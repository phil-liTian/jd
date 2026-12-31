package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.pojo.keep.SendCouponSyncTask_Keep;
import com.jd.mallcoo.pojo.taskz.SendCouponSyncTask;
import com.jd.mallcoo.task.core.objmapping.CouponMapping;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Date;

/**
 * 发券后的券信息同步任务表仓储
 */
@Repository
public class SendCouponSyncTaskRepository extends CouponCenterBaseRepository<SendCouponSyncTask, String> {

    /**
     * 发券后的券信息同步 历史任务任务表仓储
     */
    @Autowired
    private SendCouponSyncTaskKeepRepository sendSyncKeepRepo;

    /**
     * 获取一批待执行的任务
     *
     * @param limit 批次数量
     * @return 待执行任务列表
     */
    public List<SendCouponSyncTask> getBatchWait(int limit) {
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
    public SendCouponSyncTask lock(String id) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id)
                .orOperator(
                        Criteria.where("IsLock").is(false),
                        Criteria.where("IsLock").is(true)
                                .and("UpdateTime").lte(LocalDateTime.now().minusSeconds(60))
                ));

        Update update = new Update()
                .set("IsLock", true)
                .inc("Count", 1)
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
     * 完成任务
     *
     * @param task 任务实体
     * @param isSuccess 任务是否执行成功（true：成功，false：失败）
     */
    public void finish(SendCouponSyncTask task, boolean isSuccess) {
        // 记录任务执行信息
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(task.getId()));

        Update update = new Update()
                .set("IsLock", task.getIsLock())
                .set("Request", task.getRequest())
                .set("Response", task.getResponse())
                .set("UpdateTime", task.getUpdateTime());

        super.updateOne(query, update);

        // 本次执行成功，则将任务删除，移入历史任务记录表中
        if (!isSuccess) {
            return;
        }

        // 将本条任务新增到 历史任务记录表中
        SendCouponSyncTask_Keep keep = CouponMapping.INSTANCE.mapSendCouponSyncTaskToKeep(task);

        sendSyncKeepRepo.insert(keep);

        // 删除本条任务
        super.deleteOne(task.getId());
    }
}