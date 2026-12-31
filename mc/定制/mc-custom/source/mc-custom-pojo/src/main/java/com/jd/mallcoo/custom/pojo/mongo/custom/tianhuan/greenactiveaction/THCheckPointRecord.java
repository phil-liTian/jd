package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactiveaction;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

@Document(collection = "THCheckPointRecord")
@AutoRepository
public class THCheckPointRecord extends BusinessLongEntity {
    /**
     * 活动id
     */
    @Field("ActiveId")
    private Long activeId;
    @Field("ActiveName")
    private String activeName;
    /**
     * 打卡点位id
     */
    @Field("PointId")
    private String pointId;
    @Field("pointName")
    private String pointName;

    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    @Field("Mobile")
    private String mobile;

    public String getActiveName() {
        return activeName;
    }

    public void setActiveName(String activeName) {
        this.activeName = activeName;
    }

    public String getPointName() {
        return pointName;
    }

    public void setPointName(String pointName) {
        this.pointName = pointName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getActiveId() {
        return activeId;
    }

    public void setActiveId(Long activeId) {
        this.activeId = activeId;
    }

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
