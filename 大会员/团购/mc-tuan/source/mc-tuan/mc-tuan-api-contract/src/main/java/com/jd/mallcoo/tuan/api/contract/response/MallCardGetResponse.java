package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class MallCardGetResponse {
    @JsonProperty("Bonus")
    private double bonus;

    @JsonProperty("CardLevel")
    private int cardLevel;

    @JsonProperty("CardTypeID")
    private Long cardTypeId;
}
