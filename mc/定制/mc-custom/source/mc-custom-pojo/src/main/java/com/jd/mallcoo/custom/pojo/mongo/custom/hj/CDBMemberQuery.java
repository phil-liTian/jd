package com.jd.mallcoo.custom.pojo.mongo.custom.hj;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 荟聚充电宝
 */
@Document(collection = "CDBMemberQuery")
public class CDBMemberQuery extends BaseMallIdEntity {

    @Field(value = "AppId")
    private String appId;

    @Field(value = "AppName")
    private String appName;
    @Field(value = "Time")
    private LocalDateTime time;
    @Field(value = "CardNo")
    private String cardNo;
    @Field(value = "Mobile")
    private String mobile;
    @Field(value = "UserId")
    private Long userId;

    public String getAppName() {
        return appName;
    }

    public void setAppName(String appName) {
        this.appName = appName;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public LocalDateTime getTime() {
        return time;
    }

    public void setTime(LocalDateTime time) {
        this.time = time;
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

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
