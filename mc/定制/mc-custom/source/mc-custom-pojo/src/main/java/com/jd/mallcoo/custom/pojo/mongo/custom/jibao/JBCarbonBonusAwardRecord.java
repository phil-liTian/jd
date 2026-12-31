package com.jd.mallcoo.custom.pojo.mongo.custom.jibao;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 *吉宝低碳积分领取奖励记录表
 */
@Document(collection = "JBCarbonBonusAwardRecord")
public class JBCarbonBonusAwardRecord extends BaseMallIdEntity {
    /**
     * 用户id
     */
    @Field("UserId")
    private Long userId;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 会员等级
     */
    @Field("Level")
    private Integer level;
    /**
     * 会员等级名称
     */
    @Field("TxtLevel")
    private String txtLevel;

    /**
     * 领取日期
     */
    @Field("Date")
    private String date;
    /**
     * 奖励积分值
     */
    @Field("Bouns")
    private Double bouns;

    /**
     * 任务类型
     */
    @Field("TaskType")
    private Integer taskType;
    /**
     * 任务名称
     */
    @Field("TaskName")
    private String taskName;
    /**
     * 积分说明
     */
    @Field("Description")
    private String description;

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

    public Integer getLevel() {
        return level;
    }

    public void setLevel(Integer level) {
        this.level = level;
    }

    public String getTxtLevel() {
        return txtLevel;
    }

    public void setTxtLevel(String txtLevel) {
        this.txtLevel = txtLevel;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getDate() {
        return date;
    }

    public void setDate(String date) {
        this.date = date;
    }

    public Double getBouns() {
        return bouns;
    }

    public void setBouns(Double bouns) {
        this.bouns = bouns;
    }

    public Integer getTaskType() {
        return taskType;
    }

    public void setTaskType(Integer taskType) {
        this.taskType = taskType;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}
