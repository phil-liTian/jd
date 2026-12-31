package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.CouponUserComplementTask;
import com.jd.mallcoo.task.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券用户信息补全任务表仓储
 */
@Repository
public class CouponUserComplementTaskRepository extends CouponExtBaseRepository<CouponUserComplementTask, Long> {

    /**
     * 获取需要处理的任务
     *
     * @param id 当前批次的最大ID
     * @param limit 每页获取条数
     * @return 需要处理的任务列表
     */
    public List<CouponUserComplementTask> getPending(long id, int limit) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").gt(id));
        query.limit(limit);
        
        return super.getList(query);
    }

    /**
     * 完成指定的批量任务
     *
     * @param ids 任务主键集合
     */
    public void finish(List<Long> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids));
        
        super.delete(query);
    }
}