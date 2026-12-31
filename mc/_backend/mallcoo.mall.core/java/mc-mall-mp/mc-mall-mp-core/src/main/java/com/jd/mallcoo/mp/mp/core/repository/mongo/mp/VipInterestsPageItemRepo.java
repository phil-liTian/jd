package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.VipInterestsPageItem;
import org.springframework.stereotype.Repository;

/**
 * VIP权益页面项 Repository
 * 对应 .NET: VipInterestsPageItemRepo
 */
@Repository
public class VipInterestsPageItemRepo extends BaseETRepo<VipInterestsPageItem, Long> {
    // 基础 CRUD 操作已继承自父类
}
