package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.MedalPageItem;
import org.springframework.stereotype.Repository;

/**
 * 勋章页面项 Repository
 * 对应 .NET: MedalPageItemRepo
 */
@Repository
public class MedalPageItemRepo extends BaseETRepo<MedalPageItem, Long> {
    // 基础 CRUD 操作已继承自父类
}
