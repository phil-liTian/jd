package com.jd.mallcoo.custom.core.client.park.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class GetParkFeeV2Response {

    @JsonProperty("PlateNo")
    private String plateNo;

    @JsonProperty("EntryTime")
    private String entryTime;

    @JsonProperty("ParkingMinutes")
    private int parkingMinutes;
    @JsonProperty("ParkingTotalFee")
    private int parkingTotalFee;

    @JsonProperty("ParkingFee")
    private int parkingFee;

    @JsonProperty("NeedPayAmount")
    private int needPayAmount;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public String getEntryTime() {
        return entryTime;
    }

    public void setEntryTime(String entryTime) {
        this.entryTime = entryTime;
    }

    public int getParkingMinutes() {
        return parkingMinutes;
    }

    public void setParkingMinutes(int parkingMinutes) {
        this.parkingMinutes = parkingMinutes;
    }

    public int getParkingTotalFee() {
        return parkingTotalFee;
    }

    public void setParkingTotalFee(int parkingTotalFee) {
        this.parkingTotalFee = parkingTotalFee;
    }

    public int getParkingFee() {
        return parkingFee;
    }

    public void setParkingFee(int parkingFee) {
        this.parkingFee = parkingFee;
    }

    public int getNeedPayAmount() {
        return needPayAmount;
    }

    public void setNeedPayAmount(int needPayAmount) {
        this.needPayAmount = needPayAmount;
    }
}
