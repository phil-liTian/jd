package com.jd.mallcoo.custom.mp.contract.dto.taikoo;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdDto;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.TglCardLevelDto;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/1/8 14:12
 * @Desc TODO
 */
public class MemberLevelDto extends BaseIdDto {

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
    /**
     * 联系邮箱
     */
    private List<String> contractEmails;

    public List<String> getContractEmails() {
        return contractEmails;
    }

    public void setContractEmails(List<String> contractEmails) {
        this.contractEmails = contractEmails;
    }

    /**
     * 商场卡级
     */
    private List<TglCardLevelDto> cardConfigList;

    /**
     * 数据状态 1：正常 2:冻结 3:删除
     */
    private int bizStatus;

    public Long getRelatedMallId() {
        return relatedMallId;
    }

    public void setRelatedMallId(Long relatedMallId) {
        this.relatedMallId = relatedMallId;
    }

    public List<String> getContractMobiles() {
        return contractMobiles;
    }

    public void setContractMobiles(List<String> contractMobiles) {
        this.contractMobiles = contractMobiles;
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

    public String getRelatedMallName() {
        return relatedMallName;
    }

    public void setRelatedMallName(String relatedMallName) {
        this.relatedMallName = relatedMallName;
    }

    public String getCardLevelId() {
        return cardLevelId;
    }

    public void setCardLevelId(String cardLevelId) {
        this.cardLevelId = cardLevelId;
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

    public int getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(int bizStatus) {
        this.bizStatus = bizStatus;
    }

    public List<TglCardLevelDto> getCardConfigList() {
        return cardConfigList;
    }

    public void setCardConfigList(List<TglCardLevelDto> cardConfigList) {
        this.cardConfigList = cardConfigList;
    }
}
