package com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 * 协议授权记录
 */
@Document(collection = "ZSAgreementAutoRecord")
public class AgreementAutoRecord extends BaseIDEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private  long userId;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private  String cardNo;
    /**
     * 手机号
     */
    @Field("Mobile")
    private  String mobile;
    /**
     * 配置ID
     */
    @Field("ConfigId")
    private long configId;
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
     * 协议内容
     */
    @Field("AgreementContent")
    private  String agreementContent;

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

    public String getAgreementContent() {
        return agreementContent;
    }

    public void setAgreementContent(String agreementContent) {
        this.agreementContent = agreementContent;
    }

    public long getConfigId() {
        return configId;
    }

    public void setConfigId(long configId) {
        this.configId = configId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
