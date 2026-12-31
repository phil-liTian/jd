package com.jd.mallcoo.service.core.repository.basic;

import com.jd.mallcoo.pojo.basic.CouponConfig;
import com.jd.mallcoo.service.core.repository.base.CouponBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 卡券系统配置 仓储
 */
@Repository
public class CouponConfigRepository extends CouponBaseRepository<CouponConfig, String> {

    /**
     * 获取指定商场的卡券系统配置
     *
     * @param mallID 商场ID
     * @return
     */
    public CouponConfig getByMallID(long mallID) {
        Query query = new Query(Criteria.where("MallID").is(mallID));
        return get(query);
    }

    /**
     * 操作卡券系统配置
     *
     * @param cc 卡券系统配置实体
     */
    public void operating(CouponConfig cc) {
        Update update = new Update()
            .set("IsVerifyPhone", cc.getIsVerifyPhone())
            .set("IsWXAPN", cc.getIsWXAPN())
            .set("IsWXCoupon", cc.getIsWXCoupon())
            .set("TypeList", cc.getTypeList())
            .set("IsAllowCancelRecord", cc.getIsAllowCancelRecord())
            .set("AllowRevokeCount", cc.getAllowRevokeCount())
            .set("AllowRevokeHours", cc.getAllowRevokeHours());

        Query query = new Query(Criteria.where("MallID").is(cc.getMallID()));
        updateOne(query, update, true);
    }
}
