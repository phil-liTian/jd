package com.jd.mallcoo.cardvoucher.ts.repository.coupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券生命周期表仓储
 * 对应 C#: CouponLifeCycleRepositoryAsync
 */
@Repository
public class CouponLifeCycleRepository extends ExtCardVoucherBaseRepository<CouponLifeCycle, Long> {

    /**
     * 批量新增
     *
     * @param lifeList 生命周期列表
     */
    public void addList(List<CouponLifeCycle> lifeList) {
        insertBatch(lifeList);
    }

    /**
     * 获取指定券指定操作类型的最新一条生命周期
     *
     * @param mallId     商场ID
     * @param shopId     商户ID
     * @param cvrId      券模板ID
     * @param cviId      券ID
     * @param changeType 变更类型
     * @return 最新的生命周期记录
     */
    public CouponLifeCycle getLatestByCouponChange(Long mallId, Long shopId, Long cvrId,
                                                     Long cviId, CouponChangeType changeType) {
        QueryWrapper<CouponLifeCycle> qw = new QueryWrapper<>();
        qw.eq("MallID", mallId)
                .eq("ShopID", shopId)
                .eq("CVRID", cvrId)
                .eq("CVIID", cviId)
                .eq("ChangeType", changeType.getCode())
                .orderByDesc("ChangeTime");
        return get(qw);
    }

    /**
     * 获取指定券指定操作类型的最新一条生命周期【V2：按券ID+变更类型定位，忽略已废弃的 MallID/ShopID】
     *
     * @param cviId      券ID
     * @param changeType 变更类型
     * @return 最新的生命周期记录
     */
    public CouponLifeCycle getLatestByCouponChange(Long cviId, CouponChangeType changeType) {
        QueryWrapper<CouponLifeCycle> qw = new QueryWrapper<>();
        qw.eq("CVIID", cviId)
                .eq("ChangeType", changeType.getCode())
                .orderByDesc("ChangeTime").last("LIMIT 1");
        return get(qw);
    }
}
