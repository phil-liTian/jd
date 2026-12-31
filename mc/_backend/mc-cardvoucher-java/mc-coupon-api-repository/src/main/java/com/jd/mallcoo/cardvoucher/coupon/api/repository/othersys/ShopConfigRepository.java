package com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys;

import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import com.jd.mallcoo.spmall.pojo.ShopConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 商户配置 - 仓储
 * 对应 C#: ShopConfigRepositoryAsync (Mc.Coupon.API.Repository.OtherSys)
 * 数据库: SP_Mall
 */
//@Repository
public class ShopConfigRepository extends MallBaseRepository<ShopConfig, Long> {



    public List<ShopConfig> getListByMallIDAndShopIDs(long mallID, List<Long> shopIds) {
        return null;
    }

    /**
     * 获取对应口令的核销商户
     *
     * @param mallID   商场ID
     * @param password 核销口令
     * @return 商户配置
     */
    public ShopConfig getForPasswordUse(Long mallID, String password) {
        Query query = Query.query(Criteria.where("MallID").is(mallID)
                .and("PasswordForVerify").is(password)
                .and("Status").ne(-1)); // 3 = Deleted
        query.fields()
                .include("_id")
                .include("ShopID")
                .include("PasswordForVerify");
        return get(query);
    }
}
