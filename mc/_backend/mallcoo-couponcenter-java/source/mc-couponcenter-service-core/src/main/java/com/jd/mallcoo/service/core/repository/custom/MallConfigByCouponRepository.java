package com.jd.mallcoo.service.core.repository.custom;

import com.jd.mallcoo.pojo.custom.MallConfigByCoupon;
import com.jd.mallcoo.service.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 查券商场集合配置表-定制接口使用 仓储
 */
@Repository
public class MallConfigByCouponRepository extends CouponCenterBaseRepository<MallConfigByCoupon, String> {

    /**
     * 获取指定商场对应的配置
     *
     * @param mallID
     * @return
     */
    public MallConfigByCoupon getByMall(long mallID) {
        Query query = new Query(Criteria.where("MallIDList").in(mallID));
        query.fields().exclude("CreateTime").exclude("UpdateTime");
        return super.get(query);
    }
}
