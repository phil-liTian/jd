package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.activity.ActivityCouponTask;
import org.springframework.stereotype.Repository;

/**
 * 活动优惠券任务 Repository
 * 对应 .NET: ActivityCouponTaskRepository
 */
@Repository
public class ActivityCouponTaskRepo extends SPMallBaseRepository<ActivityCouponTask, Long> {
    // 基础 CRUD 操作已继承自父类
}
