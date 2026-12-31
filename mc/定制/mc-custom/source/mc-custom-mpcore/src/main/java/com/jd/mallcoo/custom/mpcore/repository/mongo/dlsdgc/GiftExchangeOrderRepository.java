package com.jd.mallcoo.custom.mpcore.repository.mongo.dlsdgc;

import com.jd.mallcoo.custom.common.enums.dlsdgc.ExchangeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.SendCouponStatusEnum;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.GiftExchangeOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftExchangeOrderResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.dlsdgc.GiftExchangeOrder;

import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class GiftExchangeOrderRepository extends BaseIDRepository<GiftExchangeOrder> {


    public GiftExchangeOrder getGiftExchangeOrder(long aid) {
        GiftExchangeOrder entity = GiftExchangeOrder.CreateEntity(GiftExchangeOrder.class);
        entity.setId(aid);
        return queryById(entity);
    }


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
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, GiftExchangeOrder.class);
        return updateResult.getModifiedCount() > 0;
    }

    /**
     * 更新券码
     * @return
     */
    public boolean updateCouponVCode(long id, LocalDateTime expiredTime, String vCode){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("CouponExpiredTim", expiredTime);
        update.set("CouponVCode", vCode);
        var updateResult = mongoTemplate.updateFirst(new Query(criteria), update, GiftExchangeOrder.class);
        return updateResult.getModifiedCount() > 0;
    }


    public Pager<GiftExchangeOrderResponse> qryGiftExchangeOrderListPage(GiftExchangeOrderListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        //类型  展示时间  标题名称
        if (StringUtils.isNotEmpty(req.getActivityName())) {
            criteria.and("ActivityName").regex(".*" + req.getActivityName() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getGiftName())) {
            criteria.and("GiftName").regex(".*" + req.getGiftName() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getCouponName())) {
            criteria.and("CouponName").regex(".*" + req.getCouponName() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getMemberCard())) {
            criteria.and("MemberCard").is(req.getMemberCard());
        }

        Criteria endTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getTimeStart())) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("ExchangeTime").gte(DateTimeUtil.parse(req.getTimeStart()));
        }
        Criteria startTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getTimeEnd())) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("ExchangeTime").lte(DateTimeUtil.parse(req.getTimeEnd()));
        }
        criteria.andOperator(endTime, startTime);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GiftExchangeOrderResponse.class);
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
