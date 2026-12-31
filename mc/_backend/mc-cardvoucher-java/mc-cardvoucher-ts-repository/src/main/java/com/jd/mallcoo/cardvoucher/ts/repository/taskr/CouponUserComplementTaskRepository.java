package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponUserComplementTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券用户补全任务仓储
 * 对应 C#: CouponUserComplementTaskRepositoryAsync
 */
@Repository
public class CouponUserComplementTaskRepository extends ExtCardVoucherBaseRepository<CouponUserComplementTask, Long> {

    /**
     * 获取一条最新的需要处理的任务
     *
     * @return 任务实体
     */
    public CouponUserComplementTask getPendingLatestOne() {
        QueryWrapper<CouponUserComplementTask> qw = new QueryWrapper<>();
        qw.orderByDesc("id");
        return get(qw);
    }

    /**
     * 获取需要处理的任务
     *
     * @param id    当前批次的最大ID
     * @param limit 每页获取条数
     * @return 任务列表
     */
    public List<CouponUserComplementTask> getPending(long id, int limit) {
        QueryWrapper<CouponUserComplementTask> qw = new QueryWrapper<>();
        qw.gt("id", id);
        return getList(qw, limit);
    }

    /**
     * 变更指定的任务状态为已处理
     *
     * @param ids 任务主键集合
     */
    public void updateProcess(List<Long> ids) {
        UpdateWrapper<CouponUserComplementTask> uw = new UpdateWrapper<>();
        uw.in("id", ids)
                .set("UpdateTime", LocalDateTime.now())
                .set("`Desc`", "已处理")
                .setSql("ExecuteCount = ExecuteCount + 1");
        updateMany(uw);
    }

    /**
     * 新增
     *
     * @param entity 实体
     */
    public void add(CouponUserComplementTask entity) {
        insert(entity);
    }

    /**
     * 批量新增
     *
     * @param mctList 实体列表
     */
    public void addBatch(List<CouponUserComplementTask> mctList) {
        insertBatch(mctList);
    }
}
