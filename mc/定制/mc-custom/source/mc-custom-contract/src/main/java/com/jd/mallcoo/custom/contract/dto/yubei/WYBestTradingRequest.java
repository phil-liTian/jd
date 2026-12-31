package com.jd.mallcoo.custom.contract.dto.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class WYBestTradingRequest extends IdRequest {

    @ApiModelProperty(value = "预约到店时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime arrivalTime;

    @ApiModelProperty(value = "备注信息")
    private String remark;

    public LocalDateTime getArrivalTime() {
        return arrivalTime;
    }

    public void setArrivalTime(LocalDateTime arrivalTime) {
        this.arrivalTime = arrivalTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
