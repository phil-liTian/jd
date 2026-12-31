package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.HttpTimeOutRetryTask;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 券中心调用券渠道接口超时重试任务 仓储
 */
@Repository
public class HttpTimeOutRetryTaskRepository extends CouponCenterBaseRepository<HttpTimeOutRetryTask, String> {

    /**
     * 获取一条待执行的任务
     *
     * @param maxCount 最大重试次数
     * @return 待执行的任务
     */
    public HttpTimeOutRetryTask getWait(int maxCount) {
        Query query = new Query();
        query.addCriteria(Criteria.where("Count").lt(maxCount)
                .and("Finished").is(false)
                .orOperator(
                        Criteria.where("Locked").is(false),
                        Criteria.where("Locked").is(true)
                                .and("UpdateTime").lte(LocalDateTime.now().plusMinutes((4)))
                ));
        
        Update update = new Update()
                .set("Locked", true)
                .inc("Count", 1)
                .set("UpdateTime", LocalDateTime.now());
        
        return super.findOneAndUpdate(query, update);
    }

    /**
     * 本次任务执行结束
     *
     * @param task 任务
     */
    public void finish(HttpTimeOutRetryTask task) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(task.getId()));
        
        Update update = new Update()
                .set("Locked", false)
                .set("Finished", task.getFinished())
                .set("Response", task.getResponse())
                .set("UpdateTime", LocalDateTime.now());
        
        super.updateOne(query, update);
    }
}