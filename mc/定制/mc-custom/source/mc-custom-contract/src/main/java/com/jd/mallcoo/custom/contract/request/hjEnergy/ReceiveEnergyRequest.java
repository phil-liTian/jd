package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ReceiveEnergyRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "任务明细ID")
    private String recordNo;

    @ApiModelProperty(value = "领取全部")
    private Boolean receiveAll;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public Boolean getReceiveAll() {
        return receiveAll;
    }

    public void setReceiveAll(Boolean receiveAll) {
        this.receiveAll = receiveAll;
    }
}
