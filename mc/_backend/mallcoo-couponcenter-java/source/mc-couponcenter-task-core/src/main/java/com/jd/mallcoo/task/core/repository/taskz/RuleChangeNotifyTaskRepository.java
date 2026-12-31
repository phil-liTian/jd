package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.RuleChangeNotifyTask;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Date;

/**
 * 各渠道券模板变更通知任务表仓储
 */
@Repository
public class RuleChangeNotifyTaskRepository extends CouponCenterBaseRepository<RuleChangeNotifyTask, String> {

    /**
     * 获取一批待处理任务
     *
     * @param limit 批次数量
     * @param maxCount 任务最大执行次数
     * @return 待处理任务列表
     */
    public List<RuleChangeNotifyTask> getBatchWait(int limit, int maxCount) {
        Query query = new Query();
        query.addCriteria(Criteria.where("CreateTime").gte(LocalDateTime.now().minusDays(1))
                .and("TaskStatus").ne(2)
                .and("Count").lt(maxCount));
        
        query.with(Sort.by(Sort.Direction.ASC, "CreateTime"));
        query.limit(limit);
        
        return super.getList(query);
    }

    /**
     * 结束任务
     *
     * @param id 任务主键
     * @param taskStatus 任务执行状态
     * @param desc 任务执行描述
     */
    public void finish(String id, int taskStatus, String desc) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id));
        
        Update update = new Update()
                .inc("Count", 1)
                .set("TaskStatus", taskStatus)
                .set("Desc", desc)
                .set("UpdateTime", LocalDateTime.now());
        
        super.updateOne(query, update);
    }
}