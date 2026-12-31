package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.*;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
public class ConsBonusHistoryDetail extends ConsBonusHistory {
    /**
     * 昵称
     */
    private String nickName;
    /**
     * 姓名
     */
    private String userName;
    /**
     * 消费时卡等级名称
     */
    private String cardTitle;
    /**
     * 当前卡等级id
     */
    private Long currentCardTypeId;
    /**
     * 当前卡等级名称
     */
    private String currentCardTitle;
    /**
     * 商品列表
     */
    private List<ConsumeSku> consumeSkus;
    /**
     * 消费支付信息列表
     */
    private List<ConsumePay> consumePays;
    /**
     * 消费优惠列表
     */
    private List<ConsumePromotion> consumePromotions;
    /**
     * 退货退积分列表
     */
    private List<ReturnBonusHistory> returnBonusHistories;

    /**
     * 退货退积分支付信息列表
     */
    private List<ReturnConsumePay> returnConsumePays;

    /**
     * 购物小票列表
     */
    private List<String> consumePhotoList;

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Long getCurrentCardTypeId() {
        return currentCardTypeId;
    }

    public void setCurrentCardTypeId(Long currentCardTypeId) {
        this.currentCardTypeId = currentCardTypeId;
    }

    public String getCurrentCardTitle() {
        return currentCardTitle;
    }

    public void setCurrentCardTitle(String currentCardTitle) {
        this.currentCardTitle = currentCardTitle;
    }

    public List<ConsumeSku> getConsumeSkus() {
        return consumeSkus;
    }

    public void setConsumeSkus(List<ConsumeSku> consumeSkus) {
        this.consumeSkus = consumeSkus;
    }

    public List<ConsumePay> getConsumePays() {
        return consumePays;
    }

    public void setConsumePays(List<ConsumePay> consumePays) {
        this.consumePays = consumePays;
    }

    public List<ConsumePromotion> getConsumePromotions() {
        return consumePromotions;
    }

    public void setConsumePromotions(List<ConsumePromotion> consumePromotions) {
        this.consumePromotions = consumePromotions;
    }

    public List<ReturnBonusHistory> getReturnBonusHistories() {
        return returnBonusHistories;
    }

    public void setReturnBonusHistories(List<ReturnBonusHistory> returnBonusHistories) {
        this.returnBonusHistories = returnBonusHistories;
    }

    public List<String> getConsumePhotoList() {
        return consumePhotoList;
    }

    public void setConsumePhotoList(List<String> consumePhotoList) {
        this.consumePhotoList = consumePhotoList;
    }

    public List<ReturnConsumePay> getReturnConsumePays() {
        return this.returnConsumePays;
    }

    public void setReturnConsumePays(List<ReturnConsumePay> returnConsumePays) {
        this.returnConsumePays = returnConsumePays;
    }
}
