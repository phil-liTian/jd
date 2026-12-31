package com.jd.mallcoo.custom.mp.contract.response.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.PositionInfo;

/**
 * @Autor： ygm
 * @date： 2022/1/19
 * @description：
 */
public class WYParkInfoRes extends BaseDto {

    /**
     * 车场Id
     */
    private String parkId;

    /**
     * 车场名称
     */
    private String parkName;
    /**
     * 车场编号
     */
    private String parkNum;
    /**
     * 车场中心坐标
     */
    private PositionInfo position;
    /**
     * 车场供应商
     */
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

    public PositionInfo getPosition() {
        return position;
    }

    public void setPosition(PositionInfo position) {
        this.position = position;
    }

    public String getParkSupplier() {
        return parkSupplier;
    }

    public void setParkSupplier(String parkSupplier) {
        this.parkSupplier = parkSupplier;
    }
}
