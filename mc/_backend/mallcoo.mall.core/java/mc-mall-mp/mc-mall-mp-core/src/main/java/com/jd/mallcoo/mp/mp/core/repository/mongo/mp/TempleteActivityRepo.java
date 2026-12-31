package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.TempleteActivity;
import org.springframework.stereotype.Repository;

/**
 * 模板活动 Repository
 * 对应 .NET: TempleteActivityRepo
 */
@Repository
public class TempleteActivityRepo extends SPMallBaseRepository<TempleteActivity, Long> {
    // 基础 CRUD 操作已继承自父类
}
