package com.jd.mallcoo.cardvoucher.ts.service.expirednotice;

import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;

/**
 * 过期通知接口
 */
public interface IExpiredNotice {

    /**
     * 调用指定业务系统
     *
     * @param task 任务实体
     * @param pic  渠道实体
     */
    void callBusiness(CouponExpiredNoticeTask task, PutInChannel pic);
}
