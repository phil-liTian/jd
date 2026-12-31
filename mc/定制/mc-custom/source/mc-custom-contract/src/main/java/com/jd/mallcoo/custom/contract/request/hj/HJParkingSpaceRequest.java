package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;
import java.time.LocalDateTime;

public class HJParkingSpaceRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "车牌号",name = "PlateNo")
    @JsonProperty("PlateNo")
    private String plateNo;

    @ApiModelProperty(value = "车位号",name = "SpaceNo")
    @JsonProperty("SpaceNo")
    private String spaceNo;

    @ApiModelProperty(value = "入场时间",name = "ParkingTime")
    @JsonProperty("ParkingTime")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime parkingTime;

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public String getSpaceNo() {
        return spaceNo;
    }

    public void setSpaceNo(String spaceNo) {
        this.spaceNo = spaceNo;
    }

    public LocalDateTime getParkingTime() {
        return parkingTime;
    }

    public void setParkingTime(LocalDateTime parkingTime) {
        this.parkingTime = parkingTime;
    }
}
