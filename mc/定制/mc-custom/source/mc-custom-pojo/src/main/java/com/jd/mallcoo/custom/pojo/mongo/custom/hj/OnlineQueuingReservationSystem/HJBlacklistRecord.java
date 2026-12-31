package com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.common.enums.hj.enums.BlacklistAddType;
import com.jd.mallcoo.custom.common.enums.hj.enums.RestrictionStatus;
import com.jd.mallcoo.custom.common.enums.hj.enums.ViolationType;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 荟聚 黑名单记录表
 */
@Document(collection = "HJBlacklistRecord")
public class HJBlacklistRecord extends BaseMallIdEntity {

    /**
     * 黑名单记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * 黑名单用户手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 用户UID
     */
    @Field(value = "UserId")
    private long userId;

    /**
     * 黑名单用户昵称
     */
    @Field(value = "NickName")
    private String nickName;

    /**
     * 黑名单解除时间
     */
    @Field(value = "ReleaseTime")
    private LocalDateTime releaseTime;

    /**
     * 黑名单违规类型
     * ViolationType
     */
    @Field(value = "ViolationType")
    private Integer violationType;

    /**
     * 黑名单加入方式
     * BlacklistAddType
     */
    @Field(value = "AddType")
    private Integer addType;

    /**
     * 违规排号限制周期（月）
     */
    @Field(value = "RestrictionPeriod")
    private Integer restrictionPeriod;

    /**
     * 限制状态
     * RestrictionStatus
     */
    @Field(value = "RestrictionStatus")
    private Integer restrictionStatus;

    /**
     * 备注信息
     */
    @Field(value = "Remarks")
    private String remarks;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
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

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public LocalDateTime getReleaseTime() {
        return releaseTime;
    }

    public void setReleaseTime(LocalDateTime releaseTime) {
        this.releaseTime = releaseTime;
    }

    public Integer getViolationType() {
        return violationType;
    }

    public void setViolationType(Integer violationType) {
        this.violationType = violationType;
    }

    public Integer getAddType() {
        return addType;
    }

    public void setAddType(Integer addType) {
        this.addType = addType;
    }

    public Integer getRestrictionPeriod() {
        return restrictionPeriod;
    }

    public void setRestrictionPeriod(Integer restrictionPeriod) {
        this.restrictionPeriod = restrictionPeriod;
    }

    public Integer getRestrictionStatus() {
        return restrictionStatus;
    }

    public void setRestrictionStatus(Integer restrictionStatus) {
        this.restrictionStatus = restrictionStatus;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}