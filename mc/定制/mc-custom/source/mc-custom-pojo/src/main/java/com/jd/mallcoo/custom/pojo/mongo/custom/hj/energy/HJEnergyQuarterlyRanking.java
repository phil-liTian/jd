package com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "HJEnergyQuarterlyRanking")
public class HJEnergyQuarterlyRanking  extends BaseIDEntity {

    @Field(value = "UserId")
    private Long userId;

    @Field(value = "Mobile")
    private String mobile;

    @Field(value = "NickName")
    private String nickName;

    @Field(value = "UserName")
    private String userName;

    /**
     * 是否 办公楼会员
     */
    @Field(value = "OfficeMember")
    private Boolean officeMember;

    /**
     * 累积能量值
     */
    @Field(value = "TotalEnergyValue")
    private long totalEnergyValue;

    @Field(value = "Year")
    private Integer year;

    /**
     * 1-3；1 季度
     * 4-6；2 季度
     * 7-9；3 季度
     * 10-12；4 季度
     */
    @Field(value = "Quarter")
    private Integer quarter;

    /**
     * 最后处理时间，用于标记该用户最后数据处理时间，防止重复处理
     */
    @Field(value = "LastProcessedTime")
    private LocalDateTime lastProcessedTime;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Boolean getOfficeMember() {
        return officeMember;
    }

    public void setOfficeMember(Boolean officeMember) {
        this.officeMember = officeMember;
    }

    public long getTotalEnergyValue() {
        return totalEnergyValue;
    }

    public void setTotalEnergyValue(long totalEnergyValue) {
        this.totalEnergyValue = totalEnergyValue;
    }

    public Integer getYear() {
        return year;
    }

    public void setYear(Integer year) {
        this.year = year;
    }

    public Integer getQuarter() {
        return quarter;
    }

    public void setQuarter(Integer quarter) {
        this.quarter = quarter;
    }

    public LocalDateTime getLastProcessedTime() {
        return lastProcessedTime;
    }

    public void setLastProcessedTime(LocalDateTime lastProcessedTime) {
        this.lastProcessedTime = lastProcessedTime;
    }
}
