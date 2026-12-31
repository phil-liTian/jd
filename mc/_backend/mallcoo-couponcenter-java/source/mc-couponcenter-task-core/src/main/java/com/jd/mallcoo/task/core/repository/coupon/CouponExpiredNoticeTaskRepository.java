package com.jd.mallcoo.task.core.repository.coupon;

import com.jd.mallcoo.pojo.taskz.CouponExpiredNoticeTask;
import com.jd.mallcoo.task.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 卡券 已过期通知任务表 - 仓储
 */
@Repository
public class CouponExpiredNoticeTaskRepository extends CouponExtBaseRepository<CouponExpiredNoticeTask, String> {

    /**
     * 批量添加数据
     *
     * @param taskList 任务列表
     */
    public void addBatch(List<CouponExpiredNoticeTask> taskList) {
        super.insertBatch(taskList);
    }
}