package com.jd.mallcoo.open.contract.openapi;

import com.fasterxml.jackson.annotation.JsonProperty;

import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class GetMpUserTokenRequest {

    @NotBlank
    @JsonProperty("Ticket")
    private String ticket;

    public String getTicket() {
        return ticket;
    }

    public void setTicket(String ticket) {
        this.ticket = ticket;
    }
}
