package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.ShopGoodsItem;
import org.springframework.stereotype.Repository;

/**
 * 商户商品项 Repository
 * 对应 .NET: ShopGoodsItemRepo
 */
@Repository
public class ShopGoodsItemRepo extends SPMallBaseRepository<ShopGoodsItem, Long> {
    // 基础 CRUD 操作已继承自父类
}
