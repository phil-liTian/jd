package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.app.AppVersion_SP;
import org.springframework.stereotype.Repository;

/**
 * App版本 Repository
 * 对应 .NET: AppVersionRepo
 */
@Repository
public class AppVersionRepo extends SPMallBaseRepository<AppVersion_SP, Long> {
    // 基础 CRUD 操作已继承自父类
}
