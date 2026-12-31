package com.jd.mallcoo.open.contract.service.dto;

public class OAuthTempTicketBriDTO {

    /**
     * 用户ID
     */
    private long userId;

    /**
     * 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
     */
    private String openUserId;

    /**
     * 临时票据
     */
    private String ticket;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getOpenUserId() {
        return openUserId;
    }

    public void setOpenUserId(String openUserId) {
        this.openUserId = openUserId;
    }

    public String getTicket() {
        return ticket;
    }

    public void setTicket(String ticket) {
        this.ticket = ticket;
    }
}
