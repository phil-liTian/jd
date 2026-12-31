package com.jd.mallcoo.crm.mp.domain;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-16
 */
public class BusinessPoolDataWrapper2 {
    /**
     * 主键
     */
    private Long id;
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 业务池类型，0-未配置，1-会员池，2-积分池，3-会员积分池
     */
    private Integer businessType;
    /**
     * 业务池名称
     */
    private String name;
    /**
     * 用户id
     */
    private Long userId;
    /**
     * 会员等级设置id
     */
    private Long memberCardConfigId;
    /**
     * 会员等级名称
     */
    private String cardTitle;
    /**
     * 会员等级
     */
    private Integer cardLevel;
    /**
     * 会员卡号
     */
    private String cardNo;
    /**
     * 剩余可用积分
     */
    private BigDecimal bonus;
    /**
     * 创建时间
     */
    private LocalDateTime createTime;
    /**
     * 开卡时间
     */
    private LocalDateTime registerTime;

    /**
     * 状态
     */
    private Integer bizStatus;

    /**
     * 项目id集合
     */
    private String projectIds;
    /**
     * 项目名称集合
     */
    private String projectNames;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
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

    public LocalDateTime getRegisterTime() {
        return registerTime;
    }

    public void setRegisterTime(LocalDateTime registerTime) {
        this.registerTime = registerTime;
    }

    public String getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(String projectIds) {
        this.projectIds = projectIds;
    }

    public String getProjectNames() {
        return projectNames;
    }

    public void setProjectNames(String projectNames) {
        this.projectNames = projectNames;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
