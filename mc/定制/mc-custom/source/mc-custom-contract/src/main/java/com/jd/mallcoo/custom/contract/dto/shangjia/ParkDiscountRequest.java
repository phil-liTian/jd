package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

public class ParkDiscountRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "车牌号",name = "PlateNo")
    @JsonProperty("PlateNo")
    private String plateNo;

    @ApiModelProperty(value = "待支付金额",name = "Amount")
    @JsonProperty("Amount")
    private Double amount;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    @Override
    public String validate() {
        if (!StringUtils.isNotEmpty(plateNo)) {
            return "车牌号不能为空";
        }
        if(amount == null){
            return "使用积分不能为空";
        }
        return null;
    }

}
