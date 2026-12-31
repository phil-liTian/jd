package com.jd.mallcoo.custom.mp.contract.request.zhaoshang;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 */
public class UpdateDoorConfigRequest extends BaseIdRequest {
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
    private double bonus ;
    /**
     * 打开次数限制
     */
    @JsonProperty("OpenLimitByDay")
    private  Integer openLimitByDay;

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
