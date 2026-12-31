package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionResetDiscountTask;
import org.springframework.stereotype.Repository;

/**
 * 回滚优惠核心任务表 Repository
 * 对应 .NET: PromotionResetDiscountTaskRepo
 */
@Repository
public class PromotionResetDiscountTaskRepo extends SPMallBaseRepository<PromotionResetDiscountTask, Long> {
    // 基础 CRUD 操作已继承自父类
}
