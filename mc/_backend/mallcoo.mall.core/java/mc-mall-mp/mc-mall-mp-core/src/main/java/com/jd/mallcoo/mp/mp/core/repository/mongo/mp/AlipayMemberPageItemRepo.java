package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.AlipayMemberPageItem;
import org.springframework.stereotype.Repository;

/**
 * 支付宝会员页面项 Repository
 * 对应 .NET: AlipayMemberPageItemRepo
 */
@Repository
public class AlipayMemberPageItemRepo extends BaseETRepo<AlipayMemberPageItem, Long> {
    // 基础 CRUD 操作已继承自父类
}
