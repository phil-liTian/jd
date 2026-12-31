package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class CancelBindActivityTicketRequest extends BaseUserIdRequest {
    @ApiModelProperty(value = "售票订单")
    private String ticketOrderID;

    public String getTicketOrderID() {
        return ticketOrderID;
    }

    public void setTicketOrderID(String ticketOrderID) {
        this.ticketOrderID = ticketOrderID;
    }
}
