package com.jd.mallcoo.custom.contract.dto.yidigang;

import io.swagger.annotations.ApiModelProperty;

public class GetAllActivityInfoResponse {

    /**
     * 活动ID == 售票活动ID
     */
    @ApiModelProperty(value = "售票活动ID")
    private long ticketEventID;

    /**
     * 活动ID == 报名活动ID
     */
    @ApiModelProperty(value = "报名活动ID")
    private long signEventID;

    public long getTicketEventID() {
        return ticketEventID;
    }

    public void setTicketEventID(long ticketEventID) {
        this.ticketEventID = ticketEventID;
    }

    public long getSignEventID() {
        return signEventID;
    }

    public void setSignEventID(long signEventID) {
        this.signEventID = signEventID;
    }
}
