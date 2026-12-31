package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ResponseModel<TData> {

    @JsonProperty("m")
    public int Code;
    @JsonProperty("d")
    public TData Data;
    @JsonProperty("e")
    public String Message;
}
