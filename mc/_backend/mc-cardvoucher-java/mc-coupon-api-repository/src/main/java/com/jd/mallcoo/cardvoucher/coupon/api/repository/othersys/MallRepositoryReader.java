package com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys;

import com.jd.mallcoo.cardvoucher.contract.entity.Mall;
import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 商场信息仓储
 * 对应 C#: MallRepositoryReaderAsync (Mc.Coupon.API.Repository.OtherSys)
 * 数据库: SP_Mall
 */
//@Repository
public class MallRepositoryReader extends MallBaseRepository<Mall, Long> {

    /**
     * 获取商场名称
     *
     * @param mallID 商场ID
     * @return 商场名称
     */
    public String getByMallName(Long mallID) {
        Query query = Query.query(Criteria.where("_id").is(mallID));
        query.fields().include("Name");
        Mall mall = get(query);
        return mall != null ? mall.getName() : null;
    }
}
