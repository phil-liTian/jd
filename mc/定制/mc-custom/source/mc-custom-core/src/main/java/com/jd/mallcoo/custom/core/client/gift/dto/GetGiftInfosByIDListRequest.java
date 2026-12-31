package com.jd.mallcoo.custom.core.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

public class GetGiftInfosByIDListRequest {

    @JsonProperty("mid")
    public long MallID;

    @JsonProperty("giftinfoidlst")
    public List<Long> GiftInfoIdLst;


}
