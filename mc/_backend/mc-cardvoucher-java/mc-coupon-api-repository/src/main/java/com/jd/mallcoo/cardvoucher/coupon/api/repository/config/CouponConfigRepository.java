package com.jd.mallcoo.cardvoucher.coupon.api.repository.config;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.basic.CouponConfig;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券系统配置仓储
 * 对应 C#: CouponConfigRepositoryAsync (Mc.Coupon.API.Repository.Config)
 */
@Repository
public class CouponConfigRepository extends CardVoucherBaseRepository<CouponConfig, String> {

    /**
     * 获取商场关于券系统的配置信息
     *
     * @param mallID 商场ID
     * @return 券系统配置
     */
    public CouponConfig get(long mallID) {
        QueryWrapper<CouponConfig> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID);
        return get(qw);
    }

    /**
     * 获取商场关于券系统的配置信息列表
     */
    public List<CouponConfig> getByMallIDs(List<Long> mallIDs) {
        QueryWrapper<CouponConfig> qw = new QueryWrapper<>();
        qw.in("MallID", mallIDs);
        return getList(qw);
    }
}