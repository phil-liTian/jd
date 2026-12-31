package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.CouponExpiredNoticeTask;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 卡券 已过期通知任务表 - 仓储
 */
@Repository
public class CouponExpiredNoticeTaskRepository extends CouponExtBaseRepository<CouponExpiredNoticeTask, String> {

}
