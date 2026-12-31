package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportTask;
import com.jd.mallcoo.cardvoucher.enums.Task.TaskStatusEnum;
import com.jd.mallcoo.cardvoucher.mp.repository.base.MPExtCardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.CouponCodeExportTaskMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

/**
 * 券码导出任务仓储（MySQL / MyBatis-Plus）
 * 数据库: Coupon_Ext.CouponCodeExportTask
 */
@Repository
public class CouponCodeExportTaskRepository extends MPExtCardVoucherBaseRepository<CouponCodeExportTask, Long> {

    @Autowired
    private CouponCodeExportTaskMapper couponCodeExportTaskMapper;

    /**
     * 新增任务，插入后回填自增主键到 task.id
     *
     * @param task 券码导出任务实体
     */
    public void add(CouponCodeExportTask task) {
        insert(task);
    }

    /**
     * 是否存在同一 RuleID 的在途任务（Wait 或 Handling）。
     *
     * @param ruleID 券模板ID
     * @return 存在返回 true
     */
    public boolean existsInFlightByRuleID(long ruleID) {
        return count(buildInFlightWhere(ruleID)) > 0;
    }

    /**
     * 在途任务查询条件：RuleID 相等且 TaskStatus IN (Wait, Handling)。
     * 提取为独立方法以便无数据库单测断言 SQL 片段。
     */
    QueryWrapper<CouponCodeExportTask> buildInFlightWhere(long ruleID) {
        QueryWrapper<CouponCodeExportTask> qw = new QueryWrapper<>();
        qw.eq("RuleID", ruleID)
                .in("TaskStatus",
                        TaskStatusEnum.Wait.getCode(),
                        TaskStatusEnum.Handling.getCode());
        return qw;
    }

    /**
     * 按关联的 UserExportTaskID 反查券码导出任务（Excel 生成时由 UserExportTask 定位券码任务）。
     *
     * @param userExportTaskId 关联的 UserExportTask.id
     * @return 券码导出任务，无则返回 null
     */
    public CouponCodeExportTask getByUserExportTaskID(long userExportTaskId) {
        return get(buildByUserExportTaskIdWhere(userExportTaskId));
    }

    /**
     * UserExportTaskID 反查条件：{@code UserExportTaskID = id LIMIT 1}。
     * 提取为独立方法以便无数据库单测断言 SQL 片段。
     *
     * @param userExportTaskId 关联的 UserExportTask.id
     */
    QueryWrapper<CouponCodeExportTask> buildByUserExportTaskIdWhere(long userExportTaskId) {
        QueryWrapper<CouponCodeExportTask> qw = new QueryWrapper<>();
        qw.eq("UserExportTaskID", userExportTaskId)
                .last("LIMIT 1");
        return qw;
    }
}
