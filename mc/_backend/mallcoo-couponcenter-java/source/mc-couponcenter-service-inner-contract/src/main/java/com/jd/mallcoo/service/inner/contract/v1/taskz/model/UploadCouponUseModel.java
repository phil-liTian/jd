package com.jd.mallcoo.service.inner.contract.v1.taskz.model;

import java.time.LocalDateTime;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("上传已核销券信息处理")
public class UploadCouponUseModel extends UploadCardVoucherUseStatuModel {

    @ApiModelProperty(value = "商场名称【必传】", required = true)
    private String MallName;

    @ApiModelProperty(value = "核销商户ID【商户核销时必填】", required = false)
    private long UseShopID;

    @ApiModelProperty(value = "核销商户名称【商户核销时必填】", required = false)
    private String UseShopName;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "POS机编号【选填】", required = false)
    private String POSID;

    @ApiModelProperty(value = "流水号【选填】", required = false)
    private String TradeSerialNo;

    @ApiModelProperty(value = "订单编号【选填】", required = false)
    private String OrderNo;

    @ApiModelProperty(value = "第三方核销人【选填】", required = false)
    private String ThirdOperator;

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String MallName) {
        this.MallName = MallName;
    }

    public long getUseShopID() {
        return UseShopID;
    }

    public void setUseShopID(long UseShopID) {
        this.UseShopID = UseShopID;
    }

    public String getUseShopName() {
        return UseShopName;
    }

    public void setUseShopName(String UseShopName) {
        this.UseShopName = UseShopName;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime OperatorTime) {
        this.OperatorTime = OperatorTime;
    }

    public String getPOSID() {
        return POSID;
    }

    public void setPOSID(String POSID) {
        this.POSID = POSID;
    }

    public String getTradeSerialNo() {
        return TradeSerialNo;
    }

    public void setTradeSerialNo(String TradeSerialNo) {
        this.TradeSerialNo = TradeSerialNo;
    }

    public String getOrderNo() {
        return OrderNo;
    }

    public void setOrderNo(String OrderNo) {
        this.OrderNo = OrderNo;
    }

    public String getThirdOperator() {
        return ThirdOperator;
    }

    public void setThirdOperator(String ThirdOperator) {
        this.ThirdOperator = ThirdOperator;
    }
}
