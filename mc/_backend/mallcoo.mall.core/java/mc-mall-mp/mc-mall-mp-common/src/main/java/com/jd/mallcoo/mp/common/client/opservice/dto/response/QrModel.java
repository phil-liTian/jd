package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

@Data
@Accessors(chain = true)
public class QrModel {

    @JsonProperty("QrString")
    private String qrString;

    @JsonProperty("QrID")
    private String qrId;

    @JsonProperty("MallID")
    private Long mallId;
}