package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.AutoListenerProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-04-10
 */
@Document(collection = "GreenWeChatData")
public class GreenWeChatData extends AutoListenerProperty {
    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_CUSTOMV2, sequenceTable = "_Sequence")
    private String id;
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 集团ID
     */
    @Field(value = "GroupId")
    private Long groupId;
    /**
     * 经度
     */
    @Field(value = "Longitude")
    private double longitude;
    /**
     * 纬度
     */
    @Field(value = "Latitude")
    private double latitude;
    /**
     *当前步数
     */
    @Field(value = "Step")
    private long  step;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;
    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public double getLongitude() {
        return longitude;
    }

    public void setLongitude(double longitude) {
        this.longitude = longitude;
    }

    public double getLatitude() {
        return latitude;
    }

    public void setLatitude(double latitude) {
        this.latitude = latitude;
    }

    public long getStep() {
        return step;
    }

    public void setStep(long step) {
        this.step = step;
    }
}
