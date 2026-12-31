package com.jd.mallcoo.custom.pojo.mongo.custom.chongbang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2024-06-06
 */
@Document(collection = "ChongBangMember")
public class ChongBangMember extends BaseIDEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile ;

    /**
     * 是否注销
     */
    @Field("IsLogout")
    private String hasLogout;
    /**
     * 注销时间
     */
    @Field("LogoutTime")
    private String logoutTime;

    /**
     * 注销类型
     * -1:没有注销过
     * 0：1年以前
     * 1：1年以内
     */
    @Field("LogoutType")
    private int logoutType;
    /**
     * 获取是否注销备注
     */
    @Field("LogoutMessage")
    private String logoutMessage;
    /**
     * 是否推送
     */
    @Field("IsPush")
    private boolean hasPush;
    /**
     * 是否推送备注
     */
    @Field("PushMessage")
    private String pushMessage;

    public int getLogoutType() {
        return logoutType;
    }

    public void setLogoutType(int logoutType) {
        this.logoutType = logoutType;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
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

    public String getHasLogout() {
        return hasLogout;
    }

    public void setHasLogout(String hasLogout) {
        this.hasLogout = hasLogout;
    }

    public String getLogoutTime() {
        return logoutTime;
    }

    public void setLogoutTime(String logoutTime) {
        this.logoutTime = logoutTime;
    }

    public String getLogoutMessage() {
        return logoutMessage;
    }

    public void setLogoutMessage(String logoutMessage) {
        this.logoutMessage = logoutMessage;
    }

    public boolean isHasPush() {
        return hasPush;
    }

    public void setHasPush(boolean hasPush) {
        this.hasPush = hasPush;
    }

    public String getPushMessage() {
        return pushMessage;
    }

    public void setPushMessage(String pushMessage) {
        this.pushMessage = pushMessage;
    }
}
