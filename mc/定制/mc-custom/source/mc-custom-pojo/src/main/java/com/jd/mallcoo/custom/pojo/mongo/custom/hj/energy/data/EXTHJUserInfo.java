package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 绿能用户信息
 */
@Document(value = "EXTHJUserInfo")
public class EXTHJUserInfo extends BaseIDEntity {

    /**
     * OpenID
     */
    @Field(value = "OpenID")
    private String openID;

    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 激活时间
     * 绿能账户激活时间
     */
    @Field(value = "ActivationTime")
    private String activationTime;

    /**
     * 项目ID
     */
    @Field(value = "ActivityID")
    private String activityID;

    public String getOpenID() {
        return openID;
    }

    public void setOpenID(String openID) {
        this.openID = openID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getActivationTime() {
        return activationTime;
    }

    public void setActivationTime(String activationTime) {
        this.activationTime = activationTime;
    }

    public String getActivityID() {
        return activityID;
    }

    public void setActivityID(String activityID) {
        this.activityID = activityID;
    }
}
