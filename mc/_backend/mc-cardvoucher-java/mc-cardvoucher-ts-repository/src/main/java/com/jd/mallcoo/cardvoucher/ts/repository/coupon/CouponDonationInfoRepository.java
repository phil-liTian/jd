package com.jd.mallcoo.cardvoucher.ts.repository.coupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponDonationInfo;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 券转赠记录表 - 仓储
 * 对应 C#: CouponDonationInfoRepositoryAsync
 */
@Repository
public class CouponDonationInfoRepository extends ExtCardVoucherBaseRepository<CouponDonationInfo, Long> {

    public CouponDonationInfo getById(Long id) {
        QueryWrapper<CouponDonationInfo> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return get(qw);
    }

    public void userInfoCompletion(Long id, String userName, String mobile) {
        UpdateWrapper<CouponDonationInfo> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("AcceptName", userName)
                .set("AcceptMobile", mobile)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }
}
