package com.jd.mallcoo.custom.contract.request.jiaTingHui;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ReadingKeyRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "预约时间")
    private String reservationDate;

    public String getReservationDate() {
        return reservationDate;
    }

    public void setReservationDate(String reservationDate) {
        this.reservationDate = reservationDate;
    }
}