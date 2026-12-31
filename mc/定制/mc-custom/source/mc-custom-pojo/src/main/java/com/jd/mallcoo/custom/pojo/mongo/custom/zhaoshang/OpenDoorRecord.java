package com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 * 开门记录
 */
@Document(collection = "ZSOpenDoorRecord")
public class OpenDoorRecord  extends BaseIDEntity {


    /**
     * 配置ID
     */
    @Field("ConfigId")
    private  long configId;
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
     * 所需积分值
     */
    @Field("Bonus")
    private Double bonus ;


    @Field("Logs")
    private List<ConciseOperateLog> logs;

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }

    public long getConfigId() {
        return configId;
    }

    public void setConfigId(long configId) {
        this.configId = configId;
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

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }
}
