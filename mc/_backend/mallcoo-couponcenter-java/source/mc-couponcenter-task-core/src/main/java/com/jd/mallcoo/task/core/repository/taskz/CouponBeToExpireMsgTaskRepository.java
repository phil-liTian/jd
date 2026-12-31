package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.CouponBeToExpireMsgTask;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Date;

/**
 * 券过期消息通知任务表仓储
 */
@Repository
public class CouponBeToExpireMsgTaskRepository extends CouponCenterBaseRepository<CouponBeToExpireMsgTask, String> {

    /**
     * 新增一批任务数据
     *
     * @param entityList 任务实体集合
     */
    public void addBatch(List<CouponBeToExpireMsgTask> entityList) {
        super.insertBatch(entityList);
    }

    /**
     * 获取一批待处理任务
     *
     * @param limit 批次数量
     * @return 待处理任务列表
     */
    public List<CouponBeToExpireMsgTask> getWaitList(int limit) {
        Query query = new Query();
        query.addCriteria(Criteria.where("IsSuccess").is(false)
                .and("CreateTime").gte(LocalDateTime.now().minusDays(2)));
        query.limit(limit);
        
        return super.getList(query);
    }

    /**
     * 结束任务
     *
     * @param id ID
     * @param desc 描述
     */
    public void finish(String id, String desc) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id));
        
        Update update = new Update()
                .set("IsSuccess", true)
                .set("Desc", desc)
                .set("UpdateTime", LocalDateTime.now());
        
        super.updateOne(query, update);
    }
}