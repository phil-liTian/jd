package com.jd.mallcoo.cardvoucher.coupon.api.repository.rule;

import com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper.SequenceMapper;
import com.jd.mallcoo.cardvoucher.entity.common.Sequence;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;
import org.springframework.transaction.annotation.Transactional;

/**
 * 自增序列仓储
 * <p>
 * 数据源：coupon_ext
 * 用途：为 CardVoucherInfoV2 等需要预分配主键的表提供原子自增ID，
 * 以便在 INSERT 前就能拿到 ID 用于生成券码（VCode）。
 */
@Repository
public class SequenceRepository extends ExtCardVoucherBaseRepository<Sequence, String> {

    @Autowired
    private SequenceMapper sequenceMapper;

    /**
     * 获取序列的下一个值（线程安全）
     * <p>
     * 利用 MySQL INSERT ... ON DUPLICATE KEY UPDATE + LAST_INSERT_ID
     * 在同一连接/事务内原子自增并回读新值。
     *
     * @param name 序列名（如 "CardVoucherInfo"）
     * @return 自增后的新值
     */
    @Transactional
    public long nextValue(String name) {
        sequenceMapper.upsertIncrement(name);
        return sequenceMapper.selectLastInsertId();
    }

    /**
     * 一次性获取指定数量的连续ID区间起始值（线程安全）
     * <p>
     * 原子自增 count 步，返回区间起始值 [start, start+count-1]。
     * 相比循环调用 {@link #nextValue} 减少为单次 DB 交互。
     *
     * @param name  序列名
     * @param count 需要的ID数量（必须 > 0）
     * @return 区间起始值
     */
    @Transactional
    public long nextRangeStart(String name, int count) {
        sequenceMapper.upsertIncrementBy(name, count);
        long endValue = sequenceMapper.selectLastInsertId();
        return endValue - count + 1;
    }
}
