package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
public class MemberPreDePageQueryParam extends PageParam {
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 项目id
     */
    private Long projectId;
    /**
     * 会员卡号
     */
    private String cardNo;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 起始计算执行时间
     */
    private LocalDateTime runTimeStart;
    /**
     * 截止计算执行时间
     */
    private LocalDateTime runTimeEnd;
    /**
     * 是否降级 0:否|1:是
     */
    private Integer isDe;
    /**
     * 调整前等级
     */
    private Long cardTypeBeforeId;
    /**
     * 目标等级
     */
    private Long cardTypeAfterId;

    /**
     * 会员池ID
     */
    private Long memberPoolId;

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

    public LocalDateTime getRunTimeStart() {
        return runTimeStart;
    }

    public void setRunTimeStart(LocalDateTime runTimeStart) {
        this.runTimeStart = runTimeStart;
    }

    public LocalDateTime getRunTimeEnd() {
        return runTimeEnd;
    }

    public void setRunTimeEnd(LocalDateTime runTimeEnd) {
        this.runTimeEnd = runTimeEnd;
    }

    public Integer getIsDe() {
        return isDe;
    }

    public void setIsDe(Integer isDe) {
        this.isDe = isDe;
    }

    public Long getCardTypeBeforeId() {
        return cardTypeBeforeId;
    }

    public void setCardTypeBeforeId(Long cardTypeBeforeId) {
        this.cardTypeBeforeId = cardTypeBeforeId;
    }

    public Long getCardTypeAfterId() {
        return cardTypeAfterId;
    }

    public void setCardTypeAfterId(Long cardTypeAfterId) {
        this.cardTypeAfterId = cardTypeAfterId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }
}
