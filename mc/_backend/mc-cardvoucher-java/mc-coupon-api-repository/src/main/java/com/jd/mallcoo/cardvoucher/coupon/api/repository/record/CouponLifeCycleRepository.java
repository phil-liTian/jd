package com.jd.mallcoo.cardvoucher.coupon.api.repository.record;

import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券生命周期表 - 仓储
 * 对应 C#: CouponLifeCycleRepositoryAsync (Mc.Coupon.API.Repository.Record)
 * 注：C# 文件名为 CouponOperatingRepository.cs，但类名为 CouponLifeCycleRepositoryAsync
 */
@Repository
public class CouponLifeCycleRepository extends ExtCardVoucherBaseRepository<CouponLifeCycle, Long> {

    /**
     * 新增生命周期记录
     *
     * @param entity 生命周期实体
     */
    public void add(CouponLifeCycle entity) {
        insert(entity);
    }

    /**
     * 批量新增生命周期记录
     *
     * @param entityList 生命周期实体列表
     */
    public void insertBatchAsync(List<CouponLifeCycle> entityList) {
        super.insertBatch(entityList);
    }
}
