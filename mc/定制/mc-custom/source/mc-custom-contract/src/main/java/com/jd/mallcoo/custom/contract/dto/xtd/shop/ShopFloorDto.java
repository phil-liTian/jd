package com.jd.mallcoo.custom.contract.dto.xtd.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商户楼层铺位号DTO（C端）
 */
@ApiModel("商户楼层铺位号")
public class ShopFloorDto {

    @ApiModelProperty("楼层ID")
    @JsonProperty("FloorID")
    private Integer floorId;

    @ApiModelProperty("楼层名称")
    @JsonProperty("FloorName")
    private String floorName;

    @ApiModelProperty("铺位号")
    @JsonProperty("DoorNo")
    private String doorNo;

    public Integer getFloorId() {
        return floorId;
    }

    public void setFloorId(Integer floorId) {
        this.floorId = floorId;
    }

    public String getFloorName() {
        return floorName;
    }

    public void setFloorName(String floorName) {
        this.floorName = floorName;
    }

    public String getDoorNo() {
        return doorNo;
    }

    public void setDoorNo(String doorNo) {
        this.doorNo = doorNo;
    }
}