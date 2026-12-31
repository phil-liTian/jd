package com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr;

import com.jd.mallcoo.cardvoucher.entity.task.MakeCouponUserTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 卡券用户信息补全任务 - 仓储
 * 对应 C#: MakeCouponUserTaskRepository (Mc.Coupon.API.Repository.TaskR)
 * @deprecated 改为使用 CouponUserComplementTaskRepository
 */
@Deprecated
@Repository
public class MakeCouponUserTaskRepository extends ExtCardVoucherBaseRepository<MakeCouponUserTask, Long> {

    /**
     * 新增一条数据
     *
     * @param entity 任务实体
     */
    public void add(MakeCouponUserTask entity) {
        insert(entity);
    }

    /**
     * 批量新增
     *
     * @param mctList 任务实体集合
     */
    public void addBatch(List<MakeCouponUserTask> mctList) {
        insertBatch(mctList);
    }
}
