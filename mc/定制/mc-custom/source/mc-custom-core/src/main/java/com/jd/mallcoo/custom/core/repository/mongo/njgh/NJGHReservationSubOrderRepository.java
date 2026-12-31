package com.jd.mallcoo.custom.core.repository.mongo.njgh;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.njgh.NJGHReservationSubOrder;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import com.mongodb.client.result.UpdateResult;

import java.util.List;

/**
 * 南京光环来宾楼 - 预约子单 Repository
 *
 * @author liuxiaoqing45
 */
@Repository
public class NJGHReservationSubOrderRepository extends BaseIDRepository<NJGHReservationSubOrder> {

    /**
     * 按退款单号查询未删除的子单
     *
     * @param refundNo 退款单号
     * @return 子单实体，未找到返回 null
     */
    public NJGHReservationSubOrder findByRefundNo(String refundNo) {
        Query query = new Query(Criteria.where("RefundNo").is(refundNo).and("IsDel").ne(true));
        return mongoTemplate.findOne(query, NJGHReservationSubOrder.class);
    }

    /**
     * 按 _id 查询未删除的子单
     *
     * @param subOrderId 子单ID
     * @return 子单实体，未找到返回 null
     */
    public NJGHReservationSubOrder findById(Long subOrderId) {
        Query query = new Query(Criteria.where("_id").is(subOrderId).and("IsDel").ne(true));
        return mongoTemplate.findOne(query, NJGHReservationSubOrder.class);
    }

    /**
     * 查询主单下所有未删除的子单列表（强制主库读）
     *
     * 说明：MongoDB 连接串默认 readPreference=secondaryPreferred，写入后立刻读从库
     * 可能因主从复制延迟读不到刚更新的子单状态。当前唯一调用方是 updateMainOrderStatus，
     * 属于"子单状态更新后立刻聚合主单状态"的写后读场景，必须强制主库（primaryPreferred）。
     *
     * @param orderId 主单ID
     * @return 子单列表
     */
    public List<NJGHReservationSubOrder> findAllByOrderId(Long orderId) {
        Query query = new Query(Criteria.where("OrderId").is(orderId).and("IsDel").ne(true));
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.find(query, NJGHReservationSubOrder.class);
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 原子更新子单状态（带条件校验，防止并发覆盖）
     *
     * @param subOrderId  子单ID
     * @param expectStatus 期望的当前状态（CAS 条件，为 null 时不校验前置状态）
     * @param newStatus   新状态
     * @param verifyTime   核销时间（可为 null）
     * @param refundTime   退款时间（可为 null）
     * @return 更新结果，可判断是否更新成功
     */
    public UpdateResult updateStatus(Long subOrderId, Integer expectStatus, Integer newStatus,
                              java.time.LocalDateTime verifyTime, java.time.LocalDateTime refundTime) {
        return updateStatus(subOrderId, expectStatus, newStatus, verifyTime, refundTime, null);
    }

    /**
     * 原子更新子单状态（带退款金额）
     *
     * @param subOrderId    子单ID
     * @param expectStatus  期望的当前状态（CAS 条件，为 null 时不校验前置状态）
     * @param newStatus     新状态
     * @param verifyTime    核销时间（可为 null）
     * @param refundTime    退款时间（可为 null）
     * @param refundAmount  退款金额（可为 null）
     * @return 更新结果，可判断是否更新成功
     */
    public UpdateResult updateStatus(Long subOrderId, Integer expectStatus, Integer newStatus,
                              java.time.LocalDateTime verifyTime, java.time.LocalDateTime refundTime,
                              java.math.BigDecimal refundAmount) {
        Query query = new Query(Criteria.where("_id").is(subOrderId));
        if (expectStatus != null) {
            query.addCriteria(Criteria.where("OrderStatus").is(expectStatus));
        }
        Update update = new Update().set("OrderStatus", newStatus);
        if (verifyTime != null) {
            update.set("VerifyTime", verifyTime);
        }
        if (refundTime != null) {
            update.set("RefundTime", refundTime);
        }
        if (refundAmount != null) {
            update.set("RefundAmount", refundAmount);
        }
        return mongoTemplate.updateFirst(query, update, NJGHReservationSubOrder.class);
    }
}