package com.jd.mallcoo.custom.core.repository.mongo.njgh;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.njgh.NJGHReservationOrder;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 南京光环来宾楼 - 预约订单 Repository（C端）
 *
 * @author liuxiaoqing45
 */
@Repository
public class NJGHReservationOrderRepository extends BaseIDRepository<NJGHReservationOrder> {

    /**
     * 按 _id 查询未删除的主单
     *
     * @param orderId 主单ID
     * @return 主单实体，未找到返回 null
     */
    public NJGHReservationOrder findById(Long orderId) {
        Query query = new Query(Criteria.where("_id").is(orderId).and("IsDel").ne(true));
        return mongoTemplate.findOne(query, NJGHReservationOrder.class);
    }

    /**
     * 更新主单状态
     *
     * @param orderId   主单ID
     * @param newStatus 新状态
     */
    public void updateStatus(Long orderId, Integer newStatus) {
        Query query = new Query(Criteria.where("_id").is(orderId));
        Update update = new Update().set("OrderStatus", newStatus);
        mongoTemplate.updateFirst(query, update, NJGHReservationOrder.class);
    }

    /**
     * 更新主单状态及退款信息
     *
     * @param orderId      主单ID
     * @param newStatus    新状态
     * @param refundAmount 退款总金额
     * @param refundTime   最近退款时间
     */
    public void updateStatusWithRefund(Long orderId, Integer newStatus, BigDecimal refundAmount, LocalDateTime refundTime) {
        Query query = new Query(Criteria.where("_id").is(orderId));
        Update update = new Update()
                .set("OrderStatus", newStatus)
                .set("RefundAmount", refundAmount)
                .set("RefundTime", refundTime);
        mongoTemplate.updateFirst(query, update, NJGHReservationOrder.class);
    }
}