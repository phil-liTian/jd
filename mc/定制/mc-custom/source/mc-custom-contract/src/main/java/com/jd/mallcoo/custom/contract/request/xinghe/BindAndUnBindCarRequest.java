package com.jd.mallcoo.custom.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-11-20
 */
public class BindAndUnBindCarRequest extends BaseMallIDRequest {
    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;
    /**
     *  0  标准， 1  港澳台
     */
    @JsonProperty("CarInputType")
    private int  carInputType;
    /**
     * 集团id
     */
    @JsonProperty("GroupId")
    @JsonIgnore
    private long groupId;
    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    @JsonIgnore
    private  String mallName;

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public int getCarInputType() {
        return carInputType;
    }

    public void setCarInputType(int carInputType) {
        this.carInputType = carInputType;
    }
}
