package com.jd.mallcoo.cardvoucher.mp.repository.record;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券生命周期表-仓储
 * 对应 C#: CouponLifeCycleRepositoryAsync
 */
@Repository
public class CouponLifeCycleRepository extends ExtCardVoucherBaseRepository<CouponLifeCycle, Long> {

    /**
     * 批量新增券生命周期
     *
     * @param couponLifeCycleList 券生命周期列表
     */
    public void addBatch(List<CouponLifeCycle> couponLifeCycleList) {
        insertBatch(couponLifeCycleList);
    }

    /**
     * 获取指定券指定操作类型的最新一条生命周期
     *
     * @param mallID     商场ID
     * @param shopID     商户ID
     * @param cvrID      券模板ID
     * @param cviID      券ID
     * @param changeType 变更类型
     * @return 最新生命周期记录
     */
    public CouponLifeCycle getLatestByCouponChange(long mallID, long shopID, long cvrID,
                                                      long cviID, CouponChangeType changeType) {
        QueryWrapper<CouponLifeCycle> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("ShopID", shopID)
                .eq("CVRID", cvrID)
                .eq("CVIID", cviID)
                .eq("ChangeType", changeType.getCode())
                .orderByDesc("ChangeTime");
        return get(qw);
    }

    /**
     * 按券明细ID查询生命周期列表，按变更时间升序
     */
    public List<CouponLifeCycle> findByCouponId(long cviID) {
        QueryWrapper<CouponLifeCycle> qw = new QueryWrapper<>();
        qw.eq("CVIID", cviID).orderByAsc("ChangeTime");
        return getList(qw);
    }
}
