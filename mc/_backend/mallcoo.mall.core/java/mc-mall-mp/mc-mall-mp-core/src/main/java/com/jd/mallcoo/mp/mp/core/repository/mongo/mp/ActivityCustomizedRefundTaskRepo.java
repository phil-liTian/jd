package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.ActivityCustomizedRefundTask;
import org.springframework.stereotype.Repository;

/**
 * 活动定制退款任务 Repository
 * 对应 .NET: ActivityCustomizedRefundTaskRepo
 */
@Repository
public class ActivityCustomizedRefundTaskRepo extends SPMallBaseRepository<ActivityCustomizedRefundTask, Long> {
    // 基础 CRUD 操作已继承自父类
}
