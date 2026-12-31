package com.jd.paas.custom.service.core.repository.mongo;

import com.jd.paas.custom.common.enums.CouponVerificationOrderStatusEnum;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.pos.CouponVerificationOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * @Author penghaiqing3
 * @Date 2025/6/5
 * @Desc 券核销单仓库
 */
@Repository
public class CouponVerificationOrderRepository extends GrandJoyBaseRepository<CouponVerificationOrder, Long> {
    
    /**
     * 根据核销单号和订单号查询核销单
     *
     * @param mallId 商场ID
     * @param verifyNo 核销单号
     * @param orderNo 订单号
     * @return 核销单
     */
    public CouponVerificationOrder findByVerifyNoAndOrderNo(Long mallId, String verifyNo, String orderNo) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("MallID").is(mallId)
                .and("orderNo").is(orderNo);
        if(StringUtils.isNotBlank(verifyNo))
        {
            criteria.and("verificationNo").is(verifyNo);
        }
        return get(new Query(criteria));
    }

    /**
     * 根据订单号查询核销单
     *
     * @param mallId 商场ID
     * @param orderNo 订单号
     * @return 核销单
     */
    public CouponVerificationOrder findByOrderNo(Long mallId, String orderNo) {
        Criteria criteria = Criteria.where(DBConst.IS_DEL).is(false)
                .and("MallID").is(mallId)
                .and("orderNo").is(orderNo)
                .and("orderStatus").is(CouponVerificationOrderStatusEnum.VERIFIED.getCode());
        return get(new Query(criteria));
    }

    /**
     * 更新核销单状态
     *
     * @param verificationOrder id
     */
    public void updateStatus(CouponVerificationOrder verificationOrder) {
        Map<String, Object> update = new HashMap<>();
        update.put("orderStatus", verificationOrder.getOrderStatus());
        update.put("updateTime", LocalDateTime.now());
        update.put("cancelTime", LocalDateTime.now());
        updateOne(verificationOrder.getId(),update);
    }
}
