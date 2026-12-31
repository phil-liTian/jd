package com.jd.mallcoo.custom.contract.dto.zhaoshang;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-21
 */
public class EntranceGuardConfigDto {
    /**
     * 使用指南标题
     */
    @ApiModelProperty(value = "使用指南标题",name = "UsageGuideTitle")
    @JsonProperty("UsageGuideTitle")
    private  String usageGuideTitle;

    /**
     * 使用指南内容
     */
    @ApiModelProperty(value = "使用指南内容",name = "UsageGuideContent")
    @JsonProperty("UsageGuideContent")
    private  String usageGuideContent;

    /**
     * 协议标题
     */
    @JsonProperty("AgreementTitle")
    @ApiModelProperty(value = "协议标题",name = "AgreementTitle")
    private  String agreementTitle;
    /**
     * 协议内容
     */
    @JsonProperty("AgreementContent")
    @ApiModelProperty(value = "协议内容",name = "AgreementContent")
    private  String agreementContent;
    /**
     * 通道名称
     */
    @JsonProperty("ChannelName")
    @ApiModelProperty(value = "通道名称",name = "ChannelName")
    private String channelName;

    /**
     * 对应第三方通道号
     */
    @JsonProperty("ChannelID")
    @ApiModelProperty(value = "对应第三方通道号",name = "ChannelID")
    private String channelId;

    /**
     * 需要积分
     */
    @JsonProperty("NeedBonus")
    @ApiModelProperty(value = "需要积分",name = "NeedBonus")
    private boolean needBonus;
    /**
     * 所需积分值
     */
    @JsonProperty("Bonus")
    @ApiModelProperty(value = "所需积分值",name = "Bonus")
    private double bonus ;
    /**
     * 打开次数限制
     */
    @JsonProperty("OpenLimitByDay")
    @ApiModelProperty(value = "打开次数限制",name = "OpenLimitByDay")
    private  Integer openLimitByDay;
    /**
     * 是否授权协议
     */
    @JsonProperty("IsAgreementAuto")
    @ApiModelProperty(value = "是否授权协议",name = "IsAgreementAuto")
    private  boolean hasAgreementAuto;

    public boolean isHasAgreementAuto() {
        return hasAgreementAuto;
    }

    public void setHasAgreementAuto(boolean hasAgreementAuto) {
        this.hasAgreementAuto = hasAgreementAuto;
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

    public double getBonus() {
        return bonus;
    }

    public void setBonus(double bonus) {
        this.bonus = bonus;
    }

    public Integer getOpenLimitByDay() {
        return openLimitByDay;
    }

    public void setOpenLimitByDay(Integer openLimitByDay) {
        this.openLimitByDay = openLimitByDay;
    }
}
