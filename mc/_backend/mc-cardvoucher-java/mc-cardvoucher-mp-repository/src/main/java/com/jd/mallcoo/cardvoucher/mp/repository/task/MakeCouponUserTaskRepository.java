package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.jd.mallcoo.cardvoucher.entity.task.MakeCouponUserTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 卡券用户信息补全任务 [已废弃]
 * 对应 C#: MakeCouponUserTaskRepository
 *
 * @deprecated 改为使用 CouponUserComplementTaskRepository
 */
@Deprecated
@Repository
public class MakeCouponUserTaskRepository extends ExtCardVoucherBaseRepository<MakeCouponUserTask, Long> {
    // 此类已废弃，所有方法已注释掉
    // 改为使用 CouponUserComplementTaskRepository
}
