package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 11:11
 * @Desc 积分兑券-会员等级配置
 */

@Document(collection = "TglMemberLevelConfig")
public class TglMemberLevelConfig extends BaseMallIdEntity {

    /**
     * 商户Id
     */
    private long shopId;

    /**
     * 商户编码
     */
    private String shopName;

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
     * 积分通兑比(1项目积分可兑换集团积分)
     */
    private double exchangeRate;

    /**
     * 积分兑换是否允许退回
     */
    private boolean refundable;

    /**
     * 会员卡级别
     */
    private List<TglCardLevelEntity> memberLevels;

    /**
     * 联系电话
     */
    private List<String> contractMobiles;

    /**
     * 联系邮箱
     */
    private List<String> contractEmails;


    public Long getRelatedMallId() {
        return relatedMallId;
    }

    public void setRelatedMallId(Long relatedMallId) {
        this.relatedMallId = relatedMallId;
    }

    public String getRelatedMallCode() {
        return relatedMallCode;
    }

    public void setRelatedMallCode(String relatedMallCode) {
        this.relatedMallCode = relatedMallCode;
    }

    public String getRelatedMallName() {
        return relatedMallName;
    }

    public void setRelatedMallName(String relatedMallName) {
        this.relatedMallName = relatedMallName;
    }

    public List<TglCardLevelEntity> getMemberLevels() {
        return memberLevels;
    }

    public void setMemberLevels(List<TglCardLevelEntity> memberLevels) {
        this.memberLevels = memberLevels;
    }

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public List<String> getContractMobiles() {
        return contractMobiles;
    }

    public void setContractMobiles(List<String> contractMobiles) {
        this.contractMobiles = contractMobiles;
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
    public List<String> getContractEmails() {
        return contractEmails;
    }

    public void setContractEmails(List<String> contractEmails) {
        this.contractEmails = contractEmails;
    }
}
