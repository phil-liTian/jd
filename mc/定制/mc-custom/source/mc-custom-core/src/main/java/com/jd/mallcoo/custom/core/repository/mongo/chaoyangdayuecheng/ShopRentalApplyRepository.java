package com.jd.mallcoo.custom.core.repository.mongo.chaoyangdayuecheng;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.cydyc.ShopRentalApply;
import org.springframework.stereotype.Repository;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class ShopRentalApplyRepository extends BaseIDRepository<ShopRentalApply> {

    public ShopRentalApply getShopRentalApplyByMallID(long mallid) {
        ShopRentalApply entity = ShopRentalApply.CreateEntity(ShopRentalApply.class);
        entity.setMallid(mallid);
        return queryByMallId(entity);
    }

}
