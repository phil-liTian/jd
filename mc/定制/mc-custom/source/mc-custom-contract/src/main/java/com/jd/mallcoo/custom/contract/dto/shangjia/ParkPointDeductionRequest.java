package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

public class ParkPointDeductionRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "猫酷会员卡号",name = "CardNo")
    @JsonProperty("CardNo")
    private String cardNo;

    @ApiModelProperty(value = "使用积分",name = "UsePoint")
    @JsonProperty("UsePoint")
    private Double usePoint;


    @ApiModelProperty(value = "抵扣金额（元）",name = "DeductionAmount")
    @JsonProperty("DeductionAmount")
    private Double deductionAmount;


    @ApiModelProperty(value = "车牌号",name = "PlateNo")
    @JsonProperty("PlateNo")
    private String plateNo;


    @ApiModelProperty(value = "车场交易流水号",name = "TradeSerialNo")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;


    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Double getUsePoint() {
        return usePoint;
    }

    public void setUsePoint(Double usePoint) {
        this.usePoint = usePoint;
    }

    public Double getDeductionAmount() {
        return deductionAmount;
    }

    public void setDeductionAmount(Double deductionAmount) {
        this.deductionAmount = deductionAmount;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }


    @Override
    public String validate() {
        if (!StringUtils.isNotEmpty(cardNo)) {
            return "会员卡号不能为空";
        }
        if (!StringUtils.isNotEmpty(plateNo)) {
            return "车牌号不能为空";
        }
        if (!StringUtils.isNotEmpty(tradeSerialNo)) {
            return "交易流水号不能为空";
        }
        if(usePoint == null){
            return "使用积分不能为空";
        }
        if(deductionAmount == null){
            return "抵扣金额不能为空";
        }
        return null;
    }
}
