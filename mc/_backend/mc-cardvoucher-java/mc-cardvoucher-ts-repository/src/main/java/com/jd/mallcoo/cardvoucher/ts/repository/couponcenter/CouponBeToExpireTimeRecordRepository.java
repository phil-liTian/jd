package com.jd.mallcoo.cardvoucher.ts.repository.couponcenter;

import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponBeToExpireTimeRecord;
import com.jd.mallcoo.cardvoucher.repository.mongo.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券即将过期时间记录表 仓储
 * 对应 C#: CouponBeToExpireTimeRecordRepository
 */
@Repository
public class CouponBeToExpireTimeRecordRepository extends CouponCenterBaseRepository<CouponBeToExpireTimeRecord, Long> {

    /**
     * 批量新增
     *
     * @param entityList 实体列表
     */
    public void addBatch(List<CouponBeToExpireTimeRecord> entityList) {
        insertBatch(entityList);
    }
}
