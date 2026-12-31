package com.jd.mallcoo.custom.contract.request.hjLease;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

public class OpenCabinetRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "设备编号")
    @NotNull(message = "设备编号不能为空！")
    private String deviceNo;

    @ApiModelProperty(value = "柜门编号")
    private String subDeviceNo;

    @ApiModelProperty(value = "UUID")
    private String uuid;

    @ApiModelProperty(value = "1、临时开柜 2、结束使用")
    @NotNull
    @Min(1)
    @InList(value = {1,2})
    private Integer openType;

    @ApiModelProperty(value = "设备使用订单编号")
    @NotNull(message = "订单编号不能为空！")
    private String orderNo;

    public String getDeviceNo() {
        return deviceNo;
    }

    public void setDeviceNo(String deviceNo) {
        this.deviceNo = deviceNo;
    }

    public String getSubDeviceNo() {
        return subDeviceNo;
    }

    public void setSubDeviceNo(String subDeviceNo) {
        this.subDeviceNo = subDeviceNo;
    }

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String uuid) {
        this.uuid = uuid;
    }

    public Integer getOpenType() {
        return openType;
    }

    public void setOpenType(Integer openType) {
        this.openType = openType;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }
}
