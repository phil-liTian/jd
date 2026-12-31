package com.jd.mallcoo.custom.pojo.mongo.custom.zhonghai;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-04-29
 */
@Document(collection = "ZhongHaiOwnerRewardRecord")
public class OwnerRewardRecord extends BaseIDEntity {
    /**
     * 房间号
     */
    @Field(value = "RoomId")
    private String roomId;
    /**
     * 项⽬名称
     */
    @Field(value = "ProjectName")
    private  String projectName;
    /**
     * 签约时间
     */
    @Field(value = "SignDate")
    private  String signDate;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 用户手机号
     */
    @Field(value = "UserMobile")
    private String userMobile;
    /**
     * 领取状态
     */
    @Field(value = "Status")
    private  int status;

    /**
     * 备注
     */
    @Field("Remarks")
    private String remarks;
    /**
     * 数据异常
     */
    @Field("UserId")
    private long userId;

    /**
     * 标签ID
     */
    @Field("TagId")
    private String tagId;
    /**
     * 标签备注
     */
    @Field("TagRemarks")
    private  String tagRemarks;

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }

    public String getTagId() {
        return tagId;
    }

    public void setTagId(String tagId) {
        this.tagId = tagId;
    }

    public String getTagRemarks() {
        return tagRemarks;
    }

    public void setTagRemarks(String tagRemarks) {
        this.tagRemarks = tagRemarks;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public String getRoomId() {
        return roomId;
    }

    public void setRoomId(String roomId) {
        this.roomId = roomId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getSignDate() {
        return signDate;
    }

    public void setSignDate(String signDate) {
        this.signDate = signDate;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
