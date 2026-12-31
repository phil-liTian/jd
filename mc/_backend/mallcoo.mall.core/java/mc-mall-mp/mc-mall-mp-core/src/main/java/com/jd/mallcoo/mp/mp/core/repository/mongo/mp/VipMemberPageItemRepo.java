package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.VipMemberPageItem;
import org.springframework.stereotype.Repository;

/**
 * VIP会员页面项 Repository
 * 对应 .NET: VipMemberPageItemRepo
 */
@Repository
public class VipMemberPageItemRepo extends BaseETRepo<VipMemberPageItem, Long> {
    // 基础 CRUD 操作已继承自父类
}
