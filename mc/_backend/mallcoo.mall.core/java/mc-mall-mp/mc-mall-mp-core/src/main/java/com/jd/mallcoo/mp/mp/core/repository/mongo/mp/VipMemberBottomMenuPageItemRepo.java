package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.VipMemberBottomMenuPageItem;
import org.springframework.stereotype.Repository;

/**
 * VIP会员底部菜单页面项 Repository
 * 对应 .NET: VipMemberBottomMenuPageItemRepo
 */
@Repository
public class VipMemberBottomMenuPageItemRepo extends BaseETRepo<VipMemberBottomMenuPageItem, Long> {
    // 基础 CRUD 操作已继承自父类
}
