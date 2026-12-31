package com.jd.mallcoo.custom.mp.contract.dto.zhaoshang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 */
public class DoorConfigDto {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private  int mallId;
    /**
     * ID
     */
    @JsonProperty("Id")
    private  int id;
    /**
     * 使用指南标题
     */
    @JsonProperty("UsageGuideTitle")
    private  String usageGuideTitle;

    /**
     * 使用指南内同
     */
    @JsonProperty("UsageGuideContent")
    private  String usageGuideContent;

    /**
     * 协议标题
     */
    @JsonProperty("AgreementTitle")
    private  String agreementTitle;
    /**
     * 协议内容
     */
    @JsonProperty("AgreementContent")
    private  String agreementContent;
    /**
     * 通道名称
     */
    @JsonProperty("ChannelName")
    private String channelName;

    /**
     * 对应第三方通道号
     */
    @JsonProperty("ChannelID")
    private String channelId;

    /**
     * 需要积分
     */
    @JsonProperty("NeedBonus")
    private boolean needBonus;
    /**
     * 所需积分值
     */
    @JsonProperty("Bonus")
    private Double bonus ;
    /**
     * 打开次数限制
     */
    @JsonProperty("OpenLimitByDay")
    private  Integer openLimitByDay;

    /**
     * 记录更新者用户名
     */
    @JsonProperty("Updator")
    private String updator;

    /**
     * 记录更新时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public int getMallId() {
        return mallId;
    }

    public void setMallId(int mallId) {
        this.mallId = mallId;
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getUsageGuideTitle() {
        return usageGuideTitle;
    }

    public void setUsageGuideTitle(String usageGuideTitle) {
        this.usageGuideTitle = usageGuideTitle;
    }

    public String getUsageGuideContent() {
        return usageGuideContent;
    }

    public void setUsageGuideContent(String usageGuideContent) {
        this.usageGuideContent = usageGuideContent;
    }

    public String getAgreementTitle() {
        return agreementTitle;
    }

    public void setAgreementTitle(String agreementTitle) {
        this.agreementTitle = agreementTitle;
    }

    public String getAgreementContent() {
        return agreementContent;
    }

    public void setAgreementContent(String agreementContent) {
        this.agreementContent = agreementContent;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public String getChannelId() {
        return channelId;
    }

    public void setChannelId(String channelId) {
        this.channelId = channelId;
    }

    public boolean isNeedBonus() {
        return needBonus;
    }

    public void setNeedBonus(boolean needBonus) {
        this.needBonus = needBonus;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public Integer getOpenLimitByDay() {
        return openLimitByDay;
    }

    public void setOpenLimitByDay(Integer openLimitByDay) {
        this.openLimitByDay = openLimitByDay;
    }
}
