package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import jakarta.validation.constraints.Min;
import lombok.Data;

@Data
public class RefundReadmeRequest {

    @Min(0)
    @JsonProperty("MallId")
    public long mallId;
}
