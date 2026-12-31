package com.jd.mallcoo.cardvoucher.ts.service.changecouponsync;

import com.jd.mallcoo.cardvoucher.entity.task.ChangeCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;

/**
 * 券变更接口补全任务推入hangfire 接口
 */
public interface IChangeSyncToHangfire {

    /**
     * 获取当前对象应该处理的变更类别
     */
    CouponChangeType getChangeType();

    /**
     * 同步到hangfire中
     *
     * @param task 待处理的任务
     * @return 是否压入hangfire成功
     */
    boolean syncToHangfire(ChangeCouponFollowUpTask task);
}
