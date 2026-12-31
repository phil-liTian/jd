package com.jd.mallcoo.custom.mp.contract.dto.wuyue;

public class ParkMallListResponse {
    private Long mallID;
    private String mallName;
    private String parkPin;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getParkPin() {
        return parkPin;
    }

    public void setParkPin(String parkPin) {
        this.parkPin = parkPin;
    }
}
