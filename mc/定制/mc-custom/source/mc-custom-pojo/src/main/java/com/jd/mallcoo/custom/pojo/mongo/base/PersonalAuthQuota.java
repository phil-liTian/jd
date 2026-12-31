package com.jd.mallcoo.custom.pojo.mongo.base;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 身份校验配额表
 */
@Document(collection = "PersonalAuthQuota")
public class PersonalAuthQuota extends BaseStringEntity{

    /**
     * 应用id
     */
    private String appId;

    /**
     * 总额度
     */
    private long totalQuota;

    /**
     * 已使用额度
     */
    private long usedQuota;

    /**
     * 剩余额度
     */
    private long remainQuota;

    /**
     * 额度创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 额度更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public long getTotalQuota() {
        return totalQuota;
    }

    public void setTotalQuota(long totalQuota) {
        this.totalQuota = totalQuota;
    }

    public long getUsedQuota() {
        return usedQuota;
    }

    public void setUsedQuota(long usedQuota) {
        this.usedQuota = usedQuota;
    }

    public long getRemainQuota() {
        return remainQuota;
    }

    public void setRemainQuota(long remainQuota) {
        this.remainQuota = remainQuota;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
