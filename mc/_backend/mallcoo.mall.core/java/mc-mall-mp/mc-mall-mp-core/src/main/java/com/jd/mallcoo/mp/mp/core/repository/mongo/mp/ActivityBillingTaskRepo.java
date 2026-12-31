package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.ActivityBillingTask;
import org.springframework.stereotype.Repository;

/**
 * 活动开票任务 Repository
 * 对应 .NET: ActivityBillingTaskRepo
 */
@Repository
public class ActivityBillingTaskRepo extends SPMallBaseRepository<ActivityBillingTask, Long> {
    // 基础 CRUD 操作已继承自父类
}
