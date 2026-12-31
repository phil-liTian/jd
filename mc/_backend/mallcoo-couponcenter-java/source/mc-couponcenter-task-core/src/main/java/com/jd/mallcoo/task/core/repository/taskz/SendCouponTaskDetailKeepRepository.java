package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.keep.SendCouponTaskDetail_Keep;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 异步发券任务明细表 历史记录表 仓储
 */
@Repository
public class SendCouponTaskDetailKeepRepository extends CouponCenterBaseRepository<SendCouponTaskDetail_Keep, String> {

}