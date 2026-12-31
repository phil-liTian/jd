package com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 * 门禁配置
 */
@Document(collection = "ZSDoorConfig")
public class DoorConfig extends BaseMallIdEntity {
    /**
     * 使用指南标题
     */
    @Field("UsageGuideTitle")
    private  String usageGuideTitle;

    /**
     * 使用指南内同
     */
    @Field("UsageGuideContent")
    private  String usageGuideContent;

    /**
     * 协议标题
     */
    @Field("AgreementTitle")
    private  String agreementTitle;
    /**
     * 协议内容
     */
    @Field("AgreementContent")
    private  String agreementContent;
    /**
     * 通道名称
     */
    @Field("ChannelName")
    private String channelName;

    /**
     * 对应第三方通道号
     */
    @Field("ChannelID")
    private String channelId;

    /**
     * 需要积分
     */
    @Field("NeedBonus")
    private boolean needBonus;
    /**
     * 所需积分值
     */
    @Field("Bonus")
    private Double bonus ;
    /**
     * 打开次数限制
     */
    @Field("OpenLimitByDay")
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
