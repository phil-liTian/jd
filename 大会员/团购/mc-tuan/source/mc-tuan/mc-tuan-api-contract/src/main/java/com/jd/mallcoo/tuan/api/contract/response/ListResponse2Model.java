package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.OrderDto;
import lombok.Data;

import java.util.List;

@Data
public class ListResponse2Model {
    @JsonProperty("Orders")
    private List<OrderDto> orders;

    @JsonProperty("NewPay")
    private boolean newPay;
}
