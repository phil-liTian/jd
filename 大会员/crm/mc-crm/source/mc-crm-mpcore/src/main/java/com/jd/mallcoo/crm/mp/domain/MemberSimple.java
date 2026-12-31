package com.jd.mallcoo.crm.mp.domain;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
public class MemberSimple {
    /**
     * 会员id
     */
    private Long id;
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 卡号
     */
    private String cardNo;
    /**
     * 会员等级id
     */
    private String memberCardConfigId;
    /**
     * 会员等级
     */
    private String title;
    /**
     * 可用积分
     */
    private BigDecimal bonus;
    /**
     * 开卡时间
     */
    private LocalDateTime createTime;
    /**
     * 用户姓名
     */
    private String userName;

    /**
     * 黑白名单
     */
    private Integer blackOrWhite;


    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public String getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(String memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public Integer getBlackOrWhite() {
        return blackOrWhite;
    }

    public void setBlackOrWhite(Integer blackOrWhite) {
        this.blackOrWhite = blackOrWhite;
    }
}
