package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

public class GetActivityRecordResponse {
    /// <summary>
    /// 记录单号
    /// </summary>
    private String recordNo;

    /**
     * 1:增加卡级
     */
    private Integer type;

    /**
     * 活动ID
     */
    private String activityId;

    /**
     * XTD_手机号
     */
    private String mobile;
    /**
     * XTD_uid
     */
    private  Long userId;
    /**
     * XTD_会员卡号
     */
    private String cardNo;

    /**
     * 升级之前卡等级ID
     */
    private Long cardTypeId;

    /**
     * 升级之前卡等级
     */
    private Integer cardLevel;

    /**
     * 升级之前卡等级
     */
    private String cardTitle;


    /**
     * 升级之后卡等级ID
     */
    private Long cardTypeIdAfter;

    /**
     * 升级之后卡等级
     */
    private Integer cardLevelAfter;

    /**
     * 升级之后卡等级
     */
    private String cardTitleAfter;

    /**
     * 是否调整卡级 成功
     */
    private Boolean isUpdateCardLevel;


    //todo 朗廷 会员信息
    /**
     * 直客通会员id
     */
    private String memberId;

    /**
     * 会员手机号
     */
    private String memberMobile;

    /**
     * 直客通会员等级
     */
    private String memberLevel;

    /**
     * 会员名称
     */
    private String memberName;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getActivityId() {
        return activityId;
    }

    public void setActivityId(String activityId) {
        this.activityId = activityId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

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

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Long getCardTypeIdAfter() {
        return cardTypeIdAfter;
    }

    public void setCardTypeIdAfter(Long cardTypeIdAfter) {
        this.cardTypeIdAfter = cardTypeIdAfter;
    }

    public Integer getCardLevelAfter() {
        return cardLevelAfter;
    }

    public void setCardLevelAfter(Integer cardLevelAfter) {
        this.cardLevelAfter = cardLevelAfter;
    }

    public String getCardTitleAfter() {
        return cardTitleAfter;
    }

    public void setCardTitleAfter(String cardTitleAfter) {
        this.cardTitleAfter = cardTitleAfter;
    }

    public Boolean getUpdateCardLevel() {
        return isUpdateCardLevel;
    }

    public void setUpdateCardLevel(Boolean updateCardLevel) {
        isUpdateCardLevel = updateCardLevel;
    }

    public String getMemberId() {
        return memberId;
    }

    public void setMemberId(String memberId) {
        this.memberId = memberId;
    }

    public String getMemberMobile() {
        return memberMobile;
    }

    public void setMemberMobile(String memberMobile) {
        this.memberMobile = memberMobile;
    }

    public String getMemberLevel() {
        return memberLevel;
    }

    public void setMemberLevel(String memberLevel) {
        this.memberLevel = memberLevel;
    }

    public String getMemberName() {
        return memberName;
    }

    public void setMemberName(String memberName) {
        this.memberName = memberName;
    }
}
