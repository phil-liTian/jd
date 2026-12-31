package com.jd.mallcoo.service.core.repository.coupon;

import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券生命周期表 - 仓储
 */
@Repository
public class CouponLifeCycleRepository extends CouponExtBaseRepository<CouponLifeCycle, String> {

    /**
     * 获取指定券的全部生命周期数据
     *
     * @param mallID 商场ID
     * @param cviID  券ID
     * @return 生命周期数据列表
     */
    public List<CouponLifeCycle> getListByCVIID(long mallID, long cviID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("CVIID").is(cviID)
                .and("MallID").is(mallID));
        return super.getList(query);
    }
}
