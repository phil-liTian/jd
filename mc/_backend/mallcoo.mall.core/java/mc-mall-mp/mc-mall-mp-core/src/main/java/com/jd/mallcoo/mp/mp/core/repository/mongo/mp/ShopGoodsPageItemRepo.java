package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.ShopGoodsPageItem;
import org.springframework.stereotype.Repository;

/**
 * 商户商品页面项 Repository
 * 对应 .NET: ShopGoodsPageItemRepo
 */
@Repository
public class ShopGoodsPageItemRepo extends BaseETRepo<ShopGoodsPageItem, Long> {
    // 基础 CRUD 操作已继承自父类
}
