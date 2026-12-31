package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class GM_GetTicketDetailsRequest extends BaseMallIDRequest {
    private String ticketId;

    public String getTicketId() {
        return ticketId;
    }

    public void setTicketId(String ticketId) {
        this.ticketId = ticketId;
    }
}
