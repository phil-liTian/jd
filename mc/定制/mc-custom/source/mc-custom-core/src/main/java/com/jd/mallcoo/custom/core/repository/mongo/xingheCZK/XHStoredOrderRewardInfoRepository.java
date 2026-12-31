package com.jd.mallcoo.custom.core.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.core.client.coupon.dto.GetRuleListByIDReponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHRewardRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrderRewardInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredValueCard;
import com.mongodb.bulk.BulkWriteResult;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class XHStoredOrderRewardInfoRepository extends BaseStringRepository<XHStoredOrderRewardInfo> {


    public void upsertOrderReward(List<XHStoredOrder> orderList, List<XHRewardRecord> rewardRecordList, List<GetRuleListByIDReponse> couponList, List<XHStoredValueCard> cardList){

        BulkOperations bulkOps = mongoTemplate.bulkOps(BulkOperations.BulkMode.UNORDERED, XHStoredOrderRewardInfo.class);

        for (XHStoredOrder order : orderList) {
            Query query = new Query(Criteria.where("OrderNo").is(order.getOrderNo()));
            Update update = new Update();
            update.set("MallID", order.getMallid());
            update.set("OrderNo", order.getOrderNo());
            update.set("OrderTime", order.getCreateTime());
            update.set("CardActivityID", order.getCardActivityID());
            update.set("CardActivityTitle", order.getCardActivityTitle());
            update.set("CardName", order.getCardName());
            update.set("UserID", order.getUserID());
            update.set("CardNo", order.getCardNo());
            update.set("Mobile", order.getMobile());
            update.set("DisplayAmount", order.getDisplayAmount());
            update.set("PayAmount", order.getPayAmount());
            update.set("PurchasePromotion", order.getPurchasePromotion());
            update.set("DeductionAmount", order.getDeductionAmount());
            update.set("Num", order.getNum());
            update.set("OrderAmount", order.getOrderAmount());
            Double bonus = 0D;
            Double couponAmount = 0D;
            Double storedCardAmount = 0D;
            List<XHStoredOrderRewardInfo.RewardCoupon> rewardCoupons = new ArrayList<>();
            List<XHStoredOrderRewardInfo.RewardStoredCard> rewardStoredCards = new ArrayList<>();
            List<XHRewardRecord> rewardInfos = rewardRecordList.stream().filter(xhRewardRecord -> xhRewardRecord.getOrderNo().equals(order.getOrderNo())).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(rewardInfos)){
                for (XHRewardRecord rewardRecord : rewardInfos ) {
                    if(rewardRecord.getType().equals(1)){
                        //积分
                        bonus += rewardRecord.getBonus();
                    }else if(rewardRecord.getType().equals(2)){
                        //券
                        GetRuleListByIDReponse couponInfo = couponList.stream().filter(x -> x.RuleID.equals(rewardRecord.getRuleID())).findFirst().orElse(null);
                        if(couponInfo != null){
                            var rewardCoupon = new XHStoredOrderRewardInfo.RewardCoupon();
                            rewardCoupon.setRuleID(couponInfo.RuleID);
                            rewardCoupon.setCouponName(couponInfo.Name);
                            rewardCoupon.setReduceMoney(couponInfo.ReduceMoney);
                            rewardCoupon.setSingleCosts(couponInfo.SingleCosts);
                            rewardCoupons.add(rewardCoupon);

                            couponAmount += couponInfo.SingleCosts;
                        }
                    }else if(rewardRecord.getType().equals(3)){
                        //提货卡
                        XHStoredValueCard cardInfo = cardList.stream().filter(x -> x.getId() == rewardRecord.getCardActID()).findFirst().orElse(null);
                        if(cardInfo != null){
                            var rewardCard = new XHStoredOrderRewardInfo.RewardStoredCard();
                            rewardCard.setCardActID(cardInfo.getId());
                            rewardCard.setCardType(cardInfo.getCardType());
                            rewardCard.setStoreCardNo(rewardRecord.getStoreCardNo());
                            rewardCard.setDisplayAmount(cardInfo.getDisplayAmount());
                            rewardStoredCards.add(rewardCard);

                            storedCardAmount += cardInfo.getDisplayAmount().doubleValue();
                        }
                    }
                }
            }
            update.set("CouponList", rewardCoupons);
            update.set("StoredCardList", rewardStoredCards);
            update.set("Bonus", bonus);
            update.set("CouponAmount", couponAmount);
            update.set("StoredCardAmount", storedCardAmount);
            update.set("RewardTotalAmount", couponAmount + storedCardAmount);
            update.set("UpdateTime", LocalDateTime.now());

            // 将更新操作添加到批量操作中，upsert为true表示如果不存在则插入
            bulkOps.upsert(query, update);
        }
        // 执行批量操作
        BulkWriteResult result = bulkOps.execute();
        // 可以根据需要处理结果
        System.out.println("Modified count: " + result.getModifiedCount());

    }



}
