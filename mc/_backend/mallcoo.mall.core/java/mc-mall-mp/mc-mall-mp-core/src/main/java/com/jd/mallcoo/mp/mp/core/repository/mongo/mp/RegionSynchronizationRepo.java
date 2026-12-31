package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.basic.RegionSynchronization;
import org.springframework.stereotype.Repository;

/**
 * 地区同步 Repository
 * 对应 .NET: RegionSynchronizationRepo
 */
@Repository
public class RegionSynchronizationRepo extends SPMallBaseRepository<RegionSynchronization, Long> {
    // 基础 CRUD 操作已继承自父类
}
