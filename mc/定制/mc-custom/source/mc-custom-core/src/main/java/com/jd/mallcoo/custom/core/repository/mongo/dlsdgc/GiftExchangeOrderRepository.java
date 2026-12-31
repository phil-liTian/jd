package com.jd.mallcoo.custom.core.repository.mongo.dlsdgc;

import com.jd.mallcoo.custom.common.enums.dlsdgc.ExchangeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.SendCouponStatusEnum;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftExchangeOrder;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-03-11
 */
@Repository
public class GiftExchangeOrderRepository  extends BaseIDRepository<GiftExchangeOrder> {

    /**
     * 更新状态
     *
     * @param id
     * @param exchangeStatus
     * @param log
     * @return
     */
    public boolean updateStatus(long id, ExchangeStatusEnum exchangeStatus,
                                ReduceFeeStatusEnum reduceFeeStatus, SendCouponStatusEnum sendCouponStatus, OperateLog log) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if (reduceFeeStatus != null) {
            update.set("ReduceFeeStatus", reduceFeeStatus.getCode());
        }
        if (sendCouponStatus != null) {
            update.set("SendCouponStatus", sendCouponStatus.getCode());
        }
        if (exchangeStatus != null) {
            update.set("ExchangeStatus", exchangeStatus.getCode());
        }
        if (log != null) {
            update.push("Logs", log);
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, GiftExchangeOrder.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新券码
     * @return
     */
    public boolean updateCouponVCode(long id, LocalDateTime expiredTime,String vCode){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("CouponExpiredTim", expiredTime);
        update.set("CouponVCode", vCode);
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, GiftExchangeOrder.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 订单是否存在
     * @param activityId
     * @param userId
     * @return
     */
    public boolean existsOrderByUserID(long activityId,long userId)
    {
        Criteria criteria = Criteria.where("ActivityID").is(activityId).and("UserId").is(userId).and("ExchangeStatus").ne(ExchangeStatusEnum.FAILED.getCode());
        return  mongoTemplate.exists(new Query(criteria),GiftExchangeOrder.class);
    }

}
