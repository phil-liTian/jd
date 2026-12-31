package com.jd.mallcoo.cardvoucher.coupon.api.repository.othersys;

import com.jd.mallcoo.cardvoucher.contract.entity.Mall;
import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import com.jd.mallcoo.spmall.pojo.MallConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 商场配置表 - 仓储
 * 对应 C#: MallConfigRepositoryReaderAsync (Mc.Coupon.API.Repository.OtherSys)
 * 数据库: SP_Mall
 */
//@Repository
public class MallConfigRepository extends MallBaseRepository<MallConfig, Long> {




    public MallConfig getByMallID(long mallID) {
        Query query = Query.query(Criteria.where("MallID").is(mallID));
        return get(query);
    }

    /**
     * 获取商场口令核销配置【口令核销接口专用】
     *
     * @param mallID 商场ID
     * @return 商场配置
     */
    public MallConfig getForPasswordUse(Long mallID) {
        Query query = Query.query(Criteria.where("MallID").is(mallID));
        query.fields()
                .include("_id")
                .include("PasswordForVerify");
        return get(query);
    }
}
