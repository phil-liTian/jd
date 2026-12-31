package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.CouponExpireTask;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 卡券待过期任务表 - 仓储
 */
@Repository
public class CouponExpireTaskRepository extends CouponExtBaseRepository<CouponExpireTask, Long> {

}
