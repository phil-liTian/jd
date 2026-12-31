package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 拼团信息表
 */
@Document(collection = "GroupFound")
public class GroupFound extends IncBaseEntity {


    /**
     * 团购Id
     */
    @Field("TuanId")
    private long tuanId;

    /**
     * 团购名称
     */
    @Field("TuanName")
    private String tuanName;

    /**
     * 成团人数
     */
    @Field("GroupPeopleNumber")
    private int groupPeopleNumber;

    /**
     * 参团人数
     */
    @Field("OfferedNumber")
    private int offeredNumber;

    /**
     * 是否有拼主价
     */
    @Field("HasMasterPriceType")
    private Integer hasMasterPriceType;

    /**
     * 拼团状态
     */
    @Field("GroupStatus")
    private Integer groupStatus;

    /**
     * 拼团成功时间
     */
    @Field("FormSuccessTime")
    private LocalDateTime formSuccessTime;

    /**
     * 拼团失败时间
     */
    @Field("FormFailedTime")
    private LocalDateTime formFailedTime;

    /**
     * 拼团截止时间
     */
    @Field("ExpireTime")
    private LocalDateTime expireTime;

    /**
     * 开团时间
     */
    @Field("OpenGroupTime")
    private LocalDateTime openGroupTime;

    /**
     * 商场Id
     */
    @Field("MallId")
    private long mallId;

    /**
     * 用户Id
     */
    @Field("UserId")
    private long userId;

    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;

    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 成团方式
     */
    @Field("FoundGroupWay")
    private Integer foundGroupWay;

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
        this.tuanId = tuanId;
    }

    public String getTuanName() {
        return tuanName;
    }

    public void setTuanName(String tuanName) {
        this.tuanName = tuanName;
    }

    public int getGroupPeopleNumber() {
        return groupPeopleNumber;
    }

    public void setGroupPeopleNumber(int groupPeopleNumber) {
        this.groupPeopleNumber = groupPeopleNumber;
    }

    public int getOfferedNumber() {
        return offeredNumber;
    }

    public void setOfferedNumber(int offeredNumber) {
        this.offeredNumber = offeredNumber;
    }

    public Integer getHasMasterPriceType() {
        return hasMasterPriceType;
    }

    public void setHasMasterPriceType(Integer hasMasterPriceType) {
        this.hasMasterPriceType = hasMasterPriceType;
    }

    public Integer getGroupStatus() {
        return groupStatus;
    }

    public void setGroupStatus(Integer groupStatus) {
        this.groupStatus = groupStatus;
    }

    public LocalDateTime getFormSuccessTime() {
        return formSuccessTime;
    }

    public void setFormSuccessTime(LocalDateTime formSuccessTime) {
        this.formSuccessTime = formSuccessTime;
    }

    public LocalDateTime getFormFailedTime() {
        return formFailedTime;
    }

    public void setFormFailedTime(LocalDateTime formFailedTime) {
        this.formFailedTime = formFailedTime;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public LocalDateTime getOpenGroupTime() {
        return openGroupTime;
    }

    public void setOpenGroupTime(LocalDateTime openGroupTime) {
        this.openGroupTime = openGroupTime;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getFoundGroupWay() {
        return foundGroupWay;
    }

    public void setFoundGroupWay(Integer foundGroupWay) {
        this.foundGroupWay = foundGroupWay;
    }
}