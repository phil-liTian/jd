package com.jd.mallcoo.custom.mp.contract.dto.sklongstreet;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.time.LocalDateTime;

public class ChangeStartTimeRequest extends IdRequest {

    /**
     * 启用时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime startTime;

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    @Override
    public String validate() {

        if(startTime==null){
            return "启用时间不能为空";
        }
        return super.validate();
    }
}
