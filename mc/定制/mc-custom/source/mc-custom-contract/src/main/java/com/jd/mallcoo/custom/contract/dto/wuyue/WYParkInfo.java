package com.jd.mallcoo.custom.contract.dto.wuyue;

import io.swagger.annotations.ApiModelProperty;

public class WYParkInfo {
    /**
     * 车场Id
     */
    @ApiModelProperty(value = "车场Id")
    private String parkId;

    /**
     * 车场名称
     */
    @ApiModelProperty(value = "车场名称")
    private String parkName;
    /**
     * 车场编号
     */
    @ApiModelProperty(value = "车场编号")
    private String parkNum;

    /**
     * 车场供应商
     */
    @ApiModelProperty(value = "车场供应商")
    private String parkSupplier;


    public String getParkId() {
        return parkId;
    }

    public void setParkId(String parkId) {
        this.parkId = parkId;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public String getParkNum() {
        return parkNum;
    }

    public void setParkNum(String parkNum) {
        this.parkNum = parkNum;
    }

    public String getParkSupplier() {
        return parkSupplier;
    }

    public void setParkSupplier(String parkSupplier) {
        this.parkSupplier = parkSupplier;
    }
}
