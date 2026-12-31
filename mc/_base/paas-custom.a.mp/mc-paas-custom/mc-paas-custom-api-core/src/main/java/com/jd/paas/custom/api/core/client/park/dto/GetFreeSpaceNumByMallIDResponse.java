package com.jd.paas.custom.api.core.client.park.dto;

public class GetFreeSpaceNumByMallIDResponse {
    private Long parkID;
    private String parkCode;
    private String parkName;
    private Long freeSpaceNum;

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

    public String getParkName() {
        return parkName;
    }

    public void setParkName(String parkName) {
        this.parkName = parkName;
    }

    public Long getFreeSpaceNum() {
        return freeSpaceNum;
    }

    public void setFreeSpaceNum(Long freeSpaceNum) {
        this.freeSpaceNum = freeSpaceNum;
    }
}
