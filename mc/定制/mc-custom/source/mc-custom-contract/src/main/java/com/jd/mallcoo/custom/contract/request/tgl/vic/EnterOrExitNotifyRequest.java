package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/10/15 16:12
 * @Desc 停车出入场
 */
public class EnterOrExitNotifyRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallId;

    /**
     * 停车场名称
     */
    @JsonProperty("ParkName")
    private String parkName;

    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    private Long uid;

    /**
     * 操作类型：1|进场，2|离场
     */
    @JsonProperty("Action")
    private Integer action;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public Long getUid() {
        return uid;
    }

    public void setUid(Long uid) {
        this.uid = uid;
    }

    public Integer getAction() {
        return action;
    }

    public void setAction(Integer action) {
        this.action = action;
    }
}
