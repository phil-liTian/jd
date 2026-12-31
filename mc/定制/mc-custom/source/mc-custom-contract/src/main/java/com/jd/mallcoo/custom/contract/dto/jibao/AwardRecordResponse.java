package com.jd.mallcoo.custom.contract.dto.jibao;

import com.jd.mallcoo.custom.contract.base.BaseDto;

public class AwardRecordResponse extends BaseDto {
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 会员卡号
     */
    private String cardNo;
    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员等级
     */
    private Integer level;
    /**
     * 会员等级名称
     */
    private String txtLevel;

    /**
     * 领取日期
     */
    private String date;
    /**
     * 奖励积分值
     */
    private Double bouns;

    /**
     * 任务类型
     */
    private Integer taskType;
    /**
     * 任务名称
     */
    private String taskName;
    /**
     * 积分说明
     */
    private String description;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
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

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}
