package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.keep.SendCouponTask_Keep;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 异步发券任务表 历史记录表 仓储
 */
@Repository
public class SendCouponTaskKeepRepository extends CouponCenterBaseRepository<SendCouponTask_Keep, String> {

}