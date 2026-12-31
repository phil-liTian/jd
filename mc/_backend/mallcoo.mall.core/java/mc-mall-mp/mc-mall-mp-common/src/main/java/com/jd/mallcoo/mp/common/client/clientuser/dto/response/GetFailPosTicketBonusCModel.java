package com.jd.mallcoo.mp.common.client.clientuser.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class GetFailPosTicketBonusCModel {

    @JsonProperty("Count")
    private Long count;
}
