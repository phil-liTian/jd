package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.promotion.MallActivityLimitRecord;
import org.springframework.stereotype.Repository;

/**
 * 活动商场限制记录 Repository
 * 对应 .NET: MallActivityLimitRecordRepo
 */
@Repository
public class MallActivityLimitRecordRepo extends SPMallBaseRepository<MallActivityLimitRecord, String> {
    // 基础 CRUD 操作已继承自父类
}
