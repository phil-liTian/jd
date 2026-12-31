package com.jd.mallcoo.custom.contract.response.jinguanghua;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class StoreConsumesModel{

    @ApiModelProperty(value = "销售单号")
    private String saleno;

    @ApiModelProperty(value = "交易时间")
    private String tradetime;

    @ApiModelProperty(value = "交易金额")
    private String tradeamount;

    @ApiModelProperty(value = "交易类型编码")
    private String tradetype;

    @ApiModelProperty(value = "交易类型描述")
    private String tradedescr;

    @ApiModelProperty(value = "品牌编码")
    private String bandcode;

    @ApiModelProperty(value = "品牌名称")
    private String bandname;

    public String getSaleno() {
        return saleno;
    }

    public void setSaleno(String saleno) {
        this.saleno = saleno;
    }

    public String getTradetime() {
        return tradetime;
    }

    public void setTradetime(String tradetime) {
        this.tradetime = tradetime;
    }

    public String getTradeamount() {
        return tradeamount;
    }

    public void setTradeamount(String tradeamount) {
        this.tradeamount = tradeamount;
    }

    public String getTradetype() {
        return tradetype;
    }

    public void setTradetype(String tradetype) {
        this.tradetype = tradetype;
    }

    public String getTradedescr() {
        return tradedescr;
    }

    public void setTradedescr(String tradedescr) {
        this.tradedescr = tradedescr;
    }

    public String getBandcode() {
        return bandcode;
    }

    public void setBandcode(String bandcode) {
        this.bandcode = bandcode;
    }

    public String getBandname() {
        return bandname;
    }

    public void setBandname(String bandname) {
        this.bandname = bandname;
    }
}
