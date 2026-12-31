package com.jd.mallcoo.cardvoucher.coupon.api.repository.mpput;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 后台发券模板表 - 仓储
 * 对应 C#: MPPutInCouponRuleRepositoryAsync (Mc.Coupon.API.Repository.MPPut)
 */
@Repository
public class MPPutInCouponRuleRepository extends CardVoucherBaseRepository<MPPutInCouponRule, Long> {

    /**
     * 根据ID获取其对应的后台发券任务
     */
    public MPPutInCouponRule getByID(long id) {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.eq("id", id)
          .select("id", "MallID", "ExceptionCount", "FailCount", "SuccessCount", "PutInState");
        return get(qw);
    }
}