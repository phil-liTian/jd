package com.jd.mallcoo.service.core.repository.order;

import com.jd.mallcoo.pojo.other.SendCouponOrder;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 发券接口订单表 仓储
 */
@Repository
public class SendCouponOrderRepository extends CouponExtBaseRepository<SendCouponOrder, String> {

    /**
     * 验证发券接口中每张券是否重复发放
     *
     * @param id     主键ID（调用方自己生成，全局唯一）
     * @param mallID 商场ID
     * @param userID 用户ID
     * @param traceID 追踪ID【四级渠道ID】
     * @return SendCouponOrder
     */
    public SendCouponOrder checkRepeat(String id, long mallID, long userID, String traceID) {
        SendCouponOrder sendCouponOrder = get(Query.query(Criteria.where("_id").is(id)));
        if (sendCouponOrder != null) {
            return sendCouponOrder;
        }

        try {
            sendCouponOrder = new SendCouponOrder();
            sendCouponOrder.setId(id);
            sendCouponOrder.setMallID(mallID);
            sendCouponOrder.setUserID(userID);
            sendCouponOrder.setTraceID(traceID);
            sendCouponOrder.setCreateTime(LocalDateTime.now());
            insert(sendCouponOrder);
        } catch (Exception e) {
            // 报错表示数据已存在，触发了主键索引，所以再查询一次
            sendCouponOrder = get(Query.query(Criteria.where("_id").is(id)));
        }

        return sendCouponOrder;
    }

    /**
     * 根据ID获取
     *
     * @param id
     * @return SendCouponOrder
     */
    public SendCouponOrder getByID(String id) {
        return get(Query.query(Criteria.where("_id").is(id)));
    }
}
