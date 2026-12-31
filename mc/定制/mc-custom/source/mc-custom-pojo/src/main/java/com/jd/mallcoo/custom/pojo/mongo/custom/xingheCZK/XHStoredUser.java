package com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 星河 提货卡 主卡开卡-用户表
 */
@Document(collection = "XHStoredUser")
public class XHStoredUser extends BaseIDEntity {

    /**
     * 类型
     * 1：新用户-开卡
     * 2：老用户-绑卡
     */
    @Field(value = "UserType")
    private Integer userType;

    /**
     * UserID
     */
    @Field(value = "UserID")
    private long userID;


    /**
     * 会员手机号
     */
    @Field(value = "Mobile")
    private String mobile;


    /**
     * 修改密码类型
     * 1：找回密码
     * 2：短信验证码修改密码
     * 3：原密码修改密码
     */
    @Field(value = "ChangeType")
    private Integer changeType;


    /**
     * 密码/ 考虑加密一下存在数据库
     */
    @Field(value = "CardPwd")
    private String cardPwd;


    /**
     * 显示余额
     */
    @Field(value = "ShowBalance")
    private Boolean showBalance;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<ConciseOperateLog> logs;


    public Integer getChangeType() {
        return changeType;
    }

    public void setChangeType(Integer changeType) {
        this.changeType = changeType;
    }

    public Integer getUserType() {
        return userType;
    }

    public void setUserType(Integer userType) {
        this.userType = userType;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardPwd() {
        return cardPwd;
    }

    public void setCardPwd(String cardPwd) {
        this.cardPwd = cardPwd;
    }

    public Boolean getShowBalance() {
        return showBalance;
    }

    public void setShowBalance(Boolean showBalance) {
        this.showBalance = showBalance;
    }

    public List<ConciseOperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<ConciseOperateLog> logs) {
        this.logs = logs;
    }
}
