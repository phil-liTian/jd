package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.SendCouponNoticeTask;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 领券成功通知任务 - 仓储
 */
@Repository
public class SendCouponNoticeTaskRepository extends CouponExtBaseRepository<SendCouponNoticeTask, String> {

}
