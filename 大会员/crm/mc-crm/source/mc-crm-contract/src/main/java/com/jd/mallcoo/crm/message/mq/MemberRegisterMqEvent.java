package com.jd.mallcoo.crm.message.mq;

import com.jd.mallcoo.crm.message.model.UserInfoInnerMsg;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 会员注册 MQ 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class MemberRegisterMqEvent extends BaseMqMsg {
    /**
     * 会员id
     */
    private Long memberId;

    /**
     * 用户id
     */
    private Long userId;

    /**
     * 用户外部编号
     */
    private String userRefId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 卡号
     */
    private String cardNo;

    /**
     * 卡级id
     */
    private Long cardTypeId;

    /**
     * 卡级名称
     */
    private String cardTypeTitle;

    /**
     * 卡级
     */
    private Integer cardLevel;

    /**
     * 开卡时间
     */
    private LocalDateTime createTime;

    /**
     * 数据来源
     */
    private Long dataSource;

    /**
     * 积分
     */
    private BigDecimal bonus;

    /**
     * 用户资料
     */
    private UserInfoInnerMsg userInfo;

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

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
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

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public UserInfoInnerMsg getUserInfo() {
        return userInfo;
    }

    public void setUserInfo(UserInfoInnerMsg userInfo) {
        this.userInfo = userInfo;
    }
}
