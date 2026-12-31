package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.time.LocalDateTime;

public class updateInvalidTimeRequest extends BaseMallIDRequest {
    private String otrderNo;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime startTime;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime dateTime;

    public String getOtrderNo() {
        return otrderNo;
    }

    public void setOtrderNo(String otrderNo) {
        this.otrderNo = otrderNo;
    }

    public LocalDateTime getDateTime() {
        return dateTime;
    }

    public void setDateTime(LocalDateTime dateTime) {
        this.dateTime = dateTime;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }
}
