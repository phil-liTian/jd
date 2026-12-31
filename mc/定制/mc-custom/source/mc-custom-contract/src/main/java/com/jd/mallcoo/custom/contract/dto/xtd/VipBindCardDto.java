package com.jd.mallcoo.custom.contract.dto.xtd;

/**
 * @author liuxiaoqing45
 * @date 2026-03-30
 */
public class VipBindCardDto {
    /**
     * 车牌号
     */
    private String plateNo;
    /**
     * 车牌输入类别  0  标准， 1  港澳台支持
     */
    private Integer carInputType;
    /**
     * 用户id
     */
    private long userId;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public Integer getCarInputType() {
        return carInputType;
    }

    public void setCarInputType(Integer carInputType) {
        this.carInputType = carInputType;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}
