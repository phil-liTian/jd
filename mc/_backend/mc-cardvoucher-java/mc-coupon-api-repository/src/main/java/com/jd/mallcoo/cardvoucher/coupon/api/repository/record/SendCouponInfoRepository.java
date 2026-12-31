package com.jd.mallcoo.cardvoucher.coupon.api.repository.record;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.SendCouponInfo;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 发券信息表 - 仓储
 * 对应 C#: SendCouponInfoRepositoryAsync (Mc.Coupon.API.Repository.Record)
 */
@Repository
public class SendCouponInfoRepository extends ExtCardVoucherBaseRepository<SendCouponInfo, String> {

    /**
     * 通过ID查询发券信息
     *
     * @param id 发券ID
     * @return 发券信息
     */
    public SendCouponInfo getByID(String id) {
        QueryWrapper<SendCouponInfo> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return get(qw);
    }
}