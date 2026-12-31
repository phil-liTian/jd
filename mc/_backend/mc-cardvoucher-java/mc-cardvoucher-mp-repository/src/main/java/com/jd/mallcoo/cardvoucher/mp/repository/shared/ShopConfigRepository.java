package com.jd.mallcoo.cardvoucher.mp.repository.shared;

import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import com.jd.mallcoo.mall.enums.Status;
import com.jd.mallcoo.spmall.pojo.ShopConfig;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

import static org.springframework.data.mongodb.core.query.Criteria.where;

/**
 * 商户配置表-异步仓储
 * 对应 C#: ShopConfigRepositoryAsync
 */
@Repository
public class ShopConfigRepository extends MallBaseRepository<ShopConfig, Long> {

    public List<ShopConfig> getListByMallIDAndShopIDs(long mallID, List<Long> shopIds) {
        Query query = Query.query(where("MallID").is(mallID)
                .and("ShopID").in(shopIds));
        return getList(query);
    }

    public List<ShopConfig> getListByShopIDs(List<Long> shopIDs) {
        Query query = Query.query(where("ShopID").in(shopIDs));
        return getList(query);
    }
}
