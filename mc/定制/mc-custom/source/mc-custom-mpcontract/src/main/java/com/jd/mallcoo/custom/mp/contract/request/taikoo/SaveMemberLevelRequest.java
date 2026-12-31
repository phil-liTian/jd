package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 15:53
 * @Desc
 */
public class SaveMemberLevelRequest extends BaseMallIDRequest {
    /**
     * 商户Id
     */
    private long shopId;

    /**
     * 所属商场ID
     */
    private Long relatedMallId;

    /**
     * 所属商场
     */
    private String relatedMallCode;


    /**
     * 所属商场名称
     */
    private String relatedMallName;

    /**
     * 积分通兑比
     */
    private double exchangeRate;

    /**
     * 积分兑换是否允许退回
     */
    private boolean refundable;

    /**
     * 会员卡级别id(自动生成)
     */
    private String cardLevelId;

    /**
     * 会员卡级别编码
     */
    private String cardTypeCode;

    /**
     * 会员卡级别名称
     */
    private String cardTypeName;

    /**
     * 权重
     */
    private int weight = 0;

    /**
     * 联系电话
     */
    private List<String> contractMobiles;

    public Long getRelatedMallId() {
        return relatedMallId;
    }

    public void setRelatedMallId(Long relatedMallId) {
        this.relatedMallId = relatedMallId;
    }
    /**
     * 联系邮箱
     */
    private List<String> contractEmails;

    public List<String> getContractMobiles() {
        return contractMobiles;
    }

    public void setContractMobiles(List<String> contractMobiles) {
        this.contractMobiles = contractMobiles;
    }

    public String getCardLevelId() {
        return cardLevelId;
    }

    public void setCardLevelId(String cardLevelId) {
        this.cardLevelId = cardLevelId;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getRelatedMallCode() {
        return relatedMallCode;
    }

    public void setRelatedMallCode(String relatedMallCode) {
        this.relatedMallCode = relatedMallCode;
    }


    public String getCardTypeCode() {
        return cardTypeCode;
    }

    public void setCardTypeCode(String cardTypeCode) {
        this.cardTypeCode = cardTypeCode;
    }

    public String getCardTypeName() {
        return cardTypeName;
    }

    public void setCardTypeName(String cardTypeName) {
        this.cardTypeName = cardTypeName;
    }

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    public double getExchangeRate() {
        return exchangeRate;
    }

    public void setExchangeRate(double exchangeRate) {
        this.exchangeRate = exchangeRate;
    }

    public boolean isRefundable() {
        return refundable;
    }

    public void setRefundable(boolean refundable) {
        this.refundable = refundable;
    }

    public String getRelatedMallName() {
        return relatedMallName;
    }

    public void setRelatedMallName(String relatedMallName) {
        this.relatedMallName = relatedMallName;
    }

    public List<String> getContractEmails() {
        return contractEmails;
    }

    public void setContractEmails(List<String> contractEmails) {
        this.contractEmails = contractEmails;
    }
}
