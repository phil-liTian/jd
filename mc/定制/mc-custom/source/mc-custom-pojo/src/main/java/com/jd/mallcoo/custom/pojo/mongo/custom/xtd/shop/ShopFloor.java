package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户楼层铺位号内嵌对象
 */
public class ShopFloor {

    /**
     * 楼层ID
     */
    @Field(value = "FloorID")
    private Integer floorID;

    /**
     * 楼层名称
     */
    @Field(value = "FloorName")
    private String floorName;

    /**
     * 铺位号
     */
    @Field(value = "DoorNo")
    private String doorNo;

    public Integer getFloorID() {
        return floorID;
    }

    public void setFloorID(Integer floorID) {
        this.floorID = floorID;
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