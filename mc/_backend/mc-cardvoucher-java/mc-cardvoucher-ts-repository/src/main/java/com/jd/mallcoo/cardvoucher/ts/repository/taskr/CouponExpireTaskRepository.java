package com.jd.mallcoo.cardvoucher.ts.repository.taskr;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpireTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;

/**
 * 卡券过期任务表，将到了过期时间的卡券全部过期掉 - 仓储
 * 对应 C#: CouponExpireTaskRepository
 */
@Repository
public class CouponExpireTaskRepository extends ExtCardVoucherBaseRepository<CouponExpireTask, Long> {

    /**
     * 批量新增需要过期的卡券任务
     *
     * @param couponExpireTasks 任务集合
     */
    public void addBatch(List<CouponExpireTask> couponExpireTasks) {
        insertBatch(couponExpireTasks);
    }

    /**
     * 获取一批待处理的任务
     *
     * @param overdueTime 过期时间
     * @param pageSize    当前页码
     * @param limit       每批次获取的条数
     * @return 任务列表
     */
    public List<CouponExpireTask> getPending(LocalDateTime overdueTime, int pageSize, int limit) {
        QueryWrapper<CouponExpireTask> qw = new QueryWrapper<>();
        qw.le("OverdueTime", overdueTime);
        int skipCount = (pageSize - 1) * limit;
        qw.last("LIMIT " + skipCount + ", " + limit);
        return getList(qw);
    }

    /**
     * 获取一批待处理的任务（限制发券业务ID）
     *
     * @param overdueTime 过期时间
     * @param picids      发券业务ID列表
     * @param pageIndex   当前页码
     * @param limit       每批次获取的条数
     * @return 任务列表
     */
    public List<CouponExpireTask> getPending(LocalDateTime overdueTime, List<Long> picids, int pageIndex, int limit) {
        if (picids == null || picids.isEmpty()) {
            return Collections.emptyList();
        }
        QueryWrapper<CouponExpireTask> qw = new QueryWrapper<>();
        qw.le("OverdueTime", overdueTime).in("PICID", picids);
        int skipCount = (pageIndex - 1) * limit;
        qw.last("LIMIT " + skipCount + ", " + limit);
        return getList(qw);
    }

    /**
     * 将执行成功的任务删除
     *
     * @param ids 任务ID集合
     */
    public void deleteByIds(List<Long> ids) {
        QueryWrapper<CouponExpireTask> qw = new QueryWrapper<>();
        qw.in("id", ids);
        delete(qw);
    }

    /**
     * 处理任务执行情况
     *
     * @param ids 任务ID集合
     */
    public void updateProcessed(List<Long> ids) {
        UpdateWrapper<CouponExpireTask> uw = new UpdateWrapper<>();
        uw.in("id", ids)
                .set("UpdateTime", LocalDateTime.now())
                .set("`Desc`", "暂时无法过期对应卡券")
                .setSql("ExecuteCount = ExecuteCount + 1");
        updateMany(uw);
    }
}
