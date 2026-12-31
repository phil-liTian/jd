package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 兑换记录
 */
@Document(collection = "HJExchangeDetail")
public class HJExchangeDetail extends BaseIDEntity {


    /**
     * 订单编号
     * 兑换编号
     */
    @Field(value = "ExchangeNo")
    private String exchangeNo;

    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 兑换类型
     * ExchangeTypeEnum
     */
    @Field(value = "ExchangeType")
    private Integer exchangeType;

    /**
     * 兑换内容
     */
    @Field(value = "ExchangeContent")
    private String exchangeContent;

    /**
     * 能量值
     */
    @Field(value = "EnergyValue")
    private Integer energyValue;

    /**
     * 兑换值
     */
    @Field(value = "ExchangeValue")
    private Double exchangeValue;

    /**
     * 兑换时间
     */
    @Field(value = "ExchangeTime")
    private LocalDateTime exchangeTime;


    /**
     * 兑换状态
     */
    @Field(value = "ExchangeStatus")
    private Integer exchangeStatus;

    /**
     * 数据来源
     * EnergyDataSourceEnum
     */
    @Field(value = "DataSource")
    private Integer dataSource;

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public String getExchangeNo() {
        return exchangeNo;
    }

    public void setExchangeNo(String exchangeNo) {
        this.exchangeNo = exchangeNo;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getExchangeType() {
        return exchangeType;
    }

    public void setExchangeType(Integer exchangeType) {
        this.exchangeType = exchangeType;
    }

    public String getExchangeContent() {
        return exchangeContent;
    }

    public void setExchangeContent(String exchangeContent) {
        this.exchangeContent = exchangeContent;
    }

    public Integer getEnergyValue() {
        return energyValue;
    }

    public void setEnergyValue(Integer energyValue) {
        this.energyValue = energyValue;
    }

    public Double getExchangeValue() {
        return exchangeValue;
    }

    public void setExchangeValue(Double exchangeValue) {
        this.exchangeValue = exchangeValue;
    }

    public LocalDateTime getExchangeTime() {
        return exchangeTime;
    }

    public void setExchangeTime(LocalDateTime exchangeTime) {
        this.exchangeTime = exchangeTime;
    }

    public Integer getExchangeStatus() {
        return exchangeStatus;
    }

    public void setExchangeStatus(Integer exchangeStatus) {
        this.exchangeStatus = exchangeStatus;
    }
}
