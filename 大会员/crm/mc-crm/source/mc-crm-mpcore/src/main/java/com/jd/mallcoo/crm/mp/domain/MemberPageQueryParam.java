package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.framework.validators.annotation.InList;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 会员列表分页查询参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public class MemberPageQueryParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 手机号
     */
//    @IsMobile
    @Length(max = 20)
    private String mobile;
    /**
     * 状态
     */
    @InList(value = {0, 1, 2, 3})
    private Integer bizStatus;
    /**
     * 会员卡等级id
     */
    @Min(1)
    private Long memberCardConfigId;
    /**
     * 会员卡号
     */
    @Length(max = 20)
    private String cardNo;

    /**
     * 积分池id，当查询项目层的会员列表时，需要赋值。
     */
    private Long bonusPoolId;

    /**
     * 开卡来源项目id
     */
    private Long sourceProjectId;

    /**
     * 起始积分
     */
    private BigDecimal bonusStart;

    /**
     * 截止积分
     */
    private BigDecimal bonusEnd;

    /**
     * 起始开卡时间
     */
    private LocalDateTime createTimeStart;

    /**
     * 截止开卡时间
     */
    private LocalDateTime createTimeEnd;

    /**
     * 来源平台
     */
    private Integer datasource;

    /**
     * 来源系统
     */
    private Integer originSystem;

    /**
     * 起始更新时间
     */
    private LocalDateTime updateTimeStart;

    /**
     * 截止更新时间
     */
    private LocalDateTime updateTimeEnd;
    /**
     * 会员池id
     */
    private Long memberPoolId;

    /**
     * 用户Id
     */
    private Long userId;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getSourceProjectId() {
        return sourceProjectId;
    }

    public void setSourceProjectId(Long sourceProjectId) {
        this.sourceProjectId = sourceProjectId;
    }

    public BigDecimal getBonusStart() {
        return bonusStart;
    }

    public void setBonusStart(BigDecimal bonusStart) {
        this.bonusStart = bonusStart;
    }

    public BigDecimal getBonusEnd() {
        return bonusEnd;
    }

    public void setBonusEnd(BigDecimal bonusEnd) {
        this.bonusEnd = bonusEnd;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public Integer getDatasource() {
        return datasource;
    }

    public void setDatasource(Integer datasource) {
        this.datasource = datasource;
    }

    public Integer getOriginSystem() {
        return originSystem;
    }

    public void setOriginSystem(Integer originSystem) {
        this.originSystem = originSystem;
    }

    public LocalDateTime getUpdateTimeStart() {
        return updateTimeStart;
    }

    public void setUpdateTimeStart(LocalDateTime updateTimeStart) {
        this.updateTimeStart = updateTimeStart;
    }

    public LocalDateTime getUpdateTimeEnd() {
        return updateTimeEnd;
    }

    public void setUpdateTimeEnd(LocalDateTime updateTimeEnd) {
        this.updateTimeEnd = updateTimeEnd;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
