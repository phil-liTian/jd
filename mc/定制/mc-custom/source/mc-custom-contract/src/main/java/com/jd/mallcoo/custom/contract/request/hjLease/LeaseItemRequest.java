package com.jd.mallcoo.custom.contract.request.hjLease;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

public class LeaseItemRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "设备编号")
    @NotNull(message = "设备编号不能为空！")
    private String deviceNo;

    @ApiModelProperty(value = "设备类型")
    @NotNull(message = "设备类型不能为空！")
    private Integer deviceType;

    @ApiModelProperty(value = "寄存柜类型：1:大，2：中 3:小")
    private Integer cabinetType;

    @ApiModelProperty(value = "UUID")
    private String uuid;

    @ApiModelProperty(value = "抵扣使用积分")
    private Integer useBonus;

    @ApiModelProperty(value = "使用会员抵扣")
    private boolean hasMemberDiscount;

    @ApiModelProperty(value = "支付回调地址")
    private String callbackUrl;

    public String getCallbackUrl() {
        return callbackUrl;
    }

    public void setCallbackUrl(String callbackUrl) {
        this.callbackUrl = callbackUrl;
    }

    public Integer getUseBonus() {
        return useBonus;
    }

    public void setUseBonus(Integer useBonus) {
        this.useBonus = useBonus;
    }

    public boolean isHasMemberDiscount() {
        return hasMemberDiscount;
    }

    public void setHasMemberDiscount(boolean hasMemberDiscount) {
        this.hasMemberDiscount = hasMemberDiscount;
    }

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

    public String getDeviceNo() {
        return deviceNo;
    }

    public void setDeviceNo(String deviceNo) {
        this.deviceNo = deviceNo;
    }

    public Integer getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(Integer deviceType) {
        this.deviceType = deviceType;
    }

    public Integer getCabinetType() {
        return cabinetType;
    }

    public void setCabinetType(Integer cabinetType) {
        this.cabinetType = cabinetType;
    }
}
