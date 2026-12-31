package com.jd.mallcoo.custom.core.repository.mongo.njgh;

import com.jd.mallcoo.custom.common.enums.njgh.NJGHOrderStatusEnum;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.njgh.NJGHReservationSubOrderCode;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import com.mongodb.client.result.UpdateResult;

import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 子单唯一码记录 Repository
 *
 * @author liuxiaoqing45
 */
@Repository
public class NJGHReservationSubOrderCodeRepository extends BaseIDRepository<NJGHReservationSubOrderCode> {

    /**
     * 按唯一码查询未删除的码记录
     *
     * @param uniqueCode UCode 唯一码
     * @return 码记录实体，未找到返回 null
     */
    public NJGHReservationSubOrderCode findByUniqueCode(String uniqueCode) {
        Query query = new Query(Criteria.where("UniqueCode").is(uniqueCode).and("IsDel").ne(true));
        return mongoTemplate.findOne(query, NJGHReservationSubOrderCode.class);
    }

    /**
     * 原子更新单条码记录状态 + 核销时间（CAS条件更新，防止并发覆盖）
     *
     * @param codeId      码记录ID
     * @param expectStatus 期望的当前状态（CAS条件）
     * @param newStatus   新状态
     * @param verifyTime  核销时间（可为 null）
     * @return 更新结果，可判断是否更新成功
     */
    public UpdateResult updateStatusWithCas(Long codeId, Integer expectStatus, Integer newStatus, LocalDateTime verifyTime) {
        Query query = new Query(Criteria.where("_id").is(codeId));
        if (expectStatus != null) {
            query.addCriteria(Criteria.where("Status").is(expectStatus));
        }
        Update update = new Update().set("Status", newStatus);
        if (verifyTime != null) {
            update.set("VerifyTime", verifyTime);
        }
        return mongoTemplate.updateFirst(query, update, NJGHReservationSubOrderCode.class);
    }

    /**
     * 原子更新单条码记录状态 + 核销时间
     *
     * @param codeId     码记录ID
     * @param newStatus  新状态
     * @param verifyTime 核销时间（可为 null）
     */
    public void updateStatus(Long codeId, Integer newStatus, LocalDateTime verifyTime) {
        Query query = new Query(Criteria.where("_id").is(codeId));
        Update update = new Update().set("Status", newStatus);
        if (verifyTime != null) {
            update.set("VerifyTime", verifyTime);
        }
        mongoTemplate.updateFirst(query, update, NJGHReservationSubOrderCode.class);
    }

    /**
     * 批量更新某子单下所有码记录状态
     *
     * @param subOrderId 子单ID
     * @param newStatus   新状态
     * @param cancelTime  取消时间（可为 null）
     * @param refundTime  退款时间（可为 null）
     */
    public void updateStatusBySubOrderId(Long subOrderId, Integer newStatus,
                                           LocalDateTime cancelTime, LocalDateTime refundTime) {
        Query query = new Query(Criteria.where("SubOrderId").is(subOrderId).and("IsDel").ne(true));
        Update update = new Update().set("Status", newStatus);
        if (cancelTime != null) {
            update.set("CancelTime", cancelTime);
        }
        if (refundTime != null) {
            update.set("RefundTime", refundTime);
        }
        mongoTemplate.updateMulti(query, update, NJGHReservationSubOrderCode.class);
    }

    /**
     * 统计某子单下指定状态的码记录数量
     *
     * @param subOrderId 子单ID
     * @param status     码状态
     * @return 符合条件的码记录数量
     */
    public long countBySubOrderIdAndStatus(Long subOrderId, Integer status) {
        Query query = new Query(Criteria.where("SubOrderId").is(subOrderId)
                .and("IsDel").ne(true)
                .and("Status").is(status));
        return mongoTemplate.count(query, NJGHReservationSubOrderCode.class);
    }

    /**
     * 统计某子单下所有未删除的码记录总数
     *
     * @param subOrderId 子单ID
     * @return 码记录总数
     */
    public long countBySubOrderId(Long subOrderId) {
        Query query = new Query(Criteria.where("SubOrderId").is(subOrderId)
                .and("IsDel").ne(true));
        return mongoTemplate.count(query, NJGHReservationSubOrderCode.class);
    }

    /**
     * 强制主库统计：某子单下"指定状态的码记录数"与"码记录总数"（一次读偏好切换内完成两次统计）
     *
     * 说明：MongoDB 连接串默认 readPreference=secondaryPreferred，写入后立刻读从库
     * 可能因主从复制延迟读不到刚更新的数据；写后读场景必须强制主库（primaryPreferred）。
     *
     * @param subOrderId 子单ID
     * @param status     码状态
     * @return 数组 [指定状态的数量, 总数]
     */
    public long[] countByStatusAndTotalOnPrimary(Long subOrderId, Integer status) {
        Query statusQuery = new Query(Criteria.where("SubOrderId").is(subOrderId)
                .and("IsDel").ne(true)
                .and("Status").is(status));
        Query totalQuery = new Query(Criteria.where("SubOrderId").is(subOrderId)
                .and("IsDel").ne(true));
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            long statusCount = mongoTemplate.count(statusQuery, NJGHReservationSubOrderCode.class);
            long totalCount = mongoTemplate.count(totalQuery, NJGHReservationSubOrderCode.class);
            return new long[]{statusCount, totalCount};
        } finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 批量更新某子单下未终结状态的码记录（跳过已核销/已取消/已退款等终态）
     *
     * @param subOrderId 子单ID
     * @param newStatus   新状态
     * @param cancelTime  取消时间（可为 null）
     * @param refundTime  退款时间（可为 null）
     */
    public void updateActiveStatusBySubOrderId(Long subOrderId, Integer newStatus,
                                                 LocalDateTime cancelTime, LocalDateTime refundTime) {
        Criteria criteria = Criteria.where("SubOrderId").is(subOrderId)
                .and("IsDel").ne(true)
                .and("Status").nin(
                        NJGHOrderStatusEnum.VERIFIED.getCode(),
                        NJGHOrderStatusEnum.CANCELLED.getCode(),
                        NJGHOrderStatusEnum.CANCELLED_PAYMENT.getCode(),
                        NJGHOrderStatusEnum.REFUNDED.getCode(),
                        NJGHOrderStatusEnum.EXPIRED.getCode()
                );
        Query query = new Query(criteria);
        Update update = new Update().set("Status", newStatus);
        if (cancelTime != null) {
            update.set("CancelTime", cancelTime);
        }
        if (refundTime != null) {
            update.set("RefundTime", refundTime);
        }
        mongoTemplate.updateMulti(query, update, NJGHReservationSubOrderCode.class);
    }
}