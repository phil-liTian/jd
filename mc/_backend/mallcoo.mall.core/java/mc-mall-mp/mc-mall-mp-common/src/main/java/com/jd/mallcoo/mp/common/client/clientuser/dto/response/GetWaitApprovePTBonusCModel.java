package com.jd.mallcoo.mp.common.client.clientuser.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class GetWaitApprovePTBonusCModel {

    @JsonProperty("Count")
    private Long count;
}
