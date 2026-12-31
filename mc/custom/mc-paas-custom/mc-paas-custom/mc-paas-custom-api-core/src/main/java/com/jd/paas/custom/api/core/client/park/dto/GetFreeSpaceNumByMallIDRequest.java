package com.jd.paas.custom.api.core.client.park.dto;

public class GetFreeSpaceNumByMallIDRequest {
    private Long mallID;
    private Long parkID;
    private String parkCode;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getParkID() {
        return parkID;
    }

    public void setParkID(Long parkID) {
        this.parkID = parkID;
    }

    public String getParkCode() {
        return parkCode;
    }

    public void setParkCode(String parkCode) {
        this.parkCode = parkCode;
    }
}
