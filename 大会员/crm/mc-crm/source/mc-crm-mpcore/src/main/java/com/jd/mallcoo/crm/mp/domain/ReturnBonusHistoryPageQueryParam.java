package com.jd.mallcoo.crm.mp.domain;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
public class ReturnBonusHistoryPageQueryParam extends PageParam {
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
     * 商户id
     */
    private Long shopId;
    /**
     * 操作渠道
     */
    private Integer channel;
    /**
     * 处理状态
     */
    private Integer syncState;
    /**
     * 起始消费时间
     */
    private LocalDateTime tradeTimeStart;
    /**
     * 截止消费时间
     */
    private LocalDateTime tradeTimeEnd;
    /**
     * 起始退货时间
     */
    private LocalDateTime createTimeStart;
    /**
     * 截止退货时间
     */
    private LocalDateTime createTimeEnd;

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

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public Integer getSyncState() {
        return syncState;
    }

    public void setSyncState(Integer syncState) {
        this.syncState = syncState;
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
}
