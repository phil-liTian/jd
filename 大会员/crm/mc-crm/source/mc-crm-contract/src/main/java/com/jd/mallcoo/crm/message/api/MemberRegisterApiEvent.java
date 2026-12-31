package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

import java.time.LocalDateTime;

/**
 * 会员注册 API 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class MemberRegisterApiEvent extends BaseApiMsg {
    /**
     * 会员id
     */
    @JsonProperty("MemberId")
    private Long memberId;

    /**
     * 用户id
     */
    @JsonProperty("RefID")
    private Long userId;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 卡级id
     */
    @JsonProperty("Code")
    private Long cardTypeId;

    /**
     * 卡级名称
     */
    @UrlEncode
    @JsonProperty("CardTitle")
    private String cardTypeTitle;

    /**
     * 卡级
     */
    @JsonProperty("CardLevel")
    private Integer cardLevel;

    /**
     * 开卡时间
     */
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    /**
     * 数据来源
     */
    @JsonProperty("DataSource")
    private Long dataSource;

    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private Integer bonus;

    /**
     * 用户资料
     */
    @JsonProperty("UserInfo")
    private UserInfoUpdateApiEvent userInfo;

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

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

    public String getCardTypeTitle() {
        return cardTypeTitle;
    }

    public void setCardTypeTitle(String cardTypeTitle) {
        this.cardTypeTitle = cardTypeTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getDataSource() {
        return dataSource;
    }

    public void setDataSource(Long dataSource) {
        this.dataSource = dataSource;
    }

    public Integer getBonus() {
        return bonus;
    }

    public void setBonus(Integer bonus) {
        this.bonus = bonus;
    }

    public UserInfoUpdateApiEvent getUserInfo() {
        return userInfo;
    }

    public void setUserInfo(UserInfoUpdateApiEvent userInfo) {
        this.userInfo = userInfo;
    }
}
