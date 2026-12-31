package com.jd.mallcoo.custom.core.client.park.dto;

public class GetParkFreeSpaceListByMallIDResponse {
    private Long parkID;
    private String parkCode;
    private String parkName;
    private Long totalCount;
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

    public Long getTotalCount() {
        return totalCount;
    }

    public void setTotalCount(Long totalCount) {
        this.totalCount = totalCount;
    }

    public Long getFreeSpaceNum() {
        return freeSpaceNum;
    }

    public void setFreeSpaceNum(Long freeSpaceNum) {
        this.freeSpaceNum = freeSpaceNum;
    }
}