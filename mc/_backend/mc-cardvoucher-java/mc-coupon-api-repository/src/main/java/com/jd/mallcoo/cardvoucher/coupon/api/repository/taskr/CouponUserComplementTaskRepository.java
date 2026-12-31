package com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr;

import com.jd.mallcoo.cardvoucher.entity.task.CouponUserComplementTask;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 卡券用户信息补全任务仓储
 * 对应 C#: CouponUserComplementTaskRepositoryAsync (Mc.Coupon.API.Repository.TaskR)
 * 数据库: Coupon_Ext
 */
@Repository
public class CouponUserComplementTaskRepository extends ExtCardVoucherBaseRepository<CouponUserComplementTask, Long> {

    /**
     * 新增一条数据
     *
     * @param entity 任务实体
     */
    public void add(CouponUserComplementTask entity) {
        insert(entity);
    }

    /**
     * 批量新增
     *
     * @param mctList 任务实体集合
     */
    public void addBatch(List<CouponUserComplementTask> mctList) {
        insertBatch(mctList);
    }
}
