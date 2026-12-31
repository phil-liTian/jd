package com.jd.mallcoo.custom.mp.contract.request.steamerticket;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;


public class GetVisitorListRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "抵离港标识 1=抵港（离船）2=离港（登船）")
    private Integer stIeFlag;

    @ApiModelProperty(value = "英文船名")
    private String stShipCode;

    @ApiModelProperty(value = "抵离港日期、航次")
    private String stDate;

    @ApiModelProperty(value = "证件类型")
    private Integer cardType;

    @ApiModelProperty(value = "手机号")
    private String mobile;

    public Integer getStIeFlag() {
        return stIeFlag;
    }

    public void setStIeFlag(Integer stIeFlag) {
        this.stIeFlag = stIeFlag;
    }

    public String getStShipCode() {
        return stShipCode;
    }

    public void setStShipCode(String stShipCode) {
        this.stShipCode = stShipCode;
    }

    public String getStDate() {
        return stDate;
    }

    public void setStDate(String stDate) {
        this.stDate = stDate;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
