package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class BindActivityTicketIDListRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "售票订单ID")
    private List<String> ticketOrderIDs;

    @ApiModelProperty(value = "报名订单")
    private List<String> signOrderIDs;

    @ApiModelProperty(value = "场次订单")
    private List<String> signIDs;

    public List<String> getTicketOrderIDs() {
        return ticketOrderIDs;
    }

    public void setTicketOrderIDs(List<String> ticketOrderIDs) {
        this.ticketOrderIDs = ticketOrderIDs;
    }

    public List<String> getSignOrderIDs() {
        return signOrderIDs;
    }

    public void setSignOrderIDs(List<String> signOrderIDs) {
        this.signOrderIDs = signOrderIDs;
    }

    public List<String> getSignIDs() {
        return signIDs;
    }

    public void setSignIDs(List<String> signIDs) {
        this.signIDs = signIDs;
    }
}
