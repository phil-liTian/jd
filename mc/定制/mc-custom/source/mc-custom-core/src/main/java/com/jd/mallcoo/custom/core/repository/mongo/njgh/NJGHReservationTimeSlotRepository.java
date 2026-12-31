package com.jd.mallcoo.custom.core.repository.mongo.njgh;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.njgh.NJGHReservationTimeSlot;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 南京光环来宾楼 - 参观预约时间段 Repository（C端）
 *
 * @author liuxiaoqing45
 */
@Repository
public class NJGHReservationTimeSlotRepository extends BaseIDRepository<NJGHReservationTimeSlot> {

    /**
     * 原子扣减时间段已预约名额
     *
     * 使用 findAndModify + BookedCount + quantity <= MaxCapacity 条件原子递增 BookedCount，
     * 与既有 rollbackBookedCount（BookedCount >= quantity 条件）对称，防止并发超卖。
     *
     * @param slotId   时间段ID
     * @param quantity 扣减数量
     * @return 更新后的时间段文档；条件不满足（名额不足）时返回 null
     */
    public NJGHReservationTimeSlot deductBookedCount(Long slotId, Integer quantity) {
        if (slotId == null || quantity == null || quantity <= 0) {
            return null;
        }
        // 先查询当前时间段，用于判断是否限制名额
        NJGHReservationTimeSlot current = queryById(slotId);
        if (current == null) {
            return null;
        }

        // 不限名额（limitType=0 或 null）：直接原子递增 BookedCount，不做容量校验
        if (current.getLimitType() == null || current.getLimitType() == 0) {
            Criteria criteria = Criteria.where("_id").is(slotId);
            Update update = new Update().inc("BookedCount", quantity);
            return findAndModify(
                    new Query(criteria),
                    update,
                    new FindAndModifyOptions().returnNew(true),
                    NJGHReservationTimeSlot.class
            );
        }

        // 限制名额（limitType=1）：需要校验 maxCapacity
        Integer maxCapacity = current.getMaxCapacity();
        if (maxCapacity == null) {
            return null;
        }
        // 条件：BookedCount + quantity <= MaxCapacity
        Criteria criteria = Criteria.where("_id").is(slotId)
                .and("BookedCount").lte(maxCapacity - quantity);
        Update update = new Update().inc("BookedCount", quantity);
        return findAndModify(
                new Query(criteria),
                update,
                new FindAndModifyOptions().returnNew(true),
                NJGHReservationTimeSlot.class
        );
    }
}