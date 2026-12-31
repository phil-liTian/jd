package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
public class CsTicketBonusPageQueryParam extends PageParam {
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
     * 起始录入时间
     */
    private LocalDateTime approvedTimeStart;
    /**
     * 截止录入时间
     */
    private LocalDateTime approvedTimeEnd;
    /**
     * 起始消费时间
     */
    private LocalDateTime tradeTimeStart;
    /**
     * 截止消费时间
     */
    private LocalDateTime tradeTimeEnd;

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

    public LocalDateTime getApprovedTimeStart() {
        return approvedTimeStart;
    }

    public void setApprovedTimeStart(LocalDateTime approvedTimeStart) {
        this.approvedTimeStart = approvedTimeStart;
    }

    public LocalDateTime getApprovedTimeEnd() {
        return approvedTimeEnd;
    }

    public void setApprovedTimeEnd(LocalDateTime approvedTimeEnd) {
        this.approvedTimeEnd = approvedTimeEnd;
    }

    public LocalDateTime getTradeTimeStart() {
        return tradeTimeStart;
    }

    public void setTradeTimeStart(LocalDateTime tradeTimeStart) {
        this.tradeTimeStart = tradeTimeStart;
    }

    public LocalDateTime getTradeTimeEnd() {
        return tradeTimeEnd;
    }

    public void setTradeTimeEnd(LocalDateTime tradeTimeEnd) {
        this.tradeTimeEnd = tradeTimeEnd;
    }
}
