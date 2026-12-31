package com.jd.mallcoo.open.model.mongo.open.entity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 开发者订阅通知关联关系表
 *
 * @author zhangzhiheng19
 */
@Document(collection = "AppNotify")
public class AppNotify extends EntityBase {

    /**
     * 应用id
     */
    @Field("AppID")
    private String appId;

    /**
     * 通知业务id
     */
    @Field("NotifyID")
    private long notifyId;

    /**
     * 回调通知url
     */
    @Field("NotifyUrl")
    private String notifyUrl;

    public String getAppId() {
        return this.appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public long getNotifyId() {
        return this.notifyId;
    }

    public void setNotifyId(long notifyId) {
        this.notifyId = notifyId;
    }

    public String getNotifyUrl() {
        return this.notifyUrl;
    }

    public void setNotifyUrl(String notifyUrl) {
        this.notifyUrl = notifyUrl;
    }
}
