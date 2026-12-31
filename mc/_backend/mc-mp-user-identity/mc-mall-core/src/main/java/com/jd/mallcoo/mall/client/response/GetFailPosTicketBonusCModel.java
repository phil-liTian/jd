package com.jd.mallcoo.mall.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class GetFailPosTicketBonusCModel {

    @JsonProperty("Count")
    private Long count;

}
