package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.CouponUseStateNotifyTask;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券状态变更通知任务 - 仓储
 */
@Repository
public class CouponUseStateNotifyTaskRepository extends CouponExtBaseRepository<CouponUseStateNotifyTask, String> {

    /**
     * 批量新增
     *
     * @param couponUseStateNotifyTasks 券状态变更通知任务实体集合
     */
    public void addBatch(List<CouponUseStateNotifyTask> couponUseStateNotifyTasks) {
        insertBatch(couponUseStateNotifyTasks);
    }
}
